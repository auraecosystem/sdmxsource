// -----------------------------------------------------------------------
// <copyright file="BaseConstantType.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    #region Using directives

    using System;

    #endregion

    /// <summary>
    ///     Base class for Constant classes which glues them with the specified <typeparamref name="T" />
    /// </summary>
    /// <typeparam name="T">
    ///     The <c>enum</c> type
    /// </typeparam>
    public abstract class BaseConstantType<T>
        where T : struct, IConvertible
    {
        /// <summary>
        ///     The <c>enum</c> value.
        /// </summary>
        private readonly T _enumType;

        /// <summary>
        ///     Initializes a new instance of the <see cref="BaseConstantType{T}" /> class.
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> Type.
        /// </param>
        protected BaseConstantType(T enumType)
        {
            this._enumType = enumType;
            if (!typeof(T).IsEnum)
            {
                throw new ArgumentException("T must be an enumerated type");
            }
        }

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

        /// <summary>
        ///     Attributes the specified constant type.
        /// </summary>
        /// <param name="constantType">Type of the constant.</param>
        /// <returns></returns>
        public static implicit operator T(BaseConstantType<T> constantType)
        {
            return constantType == null ? default(T) : constantType.EnumType;
        }

        /// <summary>
        /// To the type of The enumeration.
        /// </summary>
        /// <returns>The enumeration type</returns>
        public T ToEnumType()
        {
            return this.EnumType;
        }
    }
}