// -----------------------------------------------------------------------
// <copyright file="MaintainableSortByIdentifiers.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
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