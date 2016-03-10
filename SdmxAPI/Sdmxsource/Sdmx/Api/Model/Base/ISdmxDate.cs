// -----------------------------------------------------------------------
// <copyright file="ISdmxDate.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Base
{
    #region Using directives

    using System;
    using System.Runtime.Serialization;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     An SDMX date contains a Java Date, and gives access to the string representation and TIME_FORMAT which is used to
    ///     define the date
    /// </summary>
    public interface ISdmxDate : ISerializable
    {
        /// <summary>
        ///     Gets a copy of the date  - this can never be null
        /// </summary>
        /// <value> </value>
        DateTime? Date { get; }

        /// <summary>
        ///     Gets the Date in SDMX format
        /// </summary>
        string DateInSdmxFormat { get; }

        /// <summary>
        ///     Gets the time format for the date - returns null if this information is not present
        /// </summary>
        /// <value> </value>
        TimeFormat TimeFormatOfDate { get; }

        /// <summary>
        ///     Gets a value indicating whether the date is later then the date provided
        /// </summary>
        /// <param name="date">
        ///     Sdmx date
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool IsLater(ISdmxDate date);
    }
}