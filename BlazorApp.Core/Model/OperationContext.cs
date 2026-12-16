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

        public IAIOperable? FindOperable(int rowNo, string column)
        {
            return Scopes
                .SelectMany(x => x.Operables)
                .FirstOrDefault(x =>
                {
                    var info =
                        (OperationInfo)x.CreateOperationInfo();

                    return info.RowNo == rowNo
                        && info.DisplayName == column;
                });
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
            var headers =
                rows.First()
                    .Select(x => x.Info.DisplayName)
                    .ToList();

            sb.AppendLine(
                $"RowNo|{string.Join("|", headers)}");

            int rowIndex = 0;

            foreach (var row in rows)
            {
                rowIndex++;

                var values = new List<string>();

                foreach (var item in row)
                {
                    var id = targetId++;

                    _operableMap[id] = item.Operable;

                    var value = $"{item.Info.Value}";

                    values.Add(value);
                }

                sb.AppendLine(
                    $"{rowIndex}|{string.Join("|", values)}");
            }

            return sb.ToString();
        }

        public IReadOnlyList<OperationInfo> CreateOperationInfos()
        {
            return Scopes
                .SelectMany(x => x.Operables)
                .Select(x => (OperationInfo)x.CreateOperationInfo())
                .OrderBy(x => x.RowNo)
                .ThenBy(x => x.ColNo)
                .ToList();
        }
    }

}
