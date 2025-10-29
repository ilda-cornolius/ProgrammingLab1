using System.Collections.ObjectModel;
using System.Collections.Generic;

namespace LabAssignment1.Extensions
{
    /// <summary>
    /// Extension methods for ObservableCollection&lt;T&gt;
    /// </summary>
    public static class ObservableCollectionExtensions
    {
        /// <summary>
        /// Adds all elements in a List&lt;T&gt; to the end of the ObservableCollection&lt;T&gt; object.
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection</typeparam>
        /// <param name="collection">The ObservableCollection to add elements to</param>
        /// <param name="items">The List containing elements to add</param>
        public static void AddAll<T>(this ObservableCollection<T> collection, List<T> items)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            foreach (var item in items)
            {
                collection.Add(item);
            }
        }

        /// <summary>
        /// Removes all occurrences of items in a List&lt;T&gt; from an ObservableCollection&lt;T&gt; object.
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection</typeparam>
        /// <param name="collection">The ObservableCollection to remove elements from</param>
        /// <param name="itemsToRemove">The List containing elements to remove</param>
        public static void RemoveAll<T>(this ObservableCollection<T> collection, List<T> itemsToRemove)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));
            if (itemsToRemove == null)
                throw new ArgumentNullException(nameof(itemsToRemove));

            foreach (var item in itemsToRemove)
            {
                while (collection.Contains(item))
                {
                    collection.Remove(item);
                }
            }
        }
    }
}

