// -----------------------------------------------------------------------
// <copyright file="MaintainableSortByIdentifiers.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Util.Sort
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The maintainable sort by identifiers.
    /// </summary>
    /// <typeparam name="T">
    ///     Generic type param
    /// </typeparam>
    public class MaintainableSortByIdentifiers<T> : IComparer<T>
        where T : IMaintainableObject
    {
        private static readonly MaintainableSortByIdentifiers<T> _instance = new MaintainableSortByIdentifiers<T>();

        /// <summary>
        /// Gets an instance of this class
        /// </summary>
        public static MaintainableSortByIdentifiers<T> Instance => _instance;

        /// <summary>
        ///     Compares two objects and returns a value indicating whether one is less than, equal to, or greater than the other.
        /// </summary>
        /// <returns>
        ///     A signed integer that indicates the relative values of <paramref name="x" /> and <paramref name="y" />, as shown in
        ///     the following table.Value Meaning Less than zero<paramref name="x" /> is less than <paramref name="y" />.Zero
        ///     <paramref name="x" /> equals <paramref name="y" />.Greater than zero<paramref name="x" /> is greater than
        ///     <paramref name="y" />.
        /// </returns>
        /// <param name="x">The first object to compare.</param>
        /// <param name="y">The second object to compare.</param>
        public int Compare(T x, T y)
        {
            if (EqualityComparer<T>.Default.Equals(x, y))
            {
                return 0;
            }

            if (EqualityComparer<T>.Default.Equals(x, default(T)))
            {
                return -1;
            }

            if (EqualityComparer<T>.Default.Equals(y, default(T)))
            {
                return 1;
            }

            int comp = string.CompareOrdinal(x.StructureType.StructureType, y.StructureType.StructureType);
            if (comp != 0)
            {
                return comp;
            }

            string agencyId1 = x.AgencyId;
            string agencyId2 = y.AgencyId;
            comp = string.CompareOrdinal(agencyId1, agencyId2);
            if (comp != 0)
            {
                return comp;
            }

            string id1 = x.Id;
            string id2 = y.Id;
            comp = string.CompareOrdinal(id1, id2);
            if (comp != 0)
            {
                return comp;
            }

            string v1 = x.Version;
            string v2 = y.Version;
            if (v1.Equals(v2))
            {
                // SHOULD NEVER HAPPEN
                // TODO why?
                return -1;
            }

            return VersionableUtil.IsHigherVersion(v2, v1) ? -1 : 1;
        }
    }
}