// -----------------------------------------------------------------------
// <copyright file="DatasetAction.cs" company="EUROSTAT">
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
        Information
    }

    /// <summary>
    ///     Defines all the actions that are available in the header of a SDMX message
    /// </summary>
    public class DatasetAction : BaseConstantType<DatasetActionEnumType>
    {
        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<DatasetActionEnumType, DatasetAction> Instances =
            new Dictionary<DatasetActionEnumType, DatasetAction>
                {
                    {
                        DatasetActionEnumType.Append, 
                        new DatasetAction(
                        DatasetActionEnumType.Append, 
                        "Append")
                    }, 
                    {
                        DatasetActionEnumType.Replace, 
                        new DatasetAction(
                        DatasetActionEnumType.Replace, 
                        "Replace")
                    }, 
                    {
                        DatasetActionEnumType.Delete, 
                        new DatasetAction(
                        DatasetActionEnumType.Delete, 
                        "Delete")
                    }, 
                    {
                        DatasetActionEnumType.Information, 
                        new DatasetAction(
                        DatasetActionEnumType.Information, 
                        "Information")
                    }
                };

        /// <summary>
        ///     The _action.
        /// </summary>
        private readonly string _action;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DatasetAction" /> class.
        /// </summary>
        /// <param name="enumType"> The enumeration type. </param>
        /// <param name="action">The action. </param>
        private DatasetAction(DatasetActionEnumType enumType, string action)
            : base(enumType)
        {
            this._action = action;
        }

        /// <summary>
        ///     Gets the values.
        /// </summary>
        public static IEnumerable<DatasetAction> Values
        {
            get
            {
                return Instances.Values;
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
        ///     From an action (Append, Update, Replace, Delete, or Information) will return the DATASET_ACTION enumeration equivalent,
        ///     The input string is case insensitive, and 'update' treats as Append
        /// </summary>
        /// <param name="action">The action. </param>
        /// <returns>
        ///     The <see cref="DatasetAction" /> .
        /// </returns>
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
                if (currentAction.Action.Equals(action, StringComparison.OrdinalIgnoreCase))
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
            if (Instances.TryGetValue(enumType, out output))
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
    }
}