// -----------------------------------------------------------------------
// <copyright file="IEdiAbstractPositionalReader.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.EdiParser.Model.Reader
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.EdiParser.Model.Document;

    /// <summary>
    ///     The EdiAbstractPositionalReader interface.
    /// </summary>
    public interface IEdiAbstractPositionalReader : IEdiReader
    {
        /// <summary>
        ///     Gets the metadata for the EDI document that this EDI data segment came from
        /// </summary>
        IEdiMetadata EdiDocumentMetadata { get; }

        /// <summary>
        ///     Gets the agency that maintains the structures defined by the data
        /// </summary>
        string MessageAgency { get; }

        /// <summary>
        ///     Gets the preparation date of this EDI data segment
        /// </summary>
        DateTime PreparationDate { get; }

        /// <summary>
        ///     Gets the receiving Agency
        /// </summary>
        string RecievingAgency { get; }

        /// <summary>
        ///     Gets the sending Agency
        /// </summary>
        IParty SendingAgency { get; }
    }
}