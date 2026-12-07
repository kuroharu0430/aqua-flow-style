namespace BlazorApp.Core.Utility
{
    public static class TypeResolver
    {
        public static object? Convert(
            string? value,
            Type targetType)
        {
            value ??= string.Empty;

            var nullableType =
                Nullable.GetUnderlyingType(targetType);

            targetType = nullableType ?? targetType;

            if (targetType == typeof(string))
                return value;

            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (targetType.IsEnum)
                return Enum.Parse(targetType, value);

            return System.Convert.ChangeType(
                value,
                targetType);
        }

        public static TValue? Convert<TValue>(
            string? value)
        {
            return (TValue?)Convert(
                value,
                typeof(TValue));
        }
    }
}