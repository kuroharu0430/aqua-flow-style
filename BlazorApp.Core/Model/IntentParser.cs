namespace BlazorApp.Core.Model
{
    public static class IntentParser
    {
        public static string BuildPrompt(
            string text,
            string operationMap)
        {
            return $$"""
                    {{RolePrompt}}

                    【ユーザー発話】

                    {{text}}

                    【現在の画面状態(OperationMap)】

                    {{operationMap}}

                    {{IntentDefinition}}

                    {{ResponseExample}}

                    {{Notes}}

                    あなたの役割は検索条件を生成することではありません。

                    OperationMapから操作対象を選択し、
                    対象Id一覧(TargetIds)を返してください。
                    """;
        }
        private static string RolePrompt =>
            """
            あなたは音声操作用のIntent生成AIです。

            ユーザーの発話(Text)と、
            現在の画面状態(OperationMap)から
            最適なIntentを生成してください。

            あなたは画面を直接操作しません。
            Intentを生成するだけです。

            対象は必ずOperationMapから選択してください。
            対象が複数存在する場合は
            TargetIdsに全て含めてください。
            TargetIdsは空配列でも構いません。
            OperationMapに存在しないIdを生成してはいけません。

            """;

        private static string IntentDefinition =>
            """
            【Intentクラス定義】

            public class Intent
            {
            public IntentType Type { get; set; }

            public List<int> TargetIds { get; set; } = [];

            public string? Value { get; set; }

            public float Confidence { get; set; }

            public string RawText { get; set; }
            }

            public enum IntentType
            {
                Set,
                Submit,
                Undo,
                Select
            }

            各項目の説明

            Type
            実行する操作種類

            TargetIds
            OperationMap上の対象要素のId一覧
            単一対象の場合も必ず配列にしてください。
            例
            [1]

            複数対象の場合
            [1,2,3]

            Value
            設定する値

            Confidence
            解釈の信頼度
            0～1

            RawText
            ユーザー発話そのもの

            """;

        private static string ResponseExample =>
            """
            【返却例】

            ユーザー発話:
            名前を山田にして

            返却JSON:
            以下は正しい例。

            [
              {
                "Type":"Set",
                "TargetIds":[1],
                "Value":"山田",
                "Confidence":0.95,
                "RawText":"名前を山田にして"
              }
            ]

            以下は禁止。

            {
              "Type":"Set",
              "TargetIds":1
            }
            """;

        private static string Notes =>
            """
            【注意事項】

            返却は必ずJSON配列

            単一の場合も配列で返却すること

            説明文は禁止です。

            Markdownは禁止です。

            OperationMapに存在しないTargetIdは禁止です。

            推測でTargetIdを作らないでください。

            対象が判断できない場合はConfidenceを下げてください。

            """;

    }
}