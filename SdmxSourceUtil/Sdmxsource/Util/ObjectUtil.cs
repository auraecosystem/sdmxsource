// -----------------------------------------------------------------------
// <copyright file="ObjectUtil.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtil.
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Util
{
    using System;
    using System.Collections;
    using System.Collections.Generic;

    using Org.Sdmxsource.Util.Attributes;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     Utility class providing helper methods for generic Objects.
    /// </summary>
    public static class ObjectUtil
    {
        /// <summary>
        ///     Determines whether the specified c1 contains all.
        /// </summary>
        /// <typeparam name="T">generic type</typeparam>
        /// <param name="c1">The c1.</param>
        /// <param name="c2">The c2.</param>
        /// <returns>True if all</returns>
        public static bool ContainsAll<T>(ICollection<T> c1, ICollection<T> c2)
        {
            if (c1 == null && c2 == null)
            {
                return true;
            }

            if (c2 == null)
            {
                return false;
            }

            if (c1 == null)
            {
                return false;
            }

            if (c1.Count != c2.Count)
            {
                return false;
            }

            if (!c1.ContainsAll(c2))
            {
                return false;
            }

            if (!c2.ContainsAll(c1))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Returns true if:
        /// <ul><li>Both Strings are null</li><li>Both Strings are equal</li></ul>
        /// </summary>
        /// <typeparam name="TObject">The type of the object.</typeparam>
        /// <param name="o1">First object</param>
        /// <param name="o2">Second object</param>
        /// <returns>
        /// True if both specified <paramref name="o2"/> and <paramref name="o1"/> are equal
        /// </returns>
        public static bool Equivalent<TObject>(TObject o1, TObject o2)
        {
            if (EqualityComparer<TObject>.Default.Equals(o1, o2))
            {
                return true;
            }

            if (EqualityComparer<TObject>.Default.Equals(o1, default(TObject)))
            {
                return false;
            }

            return o1.Equals(o2);
        }

        /// <summary>
        ///     The equivalent collection.
        /// </summary>
        /// <param name="c1">
        ///     The c 1.
        /// </param>
        /// <param name="c2">
        ///     The c 2.
        /// </param>
        /// <typeparam name="T">
        ///     Generic type param
        /// </typeparam>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public static bool EquivalentCollection<T>(ICollection<T> c1, ICollection<T> c2)
        {
            if (ReferenceEquals(c1, c2))
            {
                return true;
            }

            if (c1 == null || c2 == null)
            {
                return false;
            }

            if (!ContainsAll(c1, c2))
            {
                return false;
            }

            IEnumerator<T> it1 = c1.GetEnumerator();
            IEnumerator<T> it2 = c2.GetEnumerator();
            while (it1.MoveNext() && it2.MoveNext())
            {
                object obj1 = it1.Current;
                object obj2 = it2.Current;
                if (!Equivalent(obj1, obj2))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        ///     Returns true if:
        ///     <ul>
        ///         <li>Both Strings are null</li>
        ///         <li>Both Strings are equal</li>
        ///     </ul>
        /// </summary>
        /// <param name="s1">
        ///     The first string
        /// </param>
        /// <param name="s2">
        ///     The second string
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public static bool EquivalentString(string s1, string s2)
        {
            return string.Equals(s1, s2);

            ////return Equivalent(s1, s2);
        }

        /// <summary>
        ///     Returns true if the array is not null and has a size greater than zero.
        /// </summary>
        /// <param name="array">
        ///     Input array
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public static bool ValidArray([ValidatedNotNull]object[] array)
        {
            return array != null && array.Length > 0;
        }

        /// <summary>
        ///     Returns true if the array is not null and has a size greater than zero.
        /// </summary>
        /// <param name="array">
        ///     The array
        /// </param>
        /// <typeparam name="T">
        ///     The Type of <paramref name="array" />
        /// </typeparam>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public static bool ValidArray<T>([ValidatedNotNull]T[] array)
        {
            return array != null && array.Length > 0;
        }

        /// <summary>
        ///     Returns true if the collection is not null and has a size greater than zero.
        /// </summary>
        /// <param name="collection">
        ///     The collection to check
        /// </param>
        /// <typeparam name="T">
        ///     The type of the <paramref name="collection" />
        /// </typeparam>
        /// <returns>
        ///     true if the collection is not null and has a size greater than zero.
        /// </returns>
        public static bool ValidCollection<T>([ValidatedNotNull]ICollection<T> collection)
        {
            return collection != null && collection.Count > 0;
        }

        /// <summary>
        ///     Returns true if the collection is not null and has a size greater than zero.
        /// </summary>
        /// <param name="collection">
        ///     The collection to check
        /// </param>
        /// <returns>
        ///     true if the collection is not null and has a size greater than zero.
        /// </returns>
        public static bool ValidCollection(ICollection collection)
        {
            return collection != null && collection.Count > 0;
        }

        /// <summary>
        ///     Returns true if the Map is not null and has a size greater than zero.
        /// </summary>
        /// <param name="map">
        ///     The dictionary
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public static bool ValidMap(IDictionary map)
        {
            return map != null && map.Count > 0;
        }

        /// <summary>
        ///     Returns whether all of the objects are not null
        /// </summary>
        /// <param name="objects">
        ///     Objects params
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public static bool ValidObject([ValidatedNotNull]params object[] objects)
        {
            if (objects == null || objects.Length == 0)
            {
                return false;
            }

            foreach (object obj in objects)
            {
                if (obj == null)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        ///     Returns whether at least one of the strings is not null and has a length of greater than zero
        ///     after trimming the leading and trailing whitespace
        /// </summary>
        /// <param name="strings">
        ///     String array
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public static bool ValidOneString(params string[] strings)
        {
            if (strings != null)
            {
                foreach (string str in strings)
                {
                    if (!string.IsNullOrWhiteSpace(str))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        ///     Returns whether all of the strings are not null and have a length of greater than zero
        ///     after trimming the leading and trailing whitespace.
        /// </summary>
        /// <param name="strings">
        ///     Strings param
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public static bool ValidString([ValidatedNotNull]params string[] strings)
        {
            if (strings == null || strings.Length == 0)
            {
                return false;
            }

            foreach (string str in strings)
            {
                if (string.IsNullOrWhiteSpace(str))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        ///     The valid string.
        /// </summary>
        /// <param name="uri">
        ///     The uri.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public static bool ValidString([ValidatedNotNull]Uri uri)
        {
            return uri != null && !string.IsNullOrEmpty(uri.ToString());
        }

        /// <summary>
        /// A method to check if a string contains a valid BigDecimal
	    /// Valid values include: "123.456", "+1234.456", "-1234.456", "-.456", or "-456"
	    /// This was implemented to avoid having an additional dependency for trivial code.
        /// </summary>
        /// <param name="value">The string that possibly contains the number</param>
        /// <returns><c>true</c> if the string has a Decimal value</returns>
        public static bool ValidDecimal(string value)
        {
            if (!ValidString(value))
            {
                return false;
            }
            value = value.Trim();
            bool decimalPosition = false;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];

                // allow decimal position only once
                if (c == '.' && !decimalPosition)
                {
                    decimalPosition = true;
                }
                else if (((c < '0') || (c > '9')) && ((i > 0) || ((c != '-') && (c != '+'))))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// a method to check if a string contains a valid integer (not limit)
	    /// valid values include "-2147483648", "0", "-0000000000000000000005", or "2147483647"
	    /// this was implemented to avoid having an additional dependency for trivial code.
        /// </summary>
        /// <param name="value">the string that possibly contains the number</param>
        /// <returns><c>true</c> if the number is an integer</returns>
        public static bool ValidInt(string value)
        {
            if (!ValidString(value))
            {
                return false;
            }
            value = value.Trim();
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (((c < '0') || (c > '9')) && ((i > 0) || ((c != '-') && (c != '+'))))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Attempts to get an integer from a string
        /// </summary>
        /// <param name="value">The String that could contain an integer</param>
        /// <returns>The integer or null</returns>
        public static int? TryGet(string value)
        {
            value = value.Trim();
            if (!ValidInt(value))
            {
                return null;
            }

            return int.Parse(value);
        }

        /// <summary>
        /// Checks whether a string contains a valid boolean.
        /// Valid values include <see cref="bool.TrueString"/> and <see cref="bool.FalseString"/>.
        /// These are the values that are also used in <see cref="bool.Parse(string)"/>.
        /// </summary>
        /// <param name="value">The value to validate.</param>
        /// <returns><c>true</c> if the string is a boolean.</returns>
        public static bool ValidBoolean(string value)
        {
            if (!ValidString(value))
            {
                return false;
            }
            value = value.Trim();
            if (value.Equals(bool.TrueString) || value.Equals(bool.FalseString))
            {
                return true;
            }
            return false;
        }
    }
}