// -----------------------------------------------------------------------
// <copyright file="ObservationAction.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Exception;

    #endregion

    /// <summary>
    ///     For a 2.1 REST data query, this enumeration contains a list of the parameters.
    ///     <p />
    ///     Observable action; possible options are:
    ///     <ul>
    ///         <li>active - Active observations, regardless of when they were added or updated will be returned</li>
    ///         <li>added - Newly added observations will be returned</li>
    ///         <li>updated - Only updated observations will be returned</li>
    ///         <li>deleted - Only deleted observations will be returned</li>
    ///     </ul>
    /// </summary>
    public enum ObservationActionEnumType
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     Active observations, regardless of when they were added or updated will be returned
        /// </summary>
        Active, 

        /// <summary>
        ///     Newly added observations will be returned
        /// </summary>
        Added, 

        /// <summary>
        ///     Only updated observations will be returned
        /// </summary>
        Updated, 

        /// <summary>
        ///     Only deleted observations will be returned
        /// </summary>
        Deleted
    }

    /// <summary>
    ///     The observable action
    /// </summary>
    public class ObservationAction : BaseConstantType<ObservationActionEnumType>
    {
        /// <summary>
        ///     The _instances.
        /// </summary>
        private static readonly Dictionary<ObservationActionEnumType, ObservationAction> Instances =
            new Dictionary<ObservationActionEnumType, ObservationAction>
                {
                    {
                        ObservationActionEnumType.Active, 
                        new ObservationAction(
                        ObservationActionEnumType.Active, 
                        "active")
                    }, 
                    {
                        ObservationActionEnumType.Added, 
                        new ObservationAction(
                        ObservationActionEnumType.Added, 
                        "added")
                    }, 
                    {
                        ObservationActionEnumType.Updated, 
                        new ObservationAction(
                        ObservationActionEnumType.Updated, 
                        "updated")
                    }, 
                    {
                        ObservationActionEnumType.Deleted, 
                        new ObservationAction(
                        ObservationActionEnumType.Deleted, 
                        "deleted")
                    }
                };

        /// <summary>
        ///     The observation Action.
        /// </summary>
        private readonly string _obsAction;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ObservationAction" /> class.
        /// </summary>
        /// <param name="enumType">
        ///     The enumeration type
        /// </param>
        /// <param name="obsAction">
        ///     The observation Action
        /// </param>
        private ObservationAction(ObservationActionEnumType enumType, string obsAction)
            : base(enumType)
        {
            this._obsAction = obsAction;
        }

        /// <summary>
        ///     Gets the instances of <see cref="ObservationAction" />
        /// </summary>
        public static IEnumerable<ObservationAction> Values
        {
            get
            {
                return Instances.Values;
            }
        }

        /// <summary>
        ///     Gets the observation Action.
        /// </summary>
        public string ObsAction
        {
            get
            {
                return this._obsAction;
            }
        }

        /// <summary>
        ///     Gets the instance of <see cref="ObservationAction" /> mapped to <paramref name="enumType" />
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="ObservationAction" /> mapped to <paramref name="enumType" />
        /// </returns>
        public static ObservationAction GetFromEnum(ObservationActionEnumType enumType)
        {
            ObservationAction output;
            if (Instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }

        /// <summary>
        ///     Parses the string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        ///     The <see cref="ObservationAction" /> .
        /// </returns>
        /// <exception cref="Org.Sdmxsource.Sdmx.Api.Exception.SdmxSemmanticException">
        ///     Unknown Parameter  + value +  allowed
        ///     parameters:  string builder
        /// </exception>
        /// <exception cref="SdmxSemmanticException">Throws Validation Exception</exception>
        public static ObservationAction ParseString(string value)
        {
            foreach (ObservationAction currentQueryDetail in Values)
            {
                if (currentQueryDetail.ObsAction.Equals(value, StringComparison.OrdinalIgnoreCase))
                {
                    return currentQueryDetail;
                }
            }

            var sb = new StringBuilder();
            string concat = string.Empty;

            foreach (ObservationAction currentQueryDetail in Values)
            {
                sb.Append(concat + currentQueryDetail.ObsAction);
                concat = ", ";
            }

            throw new SdmxSemmanticException("Unknown Parameter " + value + " allowed parameters: " + sb);
        }
    }
}