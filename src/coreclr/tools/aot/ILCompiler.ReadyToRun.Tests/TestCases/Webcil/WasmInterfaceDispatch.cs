// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.CompilerServices;

namespace Webcil;

public interface IWasmInterfaceDispatch
{
    int Single(int value);
    int Hoisted(int value);
    int Shared(int value);
}

public interface IWasmGenericInterfaceDispatch<T>
{
    int SingleGeneric(T value);
}

public static class WasmInterfaceDispatch
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int CallSingle(IWasmInterfaceDispatch target, int value) => target.Single(value);

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int CallSingleGeneric<T>(IWasmGenericInterfaceDispatch<T> target, T value) => target.SingleGeneric(value);

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int CallHoisted(IWasmInterfaceDispatch target, int count)
    {
        int result = 0;
        for (int i = 0; i < count; i++)
        {
            result += target.Hoisted(i);
        }

        return result;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int CallShared(IWasmInterfaceDispatch target) => target.Shared(1) - target.Shared(2);

    public static int Use(IWasmGenericInterfaceDispatch<string> target) => CallSingleGeneric(target, "value");
}
