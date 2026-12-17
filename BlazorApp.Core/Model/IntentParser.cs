using BlazorApp.Core.Enums;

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

                            【Step1作業内容】
                            
                            Intent出力形式例:

                            [
                                {
                                  "Type":"Set",
                                  "SetColumn":"趣味",
                                  "SetValue":"マラソン",
                                  "RawText":"田中さんまたは年齢40歳未満の人の趣味をマラソンに変えて",
                                  "Reason":{
                                    "Conditions":[
                                        {
                                            "Id":"C1",
                                            "Column":"名前",
                                            "Operator":"LIKE",
                                            "Value":"田中%"
                                        },
                                        {
                                          "Id": "C2",
                                          "Column": "年齢",
                                          "Operator": "<",
                                          "Value": "40"
                                        }
                                    ],
                                    "Expression":"C1 OR C2"
                                  }
                                }                           
                            ]
                            【定義】
                            ・Type：実行する操作の種類。Intent
                              Typeの種類は下記4つから選択
                              Set : 値を変更
                              Submit : 実行
                              Undo : 元に戻す
                              Select : 選択

                            ・SetColumn
                              Rowsを選択するための条件一覧

                            ・SetValue
                              設定する値

                            ・RawText
                              ユーザーの発話から、このIntentに対応する原文をそのまま抽出する。
                              省略・要約・言い換えは禁止

                            ・Id
                              Conditionを識別するためのID

                            ・Column
                              Conditionを評価する対象列名

                            ・Operator
                              比較演算子
                              =、!=、>、<、>=、<=、LIKE を使用可能

                            ・Value
                              Conditionと比較する値

                            ・Expression
                              Conditionsを結合する論理式
                              AND、OR、NOT、() を使用可能
                              
                            【Intentが判断できない場合】
                            Intentに一致しなければ[]で返却。

                            【OperationMap　Start】

                            {{operationMap}}

                            【OperationMap　End】
            
                            【ユーザー発話】

                            {{text}}

                            """;
                case PromptType.ResolveRows:
                    return $$"""
                            【Role】

                            あなたは条件一致判定AIです。

                            【禁止事項】
                            返却はJSONのみ。
                            Markdown禁止。
                            コードブロック禁止。
                            ConditionおよびExpressionは変更・追加・削除してはいけない。
                            推論は禁止。必ず比較表すること
                          
                            出力例
                            {
                              "Conditions":[

                              ---1件目----
                                {
                                  "Id":"C1",
                                  "Condition":"部署=開発部",
                                  "Rows":[0,1,1,0,0…]
                                },

                              ---2件目----
                                {
                                  "Id":"C2",
                                  "Condition":"会社=関西システム",
                                  "Rows":[0,0,0,1,1…]
                                }
                              ],
                              "Expression":"C1 OR C2"
                            }

                            【作業手順】

                            1. Conditionsの1件目を取得

                            2. 新規でRows=[] を作成

                            3. OperationMapのRow1を評価

                            4. 一致なら1をRowsの末尾に追加
                               不一致なら0をRowsの末尾に追加

                            5. Row2を評価

                            6. 一致なら1をRowsの末尾に追加
                               不一致なら0をRowsの末尾に追加

                            7. 最後のRowまで繰り返す

                            8. 完成したRowsを現在のConditionへ設定

                            9. 2件目へ進み、新たに手順2から繰り返す
                            　前のConditionからの推論は禁止とする。忘れなさい。

                            【OperationMap】
                            
                            {{operationMap}}
                            
                            【ReasonJson】
                            
                            {{text}}

                            """;
                case PromptType.ResolveSearch:
                default:
                    throw new ArgumentOutOfRangeException(nameof(promptType), promptType, null);
            }
        }
    }
}

                            //【Step2作業内容】

                            //各ConditionについてOperationMapの全Rowを先頭から最後まで順番に確認すること。

                            //RowごとにConditionを評価し、
                            //一致なら1、
                            //不一致なら0
                            //をRowsに格納すること。

                            //Rowsの要素数はOperationMapのRow数と必ず一致しなければならない。

                            //出力例

                            //[
                            //    {
                            //      "Type":"Set",
                            //      "Column":"趣味",
                            //      "Value":"マラソン",
                            //      "Confidence":0.82,
                            //      "Reason":
                            //      {
                            //        "Conditions":
                            //        [
                            //          {
                            //            "Id":"C1",
                            //            "Condition":"部署=開発部",
                            //            "Rows":[1,0,1,0,1,1…]
                            //          },
                            //          {
                            //            "Id":"C2",
                            //            "Condition":"会社=関西システム",
                            //            "Rows":[1,0,1,1,1,1…]
                            //          }
                            //        ],
                            //        "Expression":"C1 OR C2"
                            //      }
                            //    }
                            //]
                            //Conditions以外の項目は変更してはいけない。
                            //Expressionは変更してはいけない。
                            //最終的なRowsは再確認後の結果を出力すること。
                            //【Step2作業内容】

                            //各ConditionについてOperationMapの全Rowを先頭から最後まで順番に確認すること。

                            //RowごとにConditionを評価し、
                            //一致なら1、
                            //不一致なら0
                            //をRowsに格納すること。

                            //Rowsの要素数はOperationMapのRow数と必ず一致しなければならない。

                            //出力例

                            //[
                            //    {
                            //      "Type":"Set",
                            //      "Column":"趣味",
                            //      "Value":"マラソン",
                            //      "Confidence":0.82,
                            //      "Reason":
                            //      {
                            //        "Conditions":
                            //        [
                            //          {
                            //            "Id":"C1",
                            //            "Condition":"部署=開発部",
                            //            "Rows":[1,0,1,0,1,1…]
                            //          },
                            //          {
                            //            "Id":"C2",
                            //            "Condition":"会社=関西システム",
                            //            "Rows":[1,0,1,1,1,1…]
                            //          }
                            //        ],
                            //        "Expression":"C1 OR C2"
                            //      }
                            //    }
                            //]
                            //Conditions以外の項目は変更してはいけない。
                            //Expressionは変更してはいけない。
                            //最終的なRowsは再確認後の結果を出力すること。
