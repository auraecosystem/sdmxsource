// -----------------------------------------------------------------------
// <copyright file="GenericDataWriterEngine.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxDataParser.
//     SdmxDataParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxDataParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxDataParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System.Linq;
using System.Runtime.CompilerServices;
using log4net;
using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Text;

    using Newtonsoft.Json;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    /// <summary>
    ///     This class is responsible for writing SDMX-JSON data messages.
    /// </summary>
    public class JsonDataWriterEngine : IDataWriterEngine
    {
        private static readonly ILog _log = LogManager.GetLogger( System.Reflection.MethodBase.GetCurrentMethod( ).DeclaringType );

	    private DatasetInfoDataWriterEngine _internalWriter;
        private Stream _outStream;
	    private IHeader  _header;
        private bool _headerWritten = false;
        private ISdmxSuperObjectRetrievalManager _superObjectRetrievalManager;
        private JsonGenerator _jsonGenerator;

        /// <summary>
        /// 
        /// </summary>
        private readonly IEnumerable<CultureInfo> _languages;

        /// <summary>
        ///     The disposed
        /// </summary>
        private bool _disposed;

        /// <summary>
        ///     A flag indicating whether the writer should be closed.
        /// </summary>
        private readonly bool _closeJsonWriter;


        public JsonDataWriterEngine( Stream outStream, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager )
        {
            this._outStream = outStream;

            try {
                _jsonGenerator = new JsonGenerator( new StreamWriter( outStream, Encoding.UTF8 ) );
                _jsonGenerator.WriteStartObject( );//The container for the message
            }
            catch ( IOException e ) {
                throw;
            }
            this._superObjectRetrievalManager = superObjectRetrievalManager;
            this._closeJsonWriter = true;
        }


        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="outStream"></param>
        ///// <param name="languages"></param>
        ///// <param name="encoding"></param>
        //public JsonDataWriterEngine(Stream outStream, IEnumerable<CultureInfo> languages, Encoding encoding)
        //    : this(new JsonGenerator(new StreamWriter(outStream, encoding)), languages)
        //{
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="writer"></param>
        ///// <param name="languages"></param>
        ///// <exception cref="ArgumentNullException"></exception>
        //public JsonDataWriterEngine(JsonGenerator writer, IEnumerable<CultureInfo> languages)
        //{
        //    if (writer == null)
        //    {
        //        throw new ArgumentNullException("writer");
        //    }

        //    if (languages == null)
        //    {
        //        throw new ArgumentNullException("languages");
        //    }

        //    this.jsonGenerator = writer;
        //    this._languages = languages;
        //    this._closeJsonWriter = true;
        //}


        
        public void WriteHeader( IHeader header )
        {
            this._header = header;
            // Don't attempt to write the header yet, since the internalWriter object has not been set up.
            // The header will be written by the JSON DataWriterEngines before the first Dataset is written
        }

        //public void WriteHeader(IHeader header)
        //{
        //    this.CheckDisposed();

        //    if (header == null)
        //    {
        //        throw new ArgumentNullException("header");
        //    }

        //    this._writer.WriteStartObject();

        //    this._writer.WritePropertyName("header");
        //    this._writer.WriteStartObject();
        //    this._writer.WritePropertyName("id");
        //    this._writer.WriteValue(header.Id);
        //    this._writer.WriteEndObject();
        //}



        public void StartDataset(IDataflowObject dataflow, IDataStructureObject dataStructure, IDatasetHeader header, params IAnnotation[] annotations)
        {
            try {
                if ( !_headerWritten ) {
                    WriteDocumentHeader( );

                    //End Header
                    _headerWritten = true;
                    // Create the appropriate internal writer
                    String dimensionAtObservation = null;
                    if ( header?.DataStructureReference != null ) {
                        dimensionAtObservation = header.DataStructureReference.DimensionAtObservation;
                    }

                    if ( !ObjectUtil.ValidString( dimensionAtObservation ) ) {
                        dimensionAtObservation = DimensionObject.TimeDimensionFixedId;
                    }

                    if ( dimensionAtObservation?.Equals( DatasetStructureReference.AllDimensions ) ?? false ) {
                        // FLAT
                        _internalWriter = new FlatDataWriter( _jsonGenerator, _superObjectRetrievalManager );
                    }
                    else {
                        // SERIES
                        _internalWriter = new SeriesDataWriter( _jsonGenerator, _superObjectRetrievalManager );
                    }
                }
                else {
                    _jsonGenerator.WriteEndObject( ); //end previous dataset
                }
            }
            catch ( IOException e ) {
                throw;
            }

            _internalWriter.StartDataset( dataflow, dataStructure, header, annotations );
        }

        protected void WriteDocumentHeader( )
        {
            try {
                string id;
                DateTime prepared;
                bool isTest;

                if ( _header != null ) {
                    id = _header.Id;
                    prepared =  _header.Prepared.GetValueOrDefault( DateTime.Now ); //there is no option for null DateTime in C#
                    isTest = _header.Test;
                }
                else {
                    id =  Guid.NewGuid().ToString();
                    prepared = DateTime.Now;
                    isTest = false;
                }
                _log.Debug( "{Header}" );
                _jsonGenerator.WriteObjectFieldStart( "header" );
                _jsonGenerator.WriteStringField( "id", id );
                _jsonGenerator.WriteStringField( "prepared", DateUtil.FormatDate( prepared, TimeFormatEnumType.DateTime) );
                _jsonGenerator.WriteBooleanField( "test", isTest );

                WriteSender( );
                WriteReceiver( );
                //			writeLinks();

                _jsonGenerator.WriteEndObject( );
                _log.Debug( "{/Header}" );

                _headerWritten = true;
            }
            catch ( IOException e ) {
                throw;
            }
        }


        private void WriteSender( ) {
            _log.Debug("{sender}");
		    _jsonGenerator.WriteObjectFieldStart("sender");

		    IParty sender = null;
		    if ( _header != null ) {
			    sender = _header.Sender;
		    }
            WriteContactDetails( sender);

            _log.Debug("{/sender}");
		    _jsonGenerator.WriteEndObject();
	    }

        private void WriteReceiver( ) {
		    if ( _header == null || !ObjectUtil.ValidCollection( _header.Receiver ) ) {
			    // Do not write receiver since it's empty
			    return;
		    }

		    _log.Debug("{receiver}");

		    _jsonGenerator.WriteObjectFieldStart( "receiver" );

		    // Simply use the first receiver
		    IParty receiver = _header.Receiver[0];
            WriteContactDetails( receiver);

            _log.Debug("{/receiver}");
		    _jsonGenerator.WriteEndObject();
	    }

        private void WriteContactDetails( IParty partyObject ) {
            string senderId = "unknown";
            string senderName = "unknown";
		    if ( partyObject != null ) {
			    senderId = partyObject.Id;
			    if ( ObjectUtil.ValidCollection( partyObject.Name ) ) {
				    senderName = partyObject.Name[0].Value;
                }
            }
            _jsonGenerator.WriteStringField( "id", senderId );
		    _jsonGenerator.WriteStringField( "name", senderName );
	    }

        private void WriteLinks( )  {
            _log.Debug("[links]");
		    _jsonGenerator.WriteArrayFieldStart( "links" );
		    _log.Debug("{}");
		    _jsonGenerator.WriteStartObject();

            //jsonGenerator.WriteStringField("href", requestURL); //commented in original Java code
		    _jsonGenerator.WriteStringField( "rel", "request" );
		    _jsonGenerator.WriteStringField( "title", "The Title" );
		    _jsonGenerator.WriteStringField( "type", "text/html" );

		    _log.Debug("{/}");
		    _jsonGenerator.WriteEndObject();
		    _log.Debug("[/links]}");
		    _jsonGenerator.WriteEndArray();
	    }


        public void StartGroup(string groupId, params IAnnotation[] annotations)
        { 
            _internalWriter.StartGroup( groupId, annotations );
        }

        public void WriteGroupKeyValue( string id, string valueRen )
        {
            _internalWriter.WriteGroupKeyValue( id, valueRen );
        }


        public void StartSeries(params IAnnotation[] annotations)
        {
            _internalWriter.StartSeries( annotations );
        }

        public void WriteSeriesKeyValue( string id, string valueRen ) {
            _internalWriter.WriteSeriesKeyValue( id, valueRen );
        }

        public void WriteAttributeValue(string id, string valueRen)
        {
            _internalWriter.WriteAttributeValue( id, valueRen );
        }



        public void WriteObservation(string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            _internalWriter.WriteObservation( obsConceptValue, obsValue, annotations );
        }

        public void WriteObservation(string observationConceptId, string obsConceptValue, string obsValue,
            params IAnnotation[] annotations)
        {
            _internalWriter.WriteObservation( observationConceptId, obsConceptValue, obsValue, annotations );
        }

        public void WriteObservation(DateTime obsTime, string obsValue, TimeFormat sdmxSwTimeFormat, params IAnnotation[] annotations)
        {
            _internalWriter.WriteObservation( obsTime, obsValue, sdmxSwTimeFormat, annotations );
        }

        public void Close( params IFooterMessage[] footer )
        {
            this.Dispose( );
        }

        /// <summary>
        ///     Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        ///     Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposable">
        ///     <c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only
        ///     unmanaged resources.
        /// </param>
        protected virtual void Dispose(bool disposable)
        {
            if (!this._disposed)
            {
                if (disposable)
                {
                    this.EndDataSet();

                    if ( this._closeJsonWriter && _internalWriter != null)
                    {
                        this._internalWriter.Close();
                    }
                }

                this._disposed = true;
            }
        }

        private void EndDataSet()
        {
            //TODO: this._internalWriter.Close(); //TODO: .WriteEndObject();
        }

        /// <summary>
        ///     Checks the disposed.
        /// </summary>
        /// <exception cref="System.ObjectDisposedException">This writer is disposed.</exception>
        private void CheckDisposed()
        {
            if (this._disposed)
            {
                throw new ObjectDisposedException("This writer is disposed.");
            }
        }
    }
}