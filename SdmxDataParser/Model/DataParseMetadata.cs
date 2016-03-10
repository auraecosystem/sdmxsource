// -----------------------------------------------------------------------
// <copyright file="DataParseMetadata.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.DataParser.Model
{
    #region Using directives

    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Util;

    #endregion

    /// <summary>
    ///     Contains information required for data parsing.
    /// </summary>
    public class DataParseMetadata
    {
        /// <summary>
        ///     The _data structure.
        /// </summary>
        private readonly IDataStructureObject _dataStructure;

        /// <summary>
        ///     The _output schema version.
        /// </summary>
        private readonly SdmxSchema _outputSchemaVersion;

        /// <summary>
        ///     The _out put stream.
        /// </summary>
        private readonly Stream _outPutStream;

        /// <summary>
        ///     The _source data.
        /// </summary>
        private readonly IReadableDataLocation _sourceData;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataParseMetadata" /> class.
        /// </summary>
        /// <param name="sourceData">
        ///     The readable data location
        /// </param>
        /// <param name="outPutStream">
        ///     The output stream
        /// </param>
        /// <param name="outputSchemaVersion">
        ///     The output schema version
        /// </param>
        /// <param name="keyFamily">
        ///     The key family
        /// </param>
        public DataParseMetadata(
            IReadableDataLocation sourceData, 
            Stream outPutStream, 
            SdmxSchema outputSchemaVersion, 
            IDataStructureObject keyFamily)
        {
            this._sourceData = sourceData;
            this._outPutStream = outPutStream;
            this._dataStructure = keyFamily;
            this._outputSchemaVersion = outputSchemaVersion;
        }

        /// <summary>
        ///     Gets the data structure
        /// </summary>
        public IDataStructureObject DataStructure
        {
            get
            {
                return this._dataStructure;
            }
        }

        /// <summary>
        ///     Gets the output schema version
        /// </summary>
        public SdmxSchema OutputSchemaVersion
        {
            get
            {
                return this._outputSchemaVersion;
            }
        }

        /// <summary>
        ///     Gets the output stream
        /// </summary>
        public Stream OutPutStream
        {
            get
            {
                return this._outPutStream;
            }
        }

        /// <summary>
        ///     Gets the source data
        /// </summary>
        public IReadableDataLocation SourceData
        {
            get
            {
                return this._sourceData;
            }
        }
    }
}