// -----------------------------------------------------------------------
// <copyright file="IDictionaryOfSets.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Util
{
    using System.Collections.Generic;

    /// <summary>
    ///     A <see cref="IDictionary{TKey,TValue}" /> between <typeparamref name="TKey" /> and a <see cref="ISet{T}" /> of
    ///     <typeparamref name="TSetValue" />
    /// </summary>
    /// <typeparam name="TKey"> The key type</typeparam>
    /// <typeparam name="TSetValue">
    ///     The type of the <see cref="ISet{T}" />
    /// </typeparam>
    public interface IDictionaryOfSets<TKey, TSetValue> : IDictionary<TKey, ISet<TSetValue>>
    {
        /// <summary>
        ///     Adds the specified value to the <paramref name="value" /> to the set corresponding to the specified
        ///     <paramref name="key" />
        /// </summary>
        /// <param name="key">
        ///     The key.
        /// </param>
        /// <param name="value">
        ///     The value.
        /// </param>
        void AddToSet(TKey key, TSetValue value);
    }
}