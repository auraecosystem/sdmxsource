// -----------------------------------------------------------------------
// <copyright file="DatasetAction.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Text;

    #endregion

    /// <summary>
    ///     Defines all the actions that are available in the header of a SDMX message
    /// </summary>
    public enum DatasetActionEnumType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     Message is of type Append
        /// </summary>
        Append, 

        /// <summary>
        ///     Message is of type Replace
        /// </summary>
        Replace, 

        /// <summary>
        ///     Message is of type Delete
        /// </summary>
        Delete, 

        /// <summary>
        ///     Message is of type Information
        /// </summary>
        Information,

        /// <summary>
        ///     Message is of type Merge
        /// </summary>
        Merge
    }

    /// <summary>
    ///     Defines all the actions that are available in the header of a SDMX message
    /// </summary>
    public class DatasetAction : BaseConstantType<DatasetActionEnumType>
    {
        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<DatasetActionEnumType, DatasetAction> _instances =
            new Dictionary<DatasetActionEnumType, DatasetAction>
                {
                    {
                        DatasetActionEnumType.Append, 
                        new DatasetAction(DatasetActionEnumType.Append, "Append","A")
                    }, 
                    {
                        DatasetActionEnumType.Replace, 
                        new DatasetAction(DatasetActionEnumType.Replace, "Replace", "R")
                    }, 
                    {
                        DatasetActionEnumType.Delete, 
                        new DatasetAction(DatasetActionEnumType.Delete, "Delete", "D")
                    }, 
                    {
                        DatasetActionEnumType.Information, 
                        new DatasetAction(DatasetActionEnumType.Information, "Information", "I")
                    },
                    {
                        DatasetActionEnumType.Merge,
                        new DatasetAction(DatasetActionEnumType.Merge, "Merge", "M")
                    }
                };

        /// <summary>
        ///     The _action.
        /// </summary>
        private readonly string _action;

        /// <summary>
        ///     The _shortFormat.
        /// </summary>
        private readonly string _shortFormat;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DatasetAction" /> class.
        /// </summary>
        /// <param name="enumType"> The enumeration type. </param>
        /// <param name="action">The action. </param>
        /// <param name="shortFormat">The action in short format.</param>
        private DatasetAction(DatasetActionEnumType enumType, string action, string shortFormat)
            : base(enumType)
        {
            this._action = action;
            this._shortFormat = shortFormat;
        }

        /// <summary>
        ///     Gets the values.
        /// </summary>
        public static IEnumerable<DatasetAction> Values
        {
            get
            {
                return _instances.Values;
            }
        }

        /// <summary>
        ///     Gets the action.
        /// </summary>
        public string Action
        {
            get
            {
                return this._action;
            }
        }

        /// <summary>
        ///     Gets the short format.
        /// </summary>
        public string ShortFormat
        {
            get
            {
                return this._shortFormat;
            }
        }

        /// <summary>
        ///     From an action (Append, Update, Replace, Delete, Information or Merge) will return the DATASET_ACTION enumeration
        ///     equivalent,
        ///     The input string is case insensitive, and 'update' treats as Append
        /// </summary>
        /// <param name="action">The action. </param>
        /// <returns>
        ///     The <see cref="DatasetAction" /> .
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null" />.</exception>
        /// <exception cref="ArgumentException">Unknown dataset action.</exception>
        public static DatasetAction GetAction(string action)
        {
            if (action == null)
            {
                throw new ArgumentNullException("action");
            }

            if (action.Equals("update", StringComparison.OrdinalIgnoreCase))
            {
                return GetFromEnum(DatasetActionEnumType.Append);
            }

            foreach (DatasetAction currentAction in Values)
            {
                if (currentAction.Action.Equals(action, StringComparison.OrdinalIgnoreCase) ||
                    currentAction.ShortFormat.Equals(action, StringComparison.OrdinalIgnoreCase))
                {
                    return currentAction;
                }
            }

            string concat = string.Empty;
            var sb = new StringBuilder();

            foreach (DatasetAction currentArgument in Values)
            {
                sb.Append(concat);
                sb.Append(currentArgument.Action);
                concat = ", ";
                sb.Append(concat);
                sb.Append(currentArgument.ShortFormat);
            }

            throw new ArgumentException("Unknown Dataset Action, allowed values are  '" + sb + "'");
        }

        /// <summary>
        ///     Gets the instance of <see cref="DatasetAction" /> mapped to <paramref name="enumType" />
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="DatasetAction" /> mapped to <paramref name="enumType" />
        /// </returns>
        public static DatasetAction GetFromEnum(DatasetActionEnumType enumType)
        {
            DatasetAction output;
            if (_instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }

        /// <summary>
        ///     Implicit conversion from <see cref="DatasetActionEnumType" /> to <see cref="DatasetAction" />
        /// </summary>
        /// <param name="enumType">The <see cref="DatasetActionEnumType" />.</param>
        /// <returns>
        ///     the instance of <see cref="DatasetAction" /> mapped to <paramref name="enumType" />
        /// </returns>
        public static implicit operator DatasetAction(DatasetActionEnumType enumType)
        {
            return GetFromEnum(enumType);
        }

        /// <summary>
        /// From the <see cref="DatasetActionEnumType"/>
        /// </summary>
        /// <param name="enumType">The <see cref="DatasetActionEnumType"/>.</param>
        /// <returns>The <see cref="DatasetAction"/>.</returns>
        public static DatasetAction FromDatasetActionEnumType(DatasetActionEnumType enumType)
        {
            return GetFromEnum(enumType);
        }

        /// <summary>
        /// To the <see cref="DatasetActionEnumType"/>.
        /// </summary>
        /// <returns>The <see cref="DatasetActionEnumType"/>.</returns>
        public DatasetActionEnumType ToDatasetActionEnumType()
        {
            return this.EnumType;
        }
    }
}