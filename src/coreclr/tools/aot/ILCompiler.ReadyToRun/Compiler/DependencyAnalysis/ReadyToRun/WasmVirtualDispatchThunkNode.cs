// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using ILCompiler.DependencyAnalysis.Wasm;
using ILCompiler.DependencyAnalysisFramework;
using ILCompiler.ObjectWriter;
using ILCompiler.ObjectWriter.WasmInstructions;
using Internal.CallingConvention;
using Internal.JitInterface;
using Internal.Text;
using Internal.TypeSystem;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace ILCompiler.DependencyAnalysis.ReadyToRun
{
    /// <summary>
    /// Dispatches a virtual call through the vtable offsets stored in its portable entrypoint.
    /// </summary>
    public sealed class WasmVirtualDispatchThunkNode : StringDiscoverableAssemblyStubNode, INodeWithTypeSignature, ISymbolDefinitionNode, ISortableSymbolNode
    {
        private readonly TypeSystemContext _context;
        private readonly WasmSignature _wasmSignature;
        private readonly WasmTypeNode _typeNode;
        private readonly string _lookupString;

        public WasmVirtualDispatchThunkNode(NodeFactory factory, WasmSignature wasmSignature)
        {
            _context = factory.TypeSystemContext;
            _wasmSignature = wasmSignature;
            _typeNode = factory.WasmTypeNode(wasmSignature);
            _lookupString = GetLookupString("V", wasmSignature.FuncType);
        }

        public override bool StaticDependenciesAreComputed => true;
        public override bool IsShareable => false;
        public override ObjectNodeSection GetSection(NodeFactory factory) => ObjectNodeSection.TextSection;
        public override string LookupString => _lookupString;

        MethodSignature INodeWithTypeSignature.Signature => WasmLowering.RaiseSignature(_wasmSignature, _context);
        bool INodeWithTypeSignature.IsUnmanagedCallersOnly => false;
        bool INodeWithTypeSignature.IsAsyncCall => _wasmSignature.SignatureString.Contains('a');
        bool INodeWithTypeSignature.HasGenericContextArg => false;

        public override void AppendMangledName(NameMangler nameMangler, Utf8StringBuilder sb)
        {
            sb.Append("WasmVirtualDispatchThunk("u8);
            sb.Append(_lookupString);
            sb.Append(")"u8);
        }

        protected override string GetName(NodeFactory factory)
        {
            Utf8StringBuilder sb = new Utf8StringBuilder();
            AppendMangledName(factory.NameMangler, sb);
            return sb.ToString();
        }

        // Keep virtual dispatch thunks after compiled methods and the existing Wasm transition thunks.
        public override int ClassCode => 948271451;

        public override int CompareToImpl(ISortableNode other, CompilerComparer comparer)
        {
            WasmVirtualDispatchThunkNode otherNode = (WasmVirtualDispatchThunkNode)other;
            return _wasmSignature.FuncType.CompareTo(otherNode._wasmSignature.FuncType);
        }

        protected override void ComputeNonRelocationBasedDependencies(DependencySink sink, NodeFactory factory)
        {
            base.ComputeNonRelocationBasedDependencies(sink, factory);
            sink.Add(_typeNode, "Wasm virtual dispatch thunk requires type node");
        }

        protected override void EmitCode(NodeFactory factory, ref Wasm.WasmEmitter instructionEncoder, bool relocsOnly)
        {
            WasmTargetPtr ptr = instructionEncoder.Ptr;
            MethodSignature methodSignature = WasmLowering.RaiseSignature(_wasmSignature, _context);
            Debug.Assert(!methodSignature.IsStatic);

            int portableEntrypointLocalIndex = _typeNode.Type.Params.Types.Length - 1;
            int targetPortableEntrypointLocalIndex = _typeNode.Type.Params.Types.Length;
            int targetCodeLocalIndex = targetPortableEntrypointLocalIndex + 1;
            const int ThisLocalIndex = 1;
            ulong packedDispatchOffsetsField = (ulong)ptr.Size;
            ulong initialEntryField = 2 * packedDispatchOffsetsField;

            List<WasmExpr> expressions = new List<WasmExpr>();

            // targetPEP = *(*(*(this) + pep->offsetOfIndirection) + pep->offsetAfterIndirection)
            expressions.Add(Local.Get(ThisLocalIndex));
            expressions.Add(ptr.Load(0));
            expressions.Add(Local.Get(portableEntrypointLocalIndex));
            expressions.Add(ptr.Load16_u(packedDispatchOffsetsField));
            expressions.Add(ptr.Add);
            expressions.Add(ptr.Load(0));
            expressions.Add(Local.Get(portableEntrypointLocalIndex));
            expressions.Add(ptr.Load16_u(packedDispatchOffsetsField + sizeof(ushort)));
            expressions.Add(ptr.Add);
            expressions.Add(ptr.Load(0));
            expressions.Add(Local.Set(targetPortableEntrypointLocalIndex));

            expressions.Add(Local.Get(targetPortableEntrypointLocalIndex));
            expressions.Add(ptr.Load(0));
            expressions.Add(Local.Set(targetCodeLocalIndex));

            // Redispatch through the original entrypoint if this receiver's target is not yet callable from R2R.
            expressions.Add(Local.Get(targetCodeLocalIndex));
            expressions.Add(ptr.Eqz);
            expressions.Add(Block.If(WasmBlockType.Empty));
            expressions.Add(Local.Get(portableEntrypointLocalIndex));
            expressions.Add(ptr.Load(initialEntryField));
            expressions.Add(Local.Set(targetPortableEntrypointLocalIndex));
            expressions.Add(Local.Get(targetPortableEntrypointLocalIndex));
            expressions.Add(ptr.Load(0));
            expressions.Add(Local.Set(targetCodeLocalIndex));
            expressions.Add(Block.End);

            for (int i = 0; i < portableEntrypointLocalIndex; i++)
            {
                expressions.Add(Local.Get(i));
            }
            expressions.Add(Local.Get(targetPortableEntrypointLocalIndex));
            expressions.Add(Local.Get(targetCodeLocalIndex));
            expressions.Add(ControlFlow.CallIndirect(_typeNode, 0));

            instructionEncoder.FunctionBody = new WasmFunctionBody(
                _typeNode.Type,
                new[] { ptr.Type, ptr.Type },
                expressions.ToArray());
        }

        protected override void EmitCode(NodeFactory factory, ref X64.X64Emitter instructionEncoder, bool relocsOnly) { throw new NotSupportedException(); }
        protected override void EmitCode(NodeFactory factory, ref X86.X86Emitter instructionEncoder, bool relocsOnly) { throw new NotSupportedException(); }
        protected override void EmitCode(NodeFactory factory, ref ARM.ARMEmitter instructionEncoder, bool relocsOnly) { throw new NotSupportedException(); }
        protected override void EmitCode(NodeFactory factory, ref ARM64.ARM64Emitter instructionEncoder, bool relocsOnly) { throw new NotSupportedException(); }
        protected override void EmitCode(NodeFactory factory, ref LoongArch64.LoongArch64Emitter instructionEncoder, bool relocsOnly) { throw new NotSupportedException(); }
        protected override void EmitCode(NodeFactory factory, ref RiscV64.RiscV64Emitter instructionEncoder, bool relocsOnly) { throw new NotSupportedException(); }
    }

    public sealed class WasmInterfaceDispatchThunkNode : StringDiscoverableAssemblyStubNode, INodeWithTypeSignature, ISymbolDefinitionNode, ISortableSymbolNode
    {
        private readonly TypeSystemContext _context;
        private readonly WasmSignature _wasmSignature;
        private readonly WasmTypeNode _typeNode;
        private readonly WasmTypeNode _resolverTypeNode;
        private readonly string _lookupString;

        private static readonly WasmSignature s_resolverSignature = new WasmSignature(
            new WasmFuncType(
                new WasmResultType(new[] { WasmValueType.I32, WasmValueType.I32, WasmValueType.I32 }),
                new WasmResultType(new[] { WasmValueType.I32 })),
            "iip");

        public WasmInterfaceDispatchThunkNode(NodeFactory factory, WasmSignature wasmSignature)
        {
            _context = factory.TypeSystemContext;
            _wasmSignature = wasmSignature;
            _typeNode = factory.WasmTypeNode(wasmSignature);
            _resolverTypeNode = factory.WasmTypeNode(s_resolverSignature);
            _lookupString = GetLookupString("ID", wasmSignature.FuncType);
        }

        public override bool StaticDependenciesAreComputed => true;
        public override bool IsShareable => false;
        public override ObjectNodeSection GetSection(NodeFactory factory) => ObjectNodeSection.TextSection;
        public override string LookupString => _lookupString;

        MethodSignature INodeWithTypeSignature.Signature => WasmLowering.RaiseSignature(_wasmSignature, _context);
        bool INodeWithTypeSignature.IsUnmanagedCallersOnly => false;
        bool INodeWithTypeSignature.IsAsyncCall => _wasmSignature.SignatureString.Contains('a');
        bool INodeWithTypeSignature.HasGenericContextArg => false;

        public override void AppendMangledName(NameMangler nameMangler, Utf8StringBuilder sb)
        {
            sb.Append("WasmInterfaceDispatchThunk("u8);
            sb.Append(_lookupString);
            sb.Append(")"u8);
        }

        protected override string GetName(NodeFactory factory)
        {
            Utf8StringBuilder sb = new Utf8StringBuilder();
            AppendMangledName(factory.NameMangler, sb);
            return sb.ToString();
        }

        public override int ClassCode => 948271453;

        public override int CompareToImpl(ISortableNode other, CompilerComparer comparer)
        {
            WasmInterfaceDispatchThunkNode otherNode = (WasmInterfaceDispatchThunkNode)other;
            return _wasmSignature.FuncType.CompareTo(otherNode._wasmSignature.FuncType);
        }

        protected override void ComputeNonRelocationBasedDependencies(DependencySink sink, NodeFactory factory)
        {
            base.ComputeNonRelocationBasedDependencies(sink, factory);
            sink.Add(_typeNode, "Wasm interface dispatch thunk requires method type");
            sink.Add(_resolverTypeNode, "Wasm interface dispatch thunk requires resolver type");
        }

        protected override void EmitCode(NodeFactory factory, ref Wasm.WasmEmitter instructionEncoder, bool relocsOnly)
        {
            Debug.Assert(!instructionEncoder.Is64Bit);

            const int ThisLocalIndex = 1;
            int portableEntrypointLocalIndex = _typeNode.Type.Params.Types.Length - 1;
            int targetPortableEntrypointLocalIndex = portableEntrypointLocalIndex + 1;
            int methodTableLocalIndex = targetPortableEntrypointLocalIndex + 1;
            int originalStackPointerLocalIndex = methodTableLocalIndex + 1;
            int resolveCacheEntryLocalIndex = originalStackPointerLocalIndex;

            // Layout of the VM's WasmInterfaceDispatchPortableEntryPoint
            const ulong ResolverHelperField = 4;
            const ulong CachedTypeField = 8;
            const ulong CachedTargetField = 12;
            const ulong ClassHandleField = 20;
            const ulong MethodHandleField = 24;
            const ulong ResolveCacheField = 28;

            // Layout of the VM's WasmInterfaceDispatchResolveCacheEntry
            const ulong EntryClassHandleField = 4;
            const ulong EntryMethodHandleField = 8;
            const ulong EntryTargetField = 12;
            const int ResolveCacheOffsetMask = 0x3FF0;

            // The thunk is shared by all signatures with this function type, so spill parameters by Wasm type.
            // The GC scans the spills conservatively and pins what they reference, so they need no reload.
            ReadOnlySpan<WasmValueType> paramTypes = _typeNode.Type.Params.Types;
            int[] spillOffsets = new int[portableEntrypointLocalIndex];
            int spillOffset = TransitionBlock.FromTarget(TargetArchitecture.Wasm32, isWindows: false, isApplePlatform: false, isArmel: false).SizeOfTransitionBlock;
            for (int i = ThisLocalIndex; i < portableEntrypointLocalIndex; i++)
            {
                int slotSize = paramTypes[i] == WasmValueType.V128 ? 16 : 8;
                spillOffset = AlignmentHelper.AlignUp(spillOffset, slotSize);
                spillOffsets[i] = spillOffset;
                spillOffset += slotSize;
            }
            int sizeOfStoredLocals = AlignmentHelper.AlignUp(spillOffset, 16);

            List<WasmExpr> expressions = new List<WasmExpr>
            {
                Local.Get(ThisLocalIndex),
                I32.Load(0),
                Local.Set(methodTableLocalIndex),
                I32.Const(0),
                Local.Set(targetPortableEntrypointLocalIndex),

                // An unused cell holds a null type, which never matches an object's MethodTable.
                Local.Get(portableEntrypointLocalIndex),
                I32.Load(CachedTypeField),
                Local.Get(methodTableLocalIndex),
                I32.Sub,
                I32.Eqz,
                Block.If(WasmBlockType.Empty),
                Local.Get(portableEntrypointLocalIndex),
                I32.Load(CachedTargetField),
                Local.Set(targetPortableEntrypointLocalIndex),
                Block.Else,

                // Probe the shared cache with the hash DynamicHelper_InterfaceDispatch_Resolve uses to fill it.
                Local.Get(methodTableLocalIndex),
                I32.Const(1),
                I32.Shl,
                Local.Get(portableEntrypointLocalIndex),
                I32.Load(MethodHandleField),
                I32.Const(2),
                I32.Shl,
                I32.Xor,
                I32.Const(ResolveCacheOffsetMask),
                I32.And,
                Local.Get(portableEntrypointLocalIndex),
                I32.Load(ResolveCacheField),
                I32.Add,
                Local.Tee(resolveCacheEntryLocalIndex),
                I32.Load(0),
                Local.Get(methodTableLocalIndex),
                I32.Xor,
                Local.Get(resolveCacheEntryLocalIndex),
                I32.Load(EntryMethodHandleField),
                Local.Get(portableEntrypointLocalIndex),
                I32.Load(MethodHandleField),
                I32.Xor,
                I32.Or,
                Local.Get(resolveCacheEntryLocalIndex),
                I32.Load(EntryClassHandleField),
                Local.Get(portableEntrypointLocalIndex),
                I32.Load(ClassHandleField),
                I32.Xor,
                I32.Or,
                I32.Eqz,
                Block.If(WasmBlockType.Empty),
                Local.Get(resolveCacheEntryLocalIndex),
                I32.Load(EntryTargetField),
                Local.Set(targetPortableEntrypointLocalIndex),
                Block.End,
                Block.End,
            };

            // On a miss, allocate an unwindable frame (0 marker, then the caller's $sp) holding the spills,
            // and let the resolver find the target and fill the cache.
            expressions.AddRange(new WasmExpr[]
            {
                Local.Get(targetPortableEntrypointLocalIndex),
                I32.Eqz,
                Block.If(WasmBlockType.Empty),

                Local.Get(0),
                Local.Set(originalStackPointerLocalIndex),
                Local.Get(0),
                I32.Const(sizeOfStoredLocals),
                I32.Sub,
                Local.Set(0),

                Local.Get(0),
                I32.Const(0),
                I32.Store(0),
                Local.Get(0),
                Local.Get(originalStackPointerLocalIndex),
                I32.Store(4)
            });

            for (int i = ThisLocalIndex; i < portableEntrypointLocalIndex; i++)
            {
                expressions.Add(Local.Get(0));
                expressions.Add(Local.Get(i));
                expressions.Add(Memory.Store(paramTypes[i], (ulong)spillOffsets[i]));
            }

            expressions.AddRange(new WasmExpr[]
            {
                Local.Get(0),
                Local.Get(ThisLocalIndex),
                Local.Get(portableEntrypointLocalIndex),
                Local.Get(portableEntrypointLocalIndex),
                I32.Load(ResolverHelperField),
                ControlFlow.CallIndirect(_resolverTypeNode, 0),
                Local.Set(targetPortableEntrypointLocalIndex),

                Local.Get(originalStackPointerLocalIndex),
                Local.Set(0),
                Block.End,
            });

            for (int i = 0; i < portableEntrypointLocalIndex; i++)
            {
                expressions.Add(Local.Get(i));
            }
            expressions.Add(Local.Get(targetPortableEntrypointLocalIndex));
            expressions.Add(Local.Get(targetPortableEntrypointLocalIndex));
            expressions.Add(I32.Load(0));
            expressions.Add(ControlFlow.CallIndirect(_typeNode, 0));

            instructionEncoder.FunctionBody = new WasmFunctionBody(
                _typeNode.Type,
                new[] { WasmValueType.I32, WasmValueType.I32, WasmValueType.I32 },
                expressions.ToArray());
        }

        protected override void EmitCode(NodeFactory factory, ref X64.X64Emitter instructionEncoder, bool relocsOnly) { throw new NotSupportedException(); }
        protected override void EmitCode(NodeFactory factory, ref X86.X86Emitter instructionEncoder, bool relocsOnly) { throw new NotSupportedException(); }
        protected override void EmitCode(NodeFactory factory, ref ARM.ARMEmitter instructionEncoder, bool relocsOnly) { throw new NotSupportedException(); }
        protected override void EmitCode(NodeFactory factory, ref ARM64.ARM64Emitter instructionEncoder, bool relocsOnly) { throw new NotSupportedException(); }
        protected override void EmitCode(NodeFactory factory, ref LoongArch64.LoongArch64Emitter instructionEncoder, bool relocsOnly) { throw new NotSupportedException(); }
        protected override void EmitCode(NodeFactory factory, ref RiscV64.RiscV64Emitter instructionEncoder, bool relocsOnly) { throw new NotSupportedException(); }
    }
}
