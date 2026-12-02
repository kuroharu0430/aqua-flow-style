using BlazorApp.Core.Enum;

namespace BlazorApp.Core.Model
{
    public static class IntentParser
    {
        public static string BuildPrompt(string text, string operationMap, PromptType promptType)
        {
            switch(promptType)
            {
                case PromptType.ParseIntent:
                    return $$"""
                            あなたはIntent生成AIです。

                            返却はJSONのみ。
                            Markdownを出力してはいけない。
                            コードブロックは禁止。

                            返却形式例:

                            [
                              {
                                "Type":"Set",
                                "Rows":[1, 7.8],
                                "Column":"趣味",
                                "Value":"マラソン",
                                "Confidence":0.82,
                                "Reason":"Condition1=部署=開発部;Rows1=[2,6,7];
                                          Operator=OR;
                                          Condition2=会社=関西システム;Rows2=[5,6];
                                          ResultRows=[2,5,6,7]"                          
                                }
                            ]

                            【定義】
                            ・Type：実行する操作の種類。Intent
                              Typeの種類は下記4つから選択
                              Set : 値を変更
                              Submit : 実行
                              Undo : 元に戻す
                              Select : 選択

                            ・Rows
                               Rowsは条件に一致する全ての行番号を列挙すること。
                               最初に一致した行のみを返してはいけない。

                            ・Column
                              変更対象列名

                            ・Value
                              変更後の値

                            ・Confidence：RowsとValueの推定精度（0.0～1.0）
                              1.0に近いほど確信度が高い

                            ・Reason：Rowsを選択した理由
                            
                            【わからない場合】
                            Intent, targetに一致しなければ[]で返却。

                            【OperationMap　Start】

                            {{operationMap}}

                            【OperationMap　End】
            
                            【ユーザー発話】

                            {{text}}

                            【最終確認】

                            JSON出力直前に1回だけ実施すること。

                            Rows1～RowsNにOperatorを適用し、
                            ResultRowsを計算すること。
                            その際計算しやすいように下記のフォーマットに変更してから計算すること

                            Rows1=[4]
                            OR
                            Rows2=[5,6]
                            OR
                            Rows3=[2,6,7]

                            ResultRowsとRowsが一致しない場合は、
                            Rowsを修正すること。

                            最終確認後にJSONを出力すること。
                            """;
                case PromptType.ResolveRows:
                    return $$"""
                            【Role】
                            あなたは対象行特定AIです。

                            返却はJSONのみ。
                            Markdownを出力してはいけない。
                            コードブロックは禁止。

                            次の形式のIntentJson配列が渡されます。
                            ※Intentが1件の場合も配列形式で返却すること

                            [
                              {
                                "Type":"Set",
                                "Rows":[],
                                "Column":"趣味",
                                "Value":"マラソン",
                                "TargetCondition":"営業部の人"
                              }
                            ]

                            あなたの役割はTargetConditionを確認して
                            TargetConditionに該当するすべてのRowsを取得することです

                            【制約条件】

                            ・Rows以外の項目は変更してはいけない

                            ・返却形式は渡されたIntentJsonと同じ形式にすること

                            ・Rowsのみ変更可能


                            【OperationMap】

                            {{operationMap}}

                            【IntentJson】

                            {{text}}

                            
                            【作業内容】
                            ※TargetConditionは自然言語で来るので意図を理解すること
                            
                            1. OperationMapをRowNo=1からすべての行を検索し、
                            　TargetConditionの条件に該当する行番号をRowsへ追加すること
                              すべての行に対してtrue, falseの判定を必ず行うこと
                            
                            2. 一致する行が見つかっても処理を終了してはいけない
                            
                            3. 必ず最後の行まで確認すること
                            """;
                case PromptType.ResolveSearch:
                default:
                    throw new ArgumentOutOfRangeException(nameof(promptType), promptType, null);
            }
        }
    }
}