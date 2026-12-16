using BlazorApp.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BlazorApp.Core.Utility
{
    public static class IntentResolver
    {

        public static bool[] CreateMask(
            object?[] values,
            OperationDataType dataType,
            string op,
            string value)
        {
            var result = new bool[values.Length];

            for (var i = 0; i < values.Length; i++)
            {
                result[i] = dataType switch
                {
                    OperationDataType.Text =>
                        EvaluateText(values[i], op, value),

                    OperationDataType.Number =>
                        EvaluateNumber(values[i], op, value),

                    OperationDataType.Date =>
                        EvaluateDate(values[i], op, value),

                    _ => false
                };
            }

            return result;
        }

        private static bool IsLike(string value, string pattern)
        {
            if (pattern.StartsWith("%")
                && pattern.EndsWith("%"))
            {
                return value.Contains(
                    pattern.Trim('%'));
            }

            if (pattern.StartsWith("%"))
            {
                return value.EndsWith(
                    pattern.TrimStart('%'));
            }

            if (pattern.EndsWith("%"))
            {
                return value.StartsWith(
                    pattern.TrimEnd('%'));
            }

            return value == pattern;
        }

        public static List<int> ToRowsFromConditions(ReasonInfo reson)
        {
            // 元のreson壊さないようにLocal変数にしておく
            var expression = reson.Expression ?? string.Empty;
            var conditioons = reson.Conditions.ToList();

            var LastTempId = 1;
            // 括弧内の評価を先に行う
            while (expression.Contains(")"))
            {
                var close = expression.IndexOf(')');
                var open = expression[..close].LastIndexOf('(');
                var inner = expression.Substring(open + 1, close - open - 1);
                // inner評価
                var newMask = EvaluateExpression(inner, conditioons);
                var newConditionInfo = new ConditionInfo
                {
                    Id = "Temp" + LastTempId++,
                    ResultMask = newMask
                };
                conditioons.Add(newConditionInfo);
                // 文字列から（）内をRemove
                expression = expression.Remove(open, close - open + 1);
                // 文字列に評価後のMaskを挿入
                expression = expression.Insert(open, newConditionInfo.Id);
            }

            var finalMask = EvaluateExpression(expression, conditioons);

            return finalMask
                .Select((x, i) => new { x, i })
                .Where(x => x.x)
                .Select(x => x.i)
                .ToList();
        }

        private static bool EvaluateText(
            object? value,
            string op,
            string target)
        {
            var text = value?.ToString() ?? string.Empty;

            return op switch
            {
                "=" => string.Equals(text, target, StringComparison.OrdinalIgnoreCase),

                "!=" => !string.Equals(text, target, StringComparison.OrdinalIgnoreCase),

                "LIKE" => IsLike(text, target),

                _ => false
            };
        }

        private static bool EvaluateNumber(
            object? value,
            string op,
            string target)
        {
            if (!decimal.TryParse(value?.ToString(), out var left))
                return false;

            if (!decimal.TryParse(target, out var right))
                return false;

            return op switch
            {
                "=" => left == right,
                "!=" => left != right,

                ">" => left > right,
                ">=" => left >= right,

                "<" => left < right,
                "<=" => left <= right,

                _ => false
            };
        }

        private static bool EvaluateDate(
            object? value,
            string op,
            string target)
        {
            if (!DateTime.TryParse(value?.ToString(), out var left))
                return false;

            if (!DateTime.TryParse(target, out var right))
                return false;

            return op switch
            {
                "=" => left == right,
                "!=" => left != right,

                ">" => left > right,
                ">=" => left >= right,

                "<" => left < right,
                "<=" => left <= right,

                _ => false
            };
        }

        private static bool EvaluateBool(
            object? value,
            string op,
            string target)
        {
            if (!bool.TryParse(value?.ToString(), out var left))
                return false;

            if (!bool.TryParse(target, out var right))
                return false;

            return op switch
            {
                "=" => left == right,
                "!=" => left != right,

                _ => false
            };
        }

        private static bool[] And(
            bool[] left,
            bool[] right)
        {
            var result = new bool[left.Length];

            for (var i = 0; i < left.Length; i++)
            {
                result[i] = left[i] && right[i];
            }

            return result;
        }

        private static bool[] Or(
            bool[] left,
            bool[] right)
        {
            var result = new bool[left.Length];

            for (var i = 0; i < left.Length; i++)
            {
                result[i] = left[i] || right[i];
            }

            return result;
        }


        public static bool[] EvaluateExpression(
            string expression,
            List<ConditionInfo> conditions)
        {
            var parts = expression.Split(' ');

            var result =
                conditions!
                    .First(x => x.Id == parts[0])
                    .ResultMask!;

            for (var i = 1; i < parts.Length; i += 2)
            {
                var op = parts[i];

                var next =
                    conditions!
                        .First(x => x.Id == parts[i + 1])
                        .ResultMask!;

                result = op switch
                {
                    "AND" => And(result, next),
                    "OR" => Or(result, next),
                    _ => throw new InvalidOperationException()
                };
            }

            return result;
        }
    }
    public sealed class ExpressionNode
    {
        public string? Id { get; init; }

        public string? Operator { get; init; }

        public ExpressionNode? Left { get; init; }

        public ExpressionNode? Right { get; init; }
    }

    public enum OperationDataType
    {
        Text,
        Number,
        Date,
        Boolean
    }
}
