// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataParseMetadata.cs" company="Eurostat">
//   Date Created : 2013-08-19
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.DataParser.Model
{
    #region Using directives

    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Util;

    #endregion

    /// <summary>
    /// Contains information required for data parsing.
    /// </summary>
    public class DataParseMetadata
    {
        #region Fields

        private readonly IReadableDataLocation _sourceData;
        private readonly Stream _outPutStream; 
	    private readonly IDataStructureObject _dataStructure;
	    private readonly SdmxSchema _outputSchemaVersion;

        #endregion


        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DataParseMetadata"/> class.
        /// </summary>
        /// <param name="sourceData">
        /// The readable data location
        /// </param>
        /// <param name="outPutStream">
        /// The output stream
        /// </param>
        /// <param name="outputSchemaVersion">
        /// The output schema version
        /// </param>
        /// <param name="keyFamily">
        /// The key family
        /// </param>
        public DataParseMetadata(IReadableDataLocation sourceData, 
							 Stream outPutStream,
							 SdmxSchema outputSchemaVersion,
							 IDataStructureObject keyFamily) 
        {
		    this._sourceData = sourceData;
		    this._outPutStream = outPutStream;
		    this._dataStructure = keyFamily;
		    this._outputSchemaVersion = outputSchemaVersion;
	    }

        #endregion


        #region Public Properties
        
        /// <summary>
        /// Return the source data
        /// </summary>
        public IReadableDataLocation SourceData
        {
            get
            {
		        return this._sourceData;
            }
	    }

        /// <summary>
        /// Return the output stream
        /// </summary>
	    public Stream OutPutStream 
        {
            get
            {
                return this._outPutStream;
            }
	    }
	
        /// <summary>
        /// Return the data structure
        /// </summary>
	    public IDataStructureObject DataStructure 
        {
            get
            {
		        return this._dataStructure;
            }
	    }

        /// <summary>
        /// Return the output schema version
        /// </summary>
	    public SdmxSchema OutputSchemaVersion 
        {
            get
            {
                return this._outputSchemaVersion;
            }
	    }

        #endregion
    }
}
