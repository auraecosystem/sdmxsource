// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BaseConstantType.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Base class for Constant classes which glues them with the specified <typeparamref name="T" />
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    #region Using directives

    using System;

    #endregion

    /// <summary>
    /// Base class for Constant classes which glues them with the specified <typeparamref name="T"/>
    /// </summary>
    /// <typeparam name="T">
    /// The <c>enum</c> type
    /// </typeparam>
    public abstract class BaseConstantType<T>
        where T : struct, IConvertible
    {
        #region Fields

        /// <summary>
        ///     The <c>enum</c> value.
        /// </summary>
        private readonly T _enumType;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseConstantType{T}"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The <c>enum</c> Type.
        /// </param>
        protected BaseConstantType(T enumType)
        {
            this._enumType = enumType;
            if (!typeof(T).IsEnum)
            {
                throw new ArgumentException("T must be an enumerated type");
            }
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the <c>enum</c> value
        /// </summary>
        public T EnumType
        {
            get
            {
                return this._enumType;
            }
        }

        #endregion
    }
}