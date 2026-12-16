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

        public static OperationDataType GetDataType<T>()
        {
            var type =
                Nullable.GetUnderlyingType(typeof(T))
                ?? typeof(T);

            if (type == typeof(DateTime))
                return OperationDataType.Date;

            if (type == typeof(bool))
                return OperationDataType.Boolean;

            if (type == typeof(int) ||
                type == typeof(long) ||
                type == typeof(decimal) ||
                type == typeof(double))
                return OperationDataType.Number;

            return OperationDataType.Text;
        }
    }
}