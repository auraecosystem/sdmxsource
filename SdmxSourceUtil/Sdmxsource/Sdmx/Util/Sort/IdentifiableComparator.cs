// -----------------------------------------------------------------------
// <copyright file="IdentifiableComparator.cs" company="EUROSTAT">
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
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///     The Identifiable Comparator.
    /// </summary>
    public class IdentifiableComparator : IComparer<IIdentifiableObject>
    {
        /// <summary>
        ///     Compares two identifiables by name or by Urn
        /// </summary>
        /// <returns>
        ///     A signed integer that indicates the relative values of <paramref name="x" /> and <paramref name="y" />, as shown in
        ///     the following table.Value Meaning Less than zero<paramref name="x" /> is less than <paramref name="y" />.Zero
        ///     <paramref name="x" /> equals <paramref name="y" />.Greater than zero<paramref name="x" /> is greater than
        ///     <paramref name="y" />.
        /// </returns>
        /// <param name="x">The first IIdentifiableObject to compare.</param>
        /// <param name="y">The second IIdentifiableObject to compare.</param>
        public int Compare(IIdentifiableObject x, IIdentifiableObject y)
        {
            string id1 = x.Id;
            string id2 = y.Id;

            int compare = string.Compare(id1, id2, StringComparison.Ordinal);

            if (compare == 0)
            {
                return Uri.Compare(
                    x.Urn, 
                    y.Urn, 
                    UriComponents.AbsoluteUri, 
                    UriFormat.SafeUnescaped, 
                    StringComparison.Ordinal);
            }

            return compare;
        }
    }
}