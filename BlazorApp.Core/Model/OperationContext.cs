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

            int id = 1;

            var map =
                Scopes.Select(scope =>
                {
                    return new
                    {
                        scope.DisplayName,

                        Operables = scope.Operables.Select(x =>
                        {
                            _operableMap[id] = x;

                            return new
                            {
                                Id = id++,
                                Info = x.CreateOperationInfo()
                            };
                        })
                    };
                });

            return JsonSerializer.Serialize(
                new
                {
                    Scopes = map
                });
        }

    }
}
