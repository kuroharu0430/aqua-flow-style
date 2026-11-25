using BlazorApp.Core.Component;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BlazorApp.Core.Model
{
    public sealed class OperationContext
    {
        private readonly Dictionary<int, IAIOperable> _operableMap = [];
        private readonly List<AIInteractionScope> _scopes = [];

        public IReadOnlyList<AIInteractionScope> Scopes => _scopes;

        public void Register(AIInteractionScope scope)
        {
            _scopes.Add(scope);
        }

        public void Unregister(AIInteractionScope scope)
        {
            _scopes.Remove(scope);
        }


        public IAIOperable? FindOperable(int targetId)
        {
            _operableMap.TryGetValue(targetId, out var operable);

            return operable;
        }

        public string CreateOperationMap()
        {
            _operableMap.Clear();

            int targetId = 1;

            var items =
                Scopes
                .SelectMany(x => x.Operables)
                .Select(x => new
                {
                    Operable = x,
                    Info = (OperationInfo)x.CreateOperationInfo()
                })
                .OrderBy(x => x.Info.RowNo)
                .ThenBy(x => x.Info.ColNo)
                .ToList();

            var rows = items
                .GroupBy(x => x.Info.RowNo)
                .OrderBy(x => x.Key)
                .ToList();

            if (!rows.Any())
            {
                return string.Empty;
            }

            var sb = new StringBuilder();

            // Header
            var headerRow = rows.First();

            sb.Append("| [Header] | ");
            sb.Append(string.Join(" | ",
                headerRow.Select(x => x.Info.DisplayName)));
            sb.AppendLine(" |");

            sb.Append("| --- | ");
            sb.Append(string.Join(" | ",
                headerRow.Select(_ => "---")));
            sb.AppendLine(" |");

            // Data
            int rowNo = 0;

            foreach (var row in rows)
            {
                sb.Append($"| [行番号={rowNo}] | ");

                sb.Append(string.Join(" | ",
                    row.Select(x =>
                    {
                        var id = targetId++;

                        _operableMap[id] = x.Operable;

                        return $"{x.Info.Value} [TargetId={id}]";
                    })));

                sb.AppendLine(" |");

                rowNo++;
            }

            return sb.ToString();
        }
    }
}
