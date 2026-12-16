using BlazorApp.Core.Utility;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BlazorApp.Core.Model
{
    public class OperationInfo
    {
        public string DisplayName { get; set; } = "";
        public object? Value { get; set; }

        public string ComponentType { get; set; } = "";

        // AI向けメタ情報
        public OperationDataType DataType { get; set; } = OperationDataType.Text;
        public string Unit { get; set; } = "";

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Description { get; set; }

        public int RowNo { get; set; }
        public int ColNo { get; set; }

        //public IReadOnlyList<OptionInfo>? Options { get; set; }

    }


}