using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Common;
using Il2CppInterop.Runtime;

namespace InfAuto;

internal static class FieldResolver
{
    const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static nint Pointer(Type type, string name)
    {
        var getter = type.GetProperty(name, All)?.GetGetMethod(true);
        var field = getter == null ? null : Il2CppInteropUtils.GetIl2CppFieldInfoPointerFieldForGeneratedFieldAccessor(getter);
        field ??= type.GetField("NativeFieldInfoPtr_" + name, All);
        if (field?.GetValue(null) is not nint ptr || ptr == 0)
            throw new MissingFieldException(type.Name, name);
        return ptr;
    }
    internal static int Field(string owner, string name)
    {
        var type = InteropTypeIndex.Types[owner];
        int offset = (int)IL2CPP.il2cpp_field_get_offset(Pointer(type, name));
        return offset - (type.IsValueType ? 16 : 0);
    }
    internal static int Embedded(string owner, string field, string nested, string member)
        => Field(owner, field) + Field(nested, member);
    internal static int TupleItem(string owner, string field, string member)
    {
        var native = Pointer(InteropTypeIndex.Types[owner], field);
        nint type = IL2CPP.il2cpp_field_get_type(native);
        nint klass = type == 0 ? IntPtr.Zero : IL2CPP.il2cpp_class_from_type(type);
        nint item = klass == 0 ? IntPtr.Zero : IL2CPP.il2cpp_class_get_field_from_name(klass, member);
        if (item == 0)
            throw new MissingFieldException(field, member);
        nint parent = IL2CPP.il2cpp_class_get_parent(klass);
        int header = parent != 0 && IL2CPP.il2cpp_class_get_name_(parent) == "ValueType" ? 16 : 0;
        return Field(owner, field) + (int)IL2CPP.il2cpp_field_get_offset(item) - header;
    }
    internal static int ElementSize(nint array)
    {
        uint count = IL2CPP.il2cpp_array_length(array);
        uint bytes = IL2CPP.il2cpp_array_get_byte_length(array);
        if (count == 0 || bytes == 0 || bytes % count != 0)
            throw new InvalidDataException("Invalid IL2CPP array");
        return checked((int)(bytes / count));
    }
}
