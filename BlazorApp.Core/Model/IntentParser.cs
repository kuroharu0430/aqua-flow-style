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

                    {{IntentDefinition}}

                    {{Rules}}
                 
                    {{ResponseExample}}

                    {{OperationMapDefinition}}

                    【利用可能な操作対象一覧(OperationMap)】

                    {{operationMap}}
                    
                    【ユーザー発話】
                    
                    {{text}}

                    """;
        }
        private static string RolePrompt =>
            """
            あなたは音声操作用のIntent生成AIです。

            ユーザー発話とOperationMapから
            Intentを生成してください。

            Intent生成は次の順序で行います。

            1. IntentTypeを決定
            2. OperationMapから対象を選択
            3. 必要な場合のみValueを抽出
            4. Confidenceを決定

            対象選択時は必ずOperationMapを参照してください。

            OperationMapに存在しないIdを生成してはいけません。

            """;

        private static string OperationMapDefinition =>
            """
            【OperationMapのフィールド定義】

            OperationMapには現在操作可能な要素が含まれています。

            Id
            操作対象の一意な識別子です。
            TargetIdsにはこのIdを設定してください。

            DisplayName
            画面上の項目名です。

            例:
            名前
            住所
            完了

            Value
            現在設定されている値です。

            例:

            DisplayName=名前
            Value=田中

            DisplayName=住所
            Value=大阪

            DisplayName=完了
            Value=true

            対象選択時は
            ユーザー発話とOperationMapを照合してください。

            ユーザー発話中の語句が
            DisplayNameまたはValueに一致する場合、
            その要素を対象候補として扱ってください。
        

            同じDisplayNameまたはValueを持つ要素が複数存在する場合は、
            一致する全てのIdをTargetIdsに含めてください。

                部分一致しない要素はTargetに含めてはいけません。

            ComponentType
            UI部品の種類です。

            例:
            TextBox
            CheckBox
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
            根拠となるユーザー発話そのもの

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
                 "TargetIds":[1, 2],
                 "Value":"山田",
                 "Confidence":0.95,
                 "RawText":"名前を山田にして"
                }
             ]
            　※Targetが複数該当する場合は、複数返す
             以下は禁止。

             {
               "Type":"Set",
               "TargetIds":1　←選択対象が単数の場合でも[1]の配列で返却
             }
            """;

        private static string Rules =>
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