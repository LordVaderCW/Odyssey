using System;
using System.Collections;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Resources.Search
{
    public sealed class clsRefSearchResults :
        IEnumerable<ReferenceSearchResult>
    {
        private readonly List<ReferenceSearchResult> _results;

        private readonly clsRefSearchCriteria _criteria;

        public clsRefSearchResults()
        {
            _results = new List<ReferenceSearchResult>();
            StartedAt = DateTime.UtcNow;
        }

        public clsRefSearchResults(
            clsRefSearchCriteria criteria)
            : this()
        {
            if (criteria == null)
            {
                throw new ArgumentNullException("criteria");
            }

            _criteria = criteria.Clone();
        }

        public int Count
        {
            get { return _results.Count; }
        }

        public bool HasResults
        {
            get { return Count > 0; }
        }

        public DateTime StartedAt { get; private set; }

        public DateTime? CompletedAt { get; private set; }

        public bool WasCancelled { get; private set; }

        public bool IsComplete
        {
            get { return CompletedAt.HasValue; }
        }

        public TimeSpan Elapsed
        {
            get
            {
                return (CompletedAt ?? DateTime.UtcNow) -
                       StartedAt;
            }
        }

        public clsRefSearchCriteria Criteria
        {
            get
            {
                return _criteria == null
                    ? null
                    : _criteria.Clone();
            }
        }

        public ReferenceSearchResult this[int index]
        {
            get { return _results[index].Clone(); }
        }

        public void Add(ReferenceSearchResult result)
        {
            EnsureNotComplete();

            if (result == null)
            {
                throw new ArgumentNullException("result");
            }

            _results.Add(result.Clone());
        }

        public void AddRange(
            IEnumerable<ReferenceSearchResult> results)
        {
            EnsureNotComplete();

            if (results == null)
            {
                throw new ArgumentNullException("results");
            }

            foreach (ReferenceSearchResult result in results)
            {
                Add(result);
            }
        }

        public void RemoveAt(int index)
        {
            EnsureNotComplete();
            _results.RemoveAt(index);
        }

        public void Clear()
        {
            EnsureNotComplete();
            _results.Clear();
        }

        public ReferenceSearchResult[] ToArray()
        {
            ReferenceSearchResult[] result =
                new ReferenceSearchResult[_results.Count];

            for (int index = 0;
                 index < _results.Count;
                 index++)
            {
                result[index] = _results[index].Clone();
            }

            return result;
        }

        public ReferenceSearchResult[] FindByResourceType(
            string extension)
        {
            if (String.IsNullOrWhiteSpace(extension))
            {
                throw new ArgumentException(
                    "A resource extension is required.",
                    "extension");
            }

            extension = extension.Trim().TrimStart('.');

            List<ReferenceSearchResult> matches =
                new List<ReferenceSearchResult>();

            foreach (ReferenceSearchResult result in _results)
            {
                string type = result.ResourceType ??
                              String.Empty;

                if (String.Equals(
                    type.TrimStart('.'),
                    extension,
                    StringComparison.OrdinalIgnoreCase))
                {
                    matches.Add(result.Clone());
                }
            }

            return matches.ToArray();
        }

        public ReferenceSearchResult[] FindByResourceName(
            string resourceName)
        {
            List<ReferenceSearchResult> matches =
                new List<ReferenceSearchResult>();

            foreach (ReferenceSearchResult result in _results)
            {
                if (String.Equals(
                    result.ResourceName,
                    resourceName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    matches.Add(result.Clone());
                }
            }

            return matches.ToArray();
        }

        public void SortByResourceName()
        {
            _results.Sort(
                delegate(
                    ReferenceSearchResult first,
                    ReferenceSearchResult second)
                {
                    return String.Compare(
                        first.FileName,
                        second.FileName,
                        StringComparison.OrdinalIgnoreCase);
                });
        }

        public void OpenResult(
            int index,
            Action<ReferenceSearchResult> resourceHandler)
        {
            if (resourceHandler == null)
            {
                throw new ArgumentNullException(
                    "resourceHandler");
            }

            resourceHandler(_results[index].Clone());
        }

        public void Complete(bool wasCancelled)
        {
            EnsureNotComplete();

            WasCancelled = wasCancelled;
            CompletedAt = DateTime.UtcNow;
        }

        public IEnumerator<ReferenceSearchResult> GetEnumerator()
        {
            foreach (ReferenceSearchResult result in _results)
            {
                yield return result.Clone();
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private void EnsureNotComplete()
        {
            if (IsComplete)
            {
                throw new InvalidOperationException(
                    "The search operation has already completed.");
            }
        }
    }
}