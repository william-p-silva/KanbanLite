namespace KanbanLite.Identity.Application.PublicServices.Mappers;

public static class EnumMapper
{
    public static TEnum ParseStrToEnum<TEnum>(string value)
        where TEnum : struct, Enum
    {
        if (Enum.TryParse<TEnum>(value, true, out var result)
            && Enum.IsDefined(result))
        {
            return result;
        }

        throw new ArgumentException(
            $"Invalid value '{value}' for enum {typeof(TEnum).Name}.");
    }

    public static TTarget ParseEnumToEnum<TTarget, TSource>(TSource value)
        where TTarget : struct, Enum
        where TSource : struct, Enum
    {
        return ParseStrToEnum<TTarget>(value.ToString());
    }
}