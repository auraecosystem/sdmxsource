// -----------------------------------------------------------------------
// <copyright file="EdiAbstractPositionalReader.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.EdiParser.Model.Document;

    /// <summary>
    ///     The EDI abstract positional reader.
    /// </summary>
    public class EdiAbstractPositionalReader : EdiReader, IEdiAbstractPositionalReader
    {
        /// <summary>
        ///     The document position.
        /// </summary>
        private readonly IEdiDocumentPosition _documentPosition;

        /// <summary>
        ///     The edi metadata.
        /// </summary>
        private readonly IEdiMetadata _ediMetadata;

        /// <summary>
        ///     Initializes a new instance of the <see cref="EdiAbstractPositionalReader" /> class.
        /// </summary>
        /// <param name="dataFile">
        ///     The data file.
        /// </param>
        /// <param name="documentPosition">
        ///     The document position.
        /// </param>
        /// <param name="ediMetadata">
        ///     The edi metadata.
        /// </param>
        public EdiAbstractPositionalReader(
            IReadableDataLocation dataFile, 
            IEdiDocumentPosition documentPosition, 
            IEdiMetadata ediMetadata)
            : base(dataFile)
        {
            this._ediMetadata = ediMetadata;
            this._documentPosition = documentPosition;
        }

        /// <summary>
        ///     Gets the metadata for the EDI document that this EDI data segment came from
        /// </summary>
        public IEdiMetadata EdiDocumentMetadata
        {
            get
            {
                return this._ediMetadata;
            }
        }

        /// <summary>
        ///     Gets the agency that maintains the structures defined by the data
        /// </summary>
        public string MessageAgency
        {
            get
            {
                return this._documentPosition.MessageAgency;
            }
        }

        /// <summary>
        ///     Gets the preparation date of this EDI data segment
        /// </summary>
        public DateTime PreparationDate
        {
            get
            {
                return this._documentPosition.PreparationDate;
            }
        }

        /// <summary>
        ///     Gets the receiving Agency
        /// </summary>
        public string RecievingAgency
        {
            get
            {
                return this._documentPosition.ReceivingAgency;
            }
        }

        /// <summary>
        ///     Gets the sending Agency
        /// </summary>
        public IParty SendingAgency
        {
            get
            {
                return this._documentPosition.SendingAgency;
            }
        }
    }
}