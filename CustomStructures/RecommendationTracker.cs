using System;
using System.Collections.Generic;
using System.Linq;

namespace MunicipalServicesApp.CustomStructures
{
    public class RecommendationTracker
    {
        private readonly Dictionary<string, int> _searchCounts = new Dictionary<string, int>();

        public void RecordSearch(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) return;

            category = category.ToLower();
            if (_searchCounts.ContainsKey(category))
                _searchCounts[category]++;
            else
                _searchCounts[category] = 1;
        }

        public string GetTopCategory()
        {
            if (_searchCounts.Count == 0)
                return "No searches yet";

            return _searchCounts.OrderByDescending(x => x.Value).First().Key;
        }

        public IEnumerable<string> GetTopRecommendations(int count = 3)
        {
            if (_searchCounts.Count == 0)
                return new List<string> { "No recommendations" };

            return _searchCounts.OrderByDescending(x => x.Value)
                               .Take(count)
                               .Select(x => x.Key);
        }
    }
}