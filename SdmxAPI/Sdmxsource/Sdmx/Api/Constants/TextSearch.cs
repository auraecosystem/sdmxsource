// -----------------------------------------------------------------------
// <copyright file="TextSearch.cs" company="">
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
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Exception;

    #endregion

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public enum TextSearchEnumType
    {
        /// <summary>
        /// The contains
        /// </summary>
        Contains,

        /// <summary>
        /// The start with
        /// </summary>
        StartsWith,

        /// <summary>
        /// The end with
        /// </summary>
        EndsWith,

        /// <summary>
        /// The does not contain
        /// </summary>
        DoesNotContain,

        /// <summary>
        /// The does not start with
        /// </summary>
        DoesNotStartWith,

        /// <summary>
        /// The does not end with
        /// </summary>
        DoesNotEndWith,

        /// <summary>
        /// The equal
        /// </summary>
        Equal,

        /// <summary>
        /// The not equal
        /// </summary>
        NotEqual
    }


    /// <summary>
    /// The text search
    /// </summary>
    public class TextSearch : BaseConstantType<TextSearchEnumType>
    {

        #region Static Fields

        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<TextSearchEnumType, TextSearch> Instances =
            new Dictionary<TextSearchEnumType, TextSearch>
                {
                    {
                        TextSearchEnumType.Contains, 
                        new TextSearch(
                        TextSearchEnumType.Contains, 
                        "contains")
                    }, 
                    {
                        TextSearchEnumType.StartsWith, 
                        new TextSearch(
                        TextSearchEnumType.StartsWith, 
                        "startswith")
                    }, 
                    {
                        TextSearchEnumType.EndsWith, 
                        new TextSearch(
                        TextSearchEnumType.EndsWith, 
                        "endswith")
                    }, 
                    {
                        TextSearchEnumType.DoesNotContain, 
                        new TextSearch(
                        TextSearchEnumType.DoesNotContain, 
                        "doesnotcontain")
                    }, 
                    {
                        TextSearchEnumType.DoesNotStartWith, 
                        new TextSearch(
                        TextSearchEnumType.DoesNotStartWith, 
                        "doesnotstartwith")
                    }, 
                    {
                        TextSearchEnumType.DoesNotEndWith, 
                        new TextSearch(
                        TextSearchEnumType.DoesNotEndWith, 
                        "doesnotendwith")
                    }, 
                    {
                        TextSearchEnumType.Equal, 
                        new TextSearch(
                        TextSearchEnumType.Equal, 
                        "equal")
                    }, 
                    {
                        TextSearchEnumType.NotEqual, 
                        new TextSearch(
                        TextSearchEnumType.NotEqual, 
                        "notequal")
                    }
                };

        #endregion


        #region Fields

        /// <summary>
        ///     The _operator.
        /// </summary>
        private readonly string _operator;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="TextSearch"/> class.
        /// </summary>
        /// <param name="enumType">
        /// The enum type
        /// </param>
        /// <param name="ope">
        /// The ope
        /// </param>
        private TextSearch(TextSearchEnumType enumType, string ope)
            : base(enumType)
        {
            this._operator = ope;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the instances of <see cref="TextSearch" />
        /// </summary>
        public static IEnumerable<TextSearch> Values
        {
            get
            {
                return Instances.Values;
            }
        }

        /// <summary>
        ///     Gets the operator.
        /// </summary>
        public string Operator
        {
            get
            {
                return this._operator;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the instance of <see cref="TextSearch"/> mapped to <paramref name="enumType"/>
        /// </summary>
        /// <param name="enumType">
        /// The <c>enum</c> type
        /// </param>
        /// <returns>
        /// the instance of <see cref="TextSearch"/> mapped to <paramref name="enumType"/>
        /// </returns>
        public static TextSearch GetFromEnum(TextSearchEnumType enumType)
        {
            TextSearch output;
            if (Instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }

        /// <summary>
        /// The parse string.
        /// </summary>
        /// <param name="str">
        /// The str.
        /// </param>
        /// <returns>
        /// The <see cref="TextSearch"/> .
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        /// Throws Validation Exception
        /// </exception>
        public static TextSearch ParseString(string str)
        {
            foreach (TextSearch ts in Values)
            {
                if (ts.Operator.Equals(str, StringComparison.OrdinalIgnoreCase))
                {
                    return ts;
                }
            }

            throw new SdmxSemmanticException("TextSearch parseString unknown operator: " + str);

        }

        #endregion

    }
}
