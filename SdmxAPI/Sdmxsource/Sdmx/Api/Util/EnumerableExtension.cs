using System;
using System.Collections.Generic;
using System.Text;

namespace Org.Sdmxsource.Sdmx.Api.Util
{
    public static class EnumerableExtension
    {
        public static void SetElementAt<T>(this IEnumerable<T> source, int index, T value)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (index < 0) throw new ArgumentOutOfRangeException(nameof(index));

            // If the source is an IList<T>, set the element directly
            if (source is IList<T> list)
            {
                if (index >= list.Count)
                    throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");

                list[index] = value;
            }
            else
            {
                throw new NotSupportedException("The underlying collection does not support setting elements.");
            }
        }

        public static void Clear<T>(this IEnumerable<T> source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));

            // If the source is an IList<T>, clear the elements directly
            if (source is IList<T> list)
            {
                list.Clear();
            }
            else if (source is ICollection<T> collection)
            {
                collection.Clear();
            }
            else
            {
                throw new NotSupportedException("The underlying collection does not support clearing elements.");
            }
        }

        public static void Add<T>(this IEnumerable<T> source, T item)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));

            // If the source is an IList<T>, add the element directly
            if (source is IList<T> list)
            {
                list.Add(item);
            }
            else if (source is ICollection<T> collection)
            {
                collection.Add(item);
            }
            else
            {
                throw new NotSupportedException("The underlying collection does not support adding elements.");
            }
        }

        public static void AddAll<T>(this IEnumerable<T> source, IEnumerable<T> items)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (items == null) throw new ArgumentNullException(nameof(items));

            // If the source is an IList<T>, add the elements directly
            if (source is IList<T> list)
            {
                foreach (var item in items)
                {
                    list.Add(item);
                }
            }
            else if (source is ICollection<T> collection)
            {
                foreach (var item in items)
                {
                    collection.Add(item);
                }
            }
            else
            {
                throw new NotSupportedException("The underlying collection does not support adding elements.");
            }
        }
    }
}
