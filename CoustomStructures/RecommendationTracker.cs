using System;
using System.Collections.Generic;
using System.Linq;

namespace MunicipalServicesApp.CustomStructures
{
    /// <summary>
    /// Custom data structure that combines a Dictionary and Priority Queue
    /// for efficient event recommendations based on user behavior
    /// </summary>
    public class SmartEventRecommender
    {
        private Dictionary<string, int> _categoryWeights;
        private Dictionary<string, DateTime> _lastViewed;
        private List<string> _searchHistory;
        private int _maxHistorySize;

        public SmartEventRecommender(int maxHistorySize = 50)
        {
            _categoryWeights = new Dictionary<string, int>();
            _lastViewed = new Dictionary<string, DateTime>();
            _searchHistory = new List<string>();
            _maxHistorySize = maxHistorySize;
        }

        // Custom method to record user interaction
        public void RecordUserAction(string category, string actionType = "view")
        {
            if (string.IsNullOrWhiteSpace(category)) return;

            category = category.ToLower();

            // Update category weights based on action type
            int weightIncrease = actionType == "search" ? 3 :
                               actionType == "view" ? 2 : 1;

            if (_categoryWeights.ContainsKey(category))
                _categoryWeights[category] += weightIncrease;
            else
                _categoryWeights[category] = weightIncrease;

            // Update last viewed timestamp
            _lastViewed[category] = DateTime.Now;

            // Add to search history (maintain size limit)
            if (actionType == "search")
            {
                _searchHistory.Add(category);
                if (_searchHistory.Count > _maxHistorySize)
                    _searchHistory.RemoveAt(0);
            }
        }

        // Custom method to get smart recommendations
        public List<string> GetSmartRecommendations(int count = 3)
        {
            if (_categoryWeights.Count == 0)
                return new List<string> { "Browse events to get recommendations" };

            // Calculate scores based on weight and recency
            var scoredCategories = _categoryWeights.Select(category =>
            {
                double recencyScore = 0;
                if (_lastViewed.ContainsKey(category.Key))
                {
                    var hoursSinceView = (DateTime.Now - _lastViewed[category.Key]).TotalHours;
                    recencyScore = Math.Max(0, 24 - hoursSinceView) / 24.0; // Normalize to 0-1
                }

                double frequencyScore = Math.Log(category.Value + 1); // Log scale for frequency

                return new
                {
                    Category = category.Key,
                    Score = frequencyScore * 0.7 + recencyScore * 0.3 // Weighted score
                };
            });

            return scoredCategories
                .OrderByDescending(x => x.Score)
                .Take(count)
                .Select(x => x.Category)
                .ToList();
        }

        // Custom method to get trending categories (based on recent activity)
        public List<string> GetTrendingCategories(int count = 3)
        {
            // Use Skip and Take instead of TakeLast for .NET Framework compatibility
            var recentSearches = _searchHistory
                .Skip(Math.Max(0, _searchHistory.Count - 10)) // Last 10 searches
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .Take(count)
                .Select(g => g.Key)
                .ToList();

            return recentSearches.Any() ? recentSearches : GetSmartRecommendations(count);
        }

        // Custom method to clear user history
        public void ClearUserHistory()
        {
            _categoryWeights.Clear();
            _lastViewed.Clear();
            _searchHistory.Clear();
        }

        // Custom property to get most popular category
        public string MostPopularCategory
        {
            get
            {
                return _categoryWeights.Count == 0 ?
                    "No data yet" :
                    _categoryWeights.OrderByDescending(x => x.Value).First().Key;
            }
        }

        // Custom property to get total interactions
        public int TotalInteractions => _categoryWeights.Sum(x => x.Value);

        public override string ToString()
        {
            return $"SmartRecommender: {_categoryWeights.Count} categories, {TotalInteractions} interactions";
        }
    }

    /// <summary>
    /// Custom Circular Buffer for recent items with fixed size
    /// </summary>
    public class CircularBuffer<T>
    {
        private T[] _buffer;
        private int _head;
        private int _tail;
        private int _count;
        private readonly int _capacity;

        public CircularBuffer(int capacity)
        {
            _capacity = capacity;
            _buffer = new T[capacity];
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        public void Enqueue(T item)
        {
            _buffer[_head] = item;
            _head = (_head + 1) % _capacity;

            if (_count == _capacity)
                _tail = (_tail + 1) % _capacity;
            else
                _count++;
        }

        public T Dequeue()
        {
            if (_count == 0)
                throw new InvalidOperationException("Buffer is empty");

            T item = _buffer[_tail];
            _tail = (_tail + 1) % _capacity;
            _count--;
            return item;
        }

        public T Peek()
        {
            if (_count == 0)
                throw new InvalidOperationException("Buffer is empty");

            return _buffer[_tail];
        }

        public IEnumerable<T> GetBufferContents()
        {
            for (int i = 0; i < _count; i++)
            {
                yield return _buffer[(_tail + i) % _capacity];
            }
        }

        public int Count => _count;
        public int Capacity => _capacity;
        public bool IsEmpty => _count == 0;
        public bool IsFull => _count == _capacity;
    }
}