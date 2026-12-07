namespace BlazorApp.Core.Model
{
    public class OperationInfo
    {
        public string DisplayName { get; set; } = "";
        public object? Value { get; set; }

        public string ComponentType { get; set; } = "";

        // AI向けメタ情報
        public string DataType { get; set; } = "Text";
        public string Unit { get; set; } = "";

        public string? Description { get; set; }

        public int RowNo { get; set; }
        public int ColNo { get; set; }

        //public IReadOnlyList<OptionInfo>? Options { get; set; }

    }


}