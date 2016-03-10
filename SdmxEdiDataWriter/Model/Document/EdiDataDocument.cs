// -----------------------------------------------------------------------
// <copyright file="EdiDataDocument.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.EdiParser.Model.Reader;

    /// <summary>
    ///     The edi data document.
    /// </summary>
    public class EdiDataDocument : IEdiDataDocument
    {
        /// <summary>
        ///     The data location.
        /// </summary>
        private readonly IReadableDataLocation _dataLocation;

        /// <summary>
        ///     The document position.
        /// </summary>
        private readonly IEdiDocumentPosition _documentPosition;

        /// <summary>
        ///     The edi metadata.
        /// </summary>
        private readonly IEdiMetadata _ediMetadata;

        /// <summary>
        ///     The data reader.
        /// </summary>
        private IEdiDataReader _dataReader;

        /// <summary>
        ///     Initializes a new instance of the <see cref="EdiDataDocument" /> class.
        /// </summary>
        /// <param name="documentUri">
        ///     The document URI.
        /// </param>
        /// <param name="documentPosition">
        ///     The document position.
        /// </param>
        /// <param name="ediMetadata">
        ///     The EDI metadata.
        /// </param>
        public EdiDataDocument(
            IReadableDataLocation documentUri, 
            IEdiDocumentPosition documentPosition, 
            IEdiMetadata ediMetadata)
        {
            this._dataLocation = documentUri;
            this._documentPosition = documentPosition;
            this._ediMetadata = ediMetadata;
        }

        /// <summary>
        ///     Gets the data reader.
        /// </summary>
        /// <value>
        ///     The data reader.
        /// </value>
        public IEdiDataReader DataReader
        {
            get
            {
                // There should only ever be a single DataReader which is used by all calling instances.  
                if (this._dataReader == null)
                {
                    this._dataReader = new EdiDataReader(this._dataLocation, this._documentPosition, this._ediMetadata);
                }

                return this._dataReader;
            }
        }
    }
}