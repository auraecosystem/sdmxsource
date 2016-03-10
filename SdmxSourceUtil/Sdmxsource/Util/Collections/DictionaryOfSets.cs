// -----------------------------------------------------------------------
// <copyright file="DictionaryOfSets.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Util.Collections
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    ///     The dictionary of sets.
    /// </summary>
    /// <typeparam name="TKey">
    ///     The key type
    /// </typeparam>
    /// <typeparam name="TValue">
    ///     The <see cref="ISet{T}" /> type
    /// </typeparam>
    public class DictionaryOfSets<TKey, TValue> : Dictionary<TKey, ISet<TValue>>, IDictionaryOfSets<TKey, TValue>
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}" /> class.
        /// </summary>
        public DictionaryOfSets()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}" /> class.
        /// </summary>
        /// <param name="capacity">
        ///     The capacity.
        /// </param>
        public DictionaryOfSets(int capacity)
            : base(capacity)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}" /> class.
        /// </summary>
        /// <param name="comparer">
        ///     The comparer.
        /// </param>
        public DictionaryOfSets(IEqualityComparer<TKey> comparer)
            : base(comparer)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}" /> class.
        /// </summary>
        /// <param name="capacity">
        ///     The capacity.
        /// </param>
        /// <param name="comparer">
        ///     The comparer.
        /// </param>
        public DictionaryOfSets(int capacity, IEqualityComparer<TKey> comparer)
            : base(capacity, comparer)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}" /> class.
        /// </summary>
        /// <param name="dictionary">
        ///     The dictionary.
        /// </param>
        /// <param name="comparer">
        ///     The comparer.
        /// </param>
        public DictionaryOfSets(IDictionary<TKey, ISet<TValue>> dictionary, IEqualityComparer<TKey> comparer)
            : base(dictionary, comparer)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}" /> class.
        /// </summary>
        /// <param name="dictionary">
        ///     The dictionary.
        /// </param>
        public DictionaryOfSets(IDictionary<TKey, ISet<TValue>> dictionary)
            : base(dictionary)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}" /> class.
        /// </summary>
        /// <param name="info">
        ///     The info.
        /// </param>
        /// <param name="context">
        ///     The context.
        /// </param>
        protected DictionaryOfSets(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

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
        public void AddToSet(TKey key, TValue value)
        {
            ISet<TValue> set;
            if (!this.TryGetValue(key, out set))
            {
                set = new HashSet<TValue>();
                this.Add(key, set);
            }

            set.Add(value);
        }
    }
}