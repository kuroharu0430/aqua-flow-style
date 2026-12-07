using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorApp.Core.Enums
{
    public enum TargetVmType
    {
        // TargetId確定済み
        Single,

        // TargetConditionからRows特定
        Multi,

        // 検索条件生成
        Search
    }

    // AI処理対象
    public enum PromptType
    {
        // Text → IntentJson
        ParseIntent,

        // TargetCondition → Rows
        ResolveRows,

        // Text → SearchCondition
        ResolveSearch

    }
}
