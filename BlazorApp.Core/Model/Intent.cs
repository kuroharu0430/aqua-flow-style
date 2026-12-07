using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BlazorApp.Core.Model
{
    public class Intent
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public IntentType Type { get; set; }

        public List<int> Rows { get; set; } = [];

        public string? Column { get; set; }

        public string? Value { get; set; }

        public float Confidence { get; set; }

        public string RawText { get; set; } = "";

        public ReasonInfo? Reason { get; set; }
    }


    public sealed class ReasonInfo
    {
        public List<ConditionInfo> Conditions { get; set; } = [];

        public string Expression { get; set; } = "";

        public List<int> ResultRows { get; set; } = [];
    }

    public sealed class ConditionInfo
    {
        public string Id { get; set; } = "";

        public string Condition { get; set; } = "";

        public List<int> Rows { get; set; } = [];
    }

    public enum IntentType
    {
        Set,
        Submit,
        Undo,
        Select
    }
}
