// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TertiaryBool.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   The tertiary bool enum type.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     An alternative to Boolean which supplements the true and false values with a third value of "UNSET".
    /// </summary>
    public enum TertiaryBoolEnumType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     The true.
        /// </summary>
        True, 

        /// <summary>
        ///     The false.
        /// </summary>
        False, 

        /// <summary>
        ///     The unset.
        /// </summary>
        Unset
    }

    /// <summary>
    ///     An alternative to Boolean which supplements the true and false values with a third value of "UNSET".
    /// </summary>
    public class TertiaryBool : BaseConstantType<TertiaryBoolEnumType>
    {
        #region Static Fields

        /// <summary>
        ///     The instances.
        /// </summary>
        private static readonly Dictionary<TertiaryBoolEnumType, TertiaryBool> Instances =
            new Dictionary<TertiaryBoolEnumType, TertiaryBool>
                {
                    {
                        TertiaryBoolEnumType.True, 
                        new TertiaryBool(TertiaryBoolEnumType.True, true)
                    }, 
                    {
                        TertiaryBoolEnumType.False, 
                        new TertiaryBool(TertiaryBoolEnumType.False, false)
                    }, 
                    {
                        TertiaryBoolEnumType.Unset, 
                        new TertiaryBool(TertiaryBoolEnumType.Unset, false)
                    }
                };

        #endregion

        #region Fields

        /// <summary>
        ///     The _is true.
        /// </summary>
        private readonly bool _isTrue;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="TertiaryBool"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The enum type.
        /// </param>
        /// <param name="isTrue">
        /// The is true.
        /// </param>
        private TertiaryBool(TertiaryBoolEnumType enumType, bool isTrue)
            : base(enumType)
        {
            this._isTrue = isTrue;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets all instances for this type
        /// </summary>
        public static IEnumerable<TertiaryBool> Values
        {
            get
            {
                return Instances.Values;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether is true.
        /// </summary>
        public bool IsTrue
        {
            get
            {
                return this._isTrue;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the instance of <see cref="TertiaryBool"/> mapped to <paramref name="enumType"/>
        /// </summary>
        /// <param name="enumType">
        /// The <c>enum</c> type
        /// </param>
        /// <returns>
        /// the instance of <see cref="TertiaryBool"/> mapped to <paramref name="enumType"/>
        /// </returns>
        public static TertiaryBool GetFromEnum(TertiaryBoolEnumType enumType)
        {
            TertiaryBool output;
            if (Instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }

        /// <summary>
        /// The parse boolean.
        /// </summary>
        /// <param name="value">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="TertiaryBool"/> .
        /// </returns>
        public static TertiaryBool ParseBoolean(bool? value)
        {
            /* $$$   boolean null? */
            if (value == null)
            {
                return GetFromEnum(TertiaryBoolEnumType.Unset);
            }

            if (value == true)
            {
                return GetFromEnum(TertiaryBoolEnumType.True);
            }

            return GetFromEnum(TertiaryBoolEnumType.False);
        }

        /// <summary>
        ///     The is set.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public bool IsSet()
        {
            return this.EnumType != TertiaryBoolEnumType.Unset;
        }

        /// <summary>
        ///     The is unset.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public bool IsUnset()
        {
            return this.EnumType == TertiaryBoolEnumType.Unset;
        }

        #endregion
    }
}