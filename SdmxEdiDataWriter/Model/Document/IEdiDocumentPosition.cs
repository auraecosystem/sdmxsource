// -----------------------------------------------------------------------
// <copyright file="IEdiDocumentPosition.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.EdiParser.Model.Document
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;

    /// <summary>
    ///     The EDI document position interface.
    /// </summary>
    public interface IEdiDocumentPosition
    {
        /// <summary>
        ///     Gets the dataset action.
        /// </summary>
        /// <value>
        ///     The dataset action.
        /// </value>
        DatasetAction DatasetAction { get; }

        /// <summary>
        ///     Gets a list of dataset attributes, or an empty list if there are none
        ///     Only relevant for data messages.
        /// </summary>
        List<IKeyValue> DatasetAttributes { get; }

        /// <summary>
        ///     Gets the dataset identifier.
        /// </summary>
        /// <value>
        ///     The dataset identifier.
        /// </value>
        string DatasetId { get; }

        /// <summary>
        ///     Gets the data structure identifier.
        /// </summary>
        /// <value>
        ///     The data structure identifier.
        /// </value>
        string DataStructureIdentifier { get; }

        /// <summary>
        ///     Gets the end line.
        /// </summary>
        /// <value>
        ///     The end line.
        /// </value>
        int EndLine { get; }

        /// <summary>
        ///     Gets a value indicating whether this instance is data.
        /// </summary>
        /// <value>
        ///     <c>true</c> if this instance is data; otherwise, <c>false</c>.
        /// </value>
        bool IsData { get; }

        /// <summary>
        ///     Gets a value indicating whether this instance is structure.
        /// </summary>
        /// <value>
        ///     <c>true</c> if this instance is structure; otherwise, <c>false</c>.
        /// </value>
        bool IsStructure { get; }

        /// <summary>
        ///     Gets the message agency.
        /// </summary>
        /// <value>
        ///     The message agency.
        /// </value>
        string MessageAgency { get; }

        /// <summary>
        ///     Gets the missing value.
        /// </summary>
        /// <value>
        ///     The missing value.
        /// </value>
        string MissingValue { get; }

        /// <summary>
        ///     Gets the preparation date.
        /// </summary>
        /// <value>
        ///     The preparation date.
        /// </value>
        DateTime PreparationDate { get; }

        /// <summary>
        ///     Gets the receiving agency.
        /// </summary>
        /// <value>
        ///     The receiving agency.
        /// </value>
        string ReceivingAgency { get; }

        /// <summary>
        ///     Gets the reporting period.
        /// </summary>
        /// <value>
        ///     The reporting period.
        /// </value>
        DateTime ReportingPeriod { get; }

        /// <summary>
        ///     Gets the sending agency.
        /// </summary>
        /// <value>
        ///     The sending agency.
        /// </value>
        IParty SendingAgency { get; }

        /// <summary>
        ///     Gets the start line.
        /// </summary>
        /// <value>
        ///     The start line.
        /// </value>
        int StartLine { get; }
    }
}