// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DictionaryOfSets.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The dictionary of sets.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Util.Collections
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    /// The dictionary of sets.
    /// </summary>
    /// <typeparam name="TKey">
    /// The key type
    /// </typeparam>
    /// <typeparam name="TValue">
    /// The <see cref="ISet{T}"/> type
    /// </typeparam>
    public class DictionaryOfSets<TKey, TValue> : Dictionary<TKey, ISet<TValue>>, IDictionaryOfSets<TKey, TValue>
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}"/> class.
        /// </summary>
        public DictionaryOfSets()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}"/> class.
        /// </summary>
        /// <param name="capacity">
        /// The capacity.
        /// </param>
        public DictionaryOfSets(int capacity)
            : base(capacity)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}"/> class.
        /// </summary>
        /// <param name="comparer">
        /// The comparer.
        /// </param>
        public DictionaryOfSets(IEqualityComparer<TKey> comparer)
            : base(comparer)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}"/> class.
        /// </summary>
        /// <param name="capacity">
        /// The capacity.
        /// </param>
        /// <param name="comparer">
        /// The comparer.
        /// </param>
        public DictionaryOfSets(int capacity, IEqualityComparer<TKey> comparer)
            : base(capacity, comparer)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}"/> class.
        /// </summary>
        /// <param name="dictionary">
        /// The dictionary.
        /// </param>
        /// <param name="comparer">
        /// The comparer.
        /// </param>
        public DictionaryOfSets(IDictionary<TKey, ISet<TValue>> dictionary, IEqualityComparer<TKey> comparer)
            : base(dictionary, comparer)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}"/> class.
        /// </summary>
        /// <param name="dictionary">
        /// The dictionary.
        /// </param>
        public DictionaryOfSets(IDictionary<TKey, ISet<TValue>> dictionary)
            : base(dictionary)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DictionaryOfSets{TKey,TValue}"/> class.
        /// </summary>
        /// <param name="info">
        /// The info.
        /// </param>
        /// <param name="context">
        /// The context.
        /// </param>
        protected DictionaryOfSets(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        #endregion
    }
}