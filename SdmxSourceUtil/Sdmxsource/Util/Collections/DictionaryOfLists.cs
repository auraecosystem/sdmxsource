// -----------------------------------------------------------------------
// <copyright file="DictionaryOfLists.cs" company="EUROSTAT">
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
    ///     The mapped lists.
    /// </summary>
    /// <typeparam name="TKey">
    ///     The key type
    /// </typeparam>
    /// <typeparam name="TValue">
    ///     The value type
    /// </typeparam>
    public class DictionaryOfLists<TKey, TValue> : Dictionary<TKey, IList<TValue>>, IDictionaryOfLists<TKey, TValue>
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfLists{TKey,TValue}" /> class.
        /// </summary>
        public DictionaryOfLists()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfLists{TKey,TValue}" /> class.
        /// </summary>
        /// <param name="capacity">
        ///     The capacity.
        /// </param>
        public DictionaryOfLists(int capacity)
            : base(capacity)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfLists{TKey,TValue}" /> class.
        /// </summary>
        /// <param name="comparer">
        ///     The comparer.
        /// </param>
        public DictionaryOfLists(IEqualityComparer<TKey> comparer)
            : base(comparer)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfLists{TKey,TValue}" /> class.
        /// </summary>
        /// <param name="capacity">
        ///     The capacity.
        /// </param>
        /// <param name="comparer">
        ///     The comparer.
        /// </param>
        public DictionaryOfLists(int capacity, IEqualityComparer<TKey> comparer)
            : base(capacity, comparer)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfLists{TKey,TValue}" /> class.
        /// </summary>
        /// <param name="dictionary">
        ///     The dictionary.
        /// </param>
        public DictionaryOfLists(IDictionary<TKey, IList<TValue>> dictionary)
            : base(dictionary)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfLists{TKey,TValue}" /> class.
        /// </summary>
        /// <param name="dictionary">
        ///     The dictionary.
        /// </param>
        /// <param name="comparer">
        ///     The comparer.
        /// </param>
        public DictionaryOfLists(IDictionary<TKey, IList<TValue>> dictionary, IEqualityComparer<TKey> comparer)
            : base(dictionary, comparer)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DictionaryOfLists{TKey,TValue}" /> class.
        /// </summary>
        /// <param name="info">
        ///     The info.
        /// </param>
        /// <param name="context">
        ///     The context.
        /// </param>
        protected DictionaryOfLists(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}