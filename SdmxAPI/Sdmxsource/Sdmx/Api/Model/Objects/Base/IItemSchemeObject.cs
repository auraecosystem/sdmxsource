// -----------------------------------------------------------------------
// <copyright file="IItemSchemeObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     An ItemScheme contains a list of items
    /// </summary>
    /// <typeparam name="T">
    ///     The item type. Which is a <see cref="IItemObject" /> based class
    /// </typeparam>
    public interface IItemSchemeObject<T> : IMaintainableObject
        where T : IItemObject
    {
        /// <summary>
        ///     Gets the list of items contained within this scheme.
        ///     <p />
        ///     <b>NOTE</b>The list is a copy so modify the returned set will not
        ///     be reflected in the IItemSchemeObject instance
        /// </summary>
        //// TODO Use ReadOnlyCollection<T> to avoid copying the list.
        IList<T> Items { get; }

        /// <summary>
        ///     Gets a value indicating whether this is a partial item scheme.
        ///     Gets a value indicating whether the is a partial item scheme.
        /// </summary>
        bool Partial { get; }

        /// <summary>
        ///     Filters the items.
        /// </summary>
        /// <param name="filterIds">The filter ids.</param>
        /// <param name="isKeepSet">if set to <c>true</c> [is keep set].</param>
        /// <returns>A new <see cref="IItemSchemeObject{T}" /> with filtered items</returns>
        IItemSchemeObject<T> FilterItems(ICollection<string> filterIds, bool isKeepSet);
    }
}