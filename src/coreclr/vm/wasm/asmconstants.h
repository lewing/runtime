// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// asmconstants.h -
//
// This header defines field offsets and constants used by assembly code
// Be sure to rebuild clr/src/vm/ceemain.cpp after changing this file, to
// ensure that the constants match the expected C/C++ values

#ifndef ASMCONSTANTS_C_ASSERT
#define ASMCONSTANTS_C_ASSERT(cond)
#endif

#ifndef ASMCONSTANTS_RUNTIME_ASSERT
#define ASMCONSTANTS_RUNTIME_ASSERT(cond)
#endif

// Some constants are different in _DEBUG builds.  This macro factors out ifdefs from below.
#ifdef _DEBUG
#define DBG_FRE(dbg,fre) dbg
#else
#define DBG_FRE(dbg,fre) fre
#endif

#define DynamicHelperFrameFlags_ObjectArg   1
#define DynamicHelperFrameFlags_ObjectArg2  2

#ifdef TARGET_WASM64
#define WASM_POINTER_SIZE 8
#define WASM_DICTIONARY_LAST_INDIR 12
#define WASM_DICTIONARY_SIZE_OFFSET 16
#define WASM_DICTIONARY_SLOT_OFFSET 20
#define WASM_DICTIONARY_HANDLE_ARGS 24
#define OFFSETOF__MethodTable__m_pPerInstInfo   DBG_FRE(0x38, 0x30)
#define OFFSETOF__InstantiatedMethodDesc__m_pPerInstInfo   DBG_FRE(0x48, 0x20)
#else
#define WASM_POINTER_SIZE 4
#define WASM_DICTIONARY_LAST_INDIR 8
#define WASM_DICTIONARY_SIZE_OFFSET 12
#define WASM_DICTIONARY_SLOT_OFFSET 16
#define WASM_DICTIONARY_HANDLE_ARGS 20
#define OFFSETOF__MethodTable__m_pPerInstInfo   DBG_FRE(0x24, 0x20)
#define OFFSETOF__InstantiatedMethodDesc__m_pPerInstInfo   DBG_FRE(0x28, 0x14)
#endif
ASMCONSTANTS_C_ASSERT(OFFSETOF__MethodTable__m_pPerInstInfo
                    == offsetof(MethodTable, m_pPerInstInfo));

ASMCONSTANTS_C_ASSERT(OFFSETOF__InstantiatedMethodDesc__m_pPerInstInfo
                    == offsetof(InstantiatedMethodDesc, m_pPerInstInfo));

#define OFFSETOF__GenericDictionaryDynamicHelperStubData_PortableEntryPoint__stubData WASM_POINTER_SIZE
ASMCONSTANTS_C_ASSERT(OFFSETOF__GenericDictionaryDynamicHelperStubData_PortableEntryPoint__stubData
                    == offsetof(GenericDictionaryDynamicHelperStubData_PortableEntryPoint, stubData));

#define OFFSETOF__GenericDictionaryDynamicHelperStubData_PortableEntryPoint__SecondIndir   WASM_POINTER_SIZE
ASMCONSTANTS_C_ASSERT(OFFSETOF__GenericDictionaryDynamicHelperStubData_PortableEntryPoint__SecondIndir
                    == offsetof(GenericDictionaryDynamicHelperStubData, SecondIndir) + offsetof(GenericDictionaryDynamicHelperStubData_PortableEntryPoint, stubData));

#define OFFSETOF__GenericDictionaryDynamicHelperStubData_PortableEntryPoint__LastIndir     WASM_DICTIONARY_LAST_INDIR
ASMCONSTANTS_C_ASSERT(OFFSETOF__GenericDictionaryDynamicHelperStubData_PortableEntryPoint__LastIndir
                    == offsetof(GenericDictionaryDynamicHelperStubData, LastIndir) + offsetof(GenericDictionaryDynamicHelperStubData_PortableEntryPoint, stubData));

#define OFFSETOF__GenericDictionaryDynamicHelperStubData_PortableEntryPoint__SizeOffset    WASM_DICTIONARY_SIZE_OFFSET
ASMCONSTANTS_C_ASSERT(OFFSETOF__GenericDictionaryDynamicHelperStubData_PortableEntryPoint__SizeOffset
                    == offsetof(GenericDictionaryDynamicHelperStubData, SizeOffset) + offsetof(GenericDictionaryDynamicHelperStubData_PortableEntryPoint, stubData));

#define OFFSETOF__GenericDictionaryDynamicHelperStubData_PortableEntryPoint__SlotOffset    WASM_DICTIONARY_SLOT_OFFSET
ASMCONSTANTS_C_ASSERT(OFFSETOF__GenericDictionaryDynamicHelperStubData_PortableEntryPoint__SlotOffset
                    == offsetof(GenericDictionaryDynamicHelperStubData, SlotOffset) + offsetof(GenericDictionaryDynamicHelperStubData_PortableEntryPoint, stubData));

#define OFFSETOF__GenericDictionaryDynamicHelperStubData_PortableEntryPoint__HandleArgs    WASM_DICTIONARY_HANDLE_ARGS
ASMCONSTANTS_C_ASSERT(OFFSETOF__GenericDictionaryDynamicHelperStubData_PortableEntryPoint__HandleArgs
                    == offsetof(GenericDictionaryDynamicHelperStubData, HandleArgs) + offsetof(GenericDictionaryDynamicHelperStubData_PortableEntryPoint, stubData));

#ifdef TARGET_WASM
#define OFFSETOF__WasmInterfaceDispatchPortableEntryPoint__Cache         0x08
ASMCONSTANTS_C_ASSERT(OFFSETOF__WasmInterfaceDispatchPortableEntryPoint__Cache
                    == offsetof(WasmInterfaceDispatchPortableEntryPoint, Cache));

#define OFFSETOF__WasmInterfaceDispatchPortableEntryPoint__CachedTarget   0x0C
ASMCONSTANTS_C_ASSERT(OFFSETOF__WasmInterfaceDispatchPortableEntryPoint__CachedTarget
                    == offsetof(WasmInterfaceDispatchPortableEntryPoint, Cache) + offsetof(WasmInterfaceDispatchCacheEntry, Target));

#define OFFSETOF__WasmInterfaceDispatchPortableEntryPoint__ResolveTarget  0x10
ASMCONSTANTS_C_ASSERT(OFFSETOF__WasmInterfaceDispatchPortableEntryPoint__ResolveTarget
                    == offsetof(WasmInterfaceDispatchPortableEntryPoint, ResolveTarget));

#define OFFSETOF__WasmInterfaceDispatchPortableEntryPoint__ClassHandle    0x14
ASMCONSTANTS_C_ASSERT(OFFSETOF__WasmInterfaceDispatchPortableEntryPoint__ClassHandle
                    == offsetof(WasmInterfaceDispatchPortableEntryPoint, ClassHandle));

#define OFFSETOF__WasmInterfaceDispatchPortableEntryPoint__MethodHandle   0x18
ASMCONSTANTS_C_ASSERT(OFFSETOF__WasmInterfaceDispatchPortableEntryPoint__MethodHandle
                    == offsetof(WasmInterfaceDispatchPortableEntryPoint, MethodHandle));

#define OFFSETOF__WasmInterfaceDispatchResolveCacheEntry__InstanceType    0x00
ASMCONSTANTS_C_ASSERT(OFFSETOF__WasmInterfaceDispatchResolveCacheEntry__InstanceType
                    == offsetof(WasmInterfaceDispatchResolveCacheEntry, InstanceType));
#define OFFSETOF__WasmInterfaceDispatchResolveCacheEntry__ClassHandle     0x04
ASMCONSTANTS_C_ASSERT(OFFSETOF__WasmInterfaceDispatchResolveCacheEntry__ClassHandle
                    == offsetof(WasmInterfaceDispatchResolveCacheEntry, ClassHandle));
#define OFFSETOF__WasmInterfaceDispatchResolveCacheEntry__MethodHandle    0x08
ASMCONSTANTS_C_ASSERT(OFFSETOF__WasmInterfaceDispatchResolveCacheEntry__MethodHandle
                    == offsetof(WasmInterfaceDispatchResolveCacheEntry, MethodHandle));
#define OFFSETOF__WasmInterfaceDispatchResolveCacheEntry__Target          0x0C
ASMCONSTANTS_C_ASSERT(OFFSETOF__WasmInterfaceDispatchResolveCacheEntry__Target
                    == offsetof(WasmInterfaceDispatchResolveCacheEntry, Target));

// Selects an entry's byte offset: (WASM_INTERFACE_DISPATCH_RESOLVE_CACHE_SIZE - 1) * sizeof(entry)
#define WASM_INTERFACE_DISPATCH_RESOLVE_CACHE_OFFSET_MASK                 0x3FF0
ASMCONSTANTS_C_ASSERT(WASM_INTERFACE_DISPATCH_RESOLVE_CACHE_OFFSET_MASK
                    == (WASM_INTERFACE_DISPATCH_RESOLVE_CACHE_SIZE - 1) * sizeof(WasmInterfaceDispatchResolveCacheEntry));

#define OFFSETOF__MethodTable__m_dwFlags                                  0x00
ASMCONSTANTS_C_ASSERT(OFFSETOF__MethodTable__m_dwFlags == offsetof(MethodTable, m_dwFlags));

#define MethodTable__enum_flag_Collectible                                0x00200000
ASMCONSTANTS_C_ASSERT(MethodTable__enum_flag_Collectible == MethodTable::enum_flag_Collectible);
#endif // TARGET_WASM

#undef ASMCONSTANTS_RUNTIME_ASSERT
#undef ASMCONSTANTS_C_ASSERT
