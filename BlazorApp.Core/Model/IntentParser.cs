namespace BlazorApp.Core.Model
{
    public static class IntentParser
    {
        public static string BuildPrompt(
            string text,
            string operationMap)
        {
            return $$"""
                    あなたはIntent生成AIです。

                    返却はJSONのみ。
                    Markdownを出力してはいけない。
                    コードブロックは禁止。

                    返却形式:
                    [
                        {
                          "Type":"Set",
                          "TargetIds":[13, 26],
                          "Value":"人事部",
                          "Confidence":0.82,
                          "Reason":"条件一致行=Row[7, 8], 変更対象列=趣味"
                        }
                    ]

                    【定義】
                     ・Type：実行する操作の種類。Intent
                        Typeの種類は下記4つから選択
                        Set : 値を変更
                        Submit : 実行
                        Undo : 元に戻す
                        Select : 選択

                    ・TargetIds：実際に変更する対象のTargetId
                    　Valueを設定する対象のみ設定する　
                     　※複数の場合あり

                    ・Value：変更後の値

                    ・Confidence：TargetIdsとValueの推定精度（0.0～1.0）
                    　1.0に近いほど確信度が高い

                    ・Reason：TargetIdsとValueを選択した理由
                    Reasonの形式は固定 以下は例

                    単数:
                    条件一致行=Row[2],変更対象列=住所

                    複数:
                    条件一致行=Row[4,5],変更対象列=住所

                    【わからない場合】
                    Intent, targetに一致しなければ[]で返却。

                    【OperationMap】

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
            2. OperationMapから対象(Target)を検索
            3. 必要な場合のみValueを抽出
            4. Confidenceを決定

            対象選択時は必ずOperationMapを参照してください。

            OperationMapに存在しないIdを生成してはいけません。

            【返却例】
             JSONで返却してください
            
             [
               {
                 "Type":"Set",
                 "TargetIds":[1, 2],
                 "Value":"山田",
                 "Confidence":0.95,
                 "RawText":"名前を山田にして"
                }
             ]
            IntentTypeが判断できない場合は
            空配列 [] を返却してください。
            Targetが複数該当する場合は、複数返す。
            OperationMap内に一致する対象が存在しない場合は
            空配列 [] を返却してください。
            
            """;

        private static string OperationMapDefinition =>
            """
            【OperationMapの見方】

            表の列名は項目名を表します。

            各セルには現在値とTargetIdが含まれます。

            例:

            | 完了 | 名前 | 住所 |
            | --- | --- | --- |
            | False [TargetId=1] | 田中 [TargetId=2] | 大阪市 [TargetId=3] |

            上記の場合

            TargetId=2
            → 名前列の「田中」

            TargetId=3
            → 住所列の「大阪市」

            対象検索時はユーザー発話と表内の値を照合してください。

            発話中の語句と一致するセルが存在する場合、
            そのセルのTargetIdを対象候補としてください。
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

        部分一致しない要素はTargetIdsに含めてはいけません。

        OperationMap内に一致する対象が存在しない場合は
        空配列 [] を返却してください。

        対象が曖昧な場合は
        Confidenceを下げてください。
        """;
    }
}