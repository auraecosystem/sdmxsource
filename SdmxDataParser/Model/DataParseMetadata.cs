// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataParseMetadata.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   Contains information required for data parsing.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.SdmxDataParser.Model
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
