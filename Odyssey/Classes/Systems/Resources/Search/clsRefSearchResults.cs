// Odyssey SDK: clsRefSearchResults.cs
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under the GNU General Public License, version 3 only. See LICENSE.
// Distributed without any warranty; see LICENSE for the full terms.
// Reference comments describe source-level operations. Missing contract details
// are identified explicitly; consult Documentation for supported workflows.

using System;
using System.Collections;
using System.Collections.Generic;

namespace Odyssey.Classes.Systems.Resources.Search
{
    /// <summary>Provides ref search results functionality in the Odyssey.Classes.Systems.Resources.Search namespace.</summary>
    public sealed class clsRefSearchResults :
        IEnumerable<ReferenceSearchResult>
    {
        /// <summary>Stores the results.</summary>
        private readonly List<ReferenceSearchResult> _results;

        /// <summary>Stores the criteria.</summary>
        private readonly clsRefSearchCriteria _criteria;

        /// <summary>Initializes a new instance of <c>clsRefSearchResults</c>.</summary>
        public clsRefSearchResults()
        {
            _results = new List<ReferenceSearchResult>();
            StartedAt = DateTime.UtcNow;
        }

        /// <summary>Initializes a new instance of <c>clsRefSearchResults</c>.</summary>
        /// <param name="criteria">The criteria value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: criteria.</exception>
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

        /// <summary>Gets the count.</summary>
        public int Count
        {
            get { return _results.Count; }
        }

        /// <summary>Gets whether this object has results.</summary>
        public bool HasResults
        {
            get { return Count > 0; }
        }

        /// <summary>Gets the started at.</summary>
        public DateTime StartedAt { get; private set; }

        /// <summary>Gets the completed at.</summary>
        public DateTime? CompletedAt { get; private set; }

        /// <summary>Gets the was cancelled.</summary>
        public bool WasCancelled { get; private set; }

        /// <summary>Gets whether the complete condition holds. Detailed conditions are not yet documented.</summary>
        public bool IsComplete
        {
            get { return CompletedAt.HasValue; }
        }

        /// <summary>Gets the elapsed.</summary>
        public TimeSpan Elapsed
        {
            get
            {
                return (CompletedAt ?? DateTime.UtcNow) -
                       StartedAt;
            }
        }

        /// <summary>Gets the criteria.</summary>
        public clsRefSearchCriteria Criteria
        {
            get
            {
                return _criteria == null
                    ? null
                    : _criteria.Clone();
            }
        }

        /// <summary>Accesses the item at the supplied index.</summary>
        /// <param name="index">The index value.</param>
        public ReferenceSearchResult this[int index]
        {
            get { return _results[index].Clone(); }
        }

        /// <summary>Adds the current object.</summary>
        /// <param name="result">The result value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: result.</exception>
        public void Add(ReferenceSearchResult result)
        {
            EnsureNotComplete();

            if (result == null)
            {
                throw new ArgumentNullException("result");
            }

            _results.Add(result.Clone());
        }

        /// <summary>Adds range.</summary>
        /// <param name="results">The results value.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: results.</exception>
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

        /// <summary>Removes at.</summary>
        /// <param name="index">The index value.</param>
        public void RemoveAt(int index)
        {
            EnsureNotComplete();
            _results.RemoveAt(index);
        }

        /// <summary>Clears the current object.</summary>
        public void Clear()
        {
            EnsureNotComplete();
            _results.Clear();
        }

        /// <summary>Performs the to array operation.</summary>
        /// <returns>The value of <c>result</c>.</returns>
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

        /// <summary>Finds by resource type.</summary>
        /// <param name="extension">The extension value.</param>
        /// <returns>The value of <c>matches.ToArray()</c>.</returns>
        /// <exception cref="ArgumentException">An explicit check fails: A resource extension is required..</exception>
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

        /// <summary>Finds by resource name.</summary>
        /// <param name="resourceName">The resource name value.</param>
        /// <returns>The value of <c>matches.ToArray()</c>.</returns>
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

        /// <summary>Sorts by resource name.</summary>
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

        /// <summary>Opens result.</summary>
        /// <param name="index">The index value.</param>
        /// <param name="resourceHandler">The resource handler callback.</param>
        /// <exception cref="ArgumentNullException">An explicit check fails: resourceHandler.</exception>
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

        /// <summary>Performs the complete operation.</summary>
        /// <param name="wasCancelled">The was cancelled value.</param>
        public void Complete(bool wasCancelled)
        {
            EnsureNotComplete();

            WasCancelled = wasCancelled;
            CompletedAt = DateTime.UtcNow;
        }

        /// <summary>Gets enumerator.</summary>
        /// <returns>The resulting <c>IEnumerator&lt;ReferenceSearchResult&gt;</c> value. Detailed return conditions are not yet documented for this overload.</returns>
        public IEnumerator<ReferenceSearchResult> GetEnumerator()
        {
            foreach (ReferenceSearchResult result in _results)
            {
                yield return result.Clone();
            }
        }

        /// <summary>Gets enumerator.</summary>
        /// <returns>The value of <c>GetEnumerator()</c>.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>Checks not complete.</summary>
        /// <exception cref="InvalidOperationException">An explicit check fails: The search operation has already completed..</exception>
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