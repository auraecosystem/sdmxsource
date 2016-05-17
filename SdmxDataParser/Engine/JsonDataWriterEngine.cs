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

namespace Org.Sdmxsource.Sdmx.DataParser.Engine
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
        /// <summary>
        /// 
        /// </summary>
        private readonly JsonWriter _writer;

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="outStream"></param>
        /// <param name="languages"></param>
        /// <param name="encoding"></param>
        public JsonDataWriterEngine(Stream outStream, IEnumerable<CultureInfo> languages, Encoding encoding)
            : this(new JsonTextWriter(new StreamWriter(outStream, encoding)), languages)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="languages"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public JsonDataWriterEngine(JsonWriter writer, IEnumerable<CultureInfo> languages)
        {
            if (writer == null)
            {
                throw new ArgumentNullException("writer");
            }

            if (languages == null)
            {
                throw new ArgumentNullException("languages");
            }

            this._writer = writer;
            this._languages = languages;
            this._closeJsonWriter = true;
        }

        public void WriteHeader(IHeader header)
        {
            this.CheckDisposed();

            if (header == null)
            {
                throw new ArgumentNullException("header");
            }

            this._writer.WriteStartObject();

            this._writer.WritePropertyName("header");
            this._writer.WriteStartObject();
            this._writer.WritePropertyName("id");
            this._writer.WriteValue(header.Id);
            this._writer.WriteEndObject();
        }

        public void Close(params IFooterMessage[] footer)
        {
            this.Dispose();
        }

        public void StartDataset(IDataflowObject dataflow, IDataStructureObject dataStructure, IDatasetHeader datasetHeader, params IAnnotation[] annotations)
        {
            throw new NotImplementedException();
        }

        public void StartGroup(string groupId, params IAnnotation[] annotations)
        {
            throw new NotImplementedException();
        }

        public void StartSeries(params IAnnotation[] annotations)
        {
            throw new NotImplementedException();
        }

        public void WriteAttributeValue(string id, string valueRen)
        {
            throw new NotImplementedException();
        }

        public void WriteGroupKeyValue(string id, string valueRen)
        {
            throw new NotImplementedException();
        }

        public void WriteObservation(string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            throw new NotImplementedException();
        }

        public void WriteObservation(string observationConceptId, string obsConceptValue, string obsValue,
            params IAnnotation[] annotations)
        {
            throw new NotImplementedException();
        }

        public void WriteObservation(DateTime obsTime, string obsValue, TimeFormat sdmxSwTimeFormat, params IAnnotation[] annotations)
        {
            throw new NotImplementedException();
        }

        public void WriteSeriesKeyValue(string id, string value_ren)
        {
            throw new NotImplementedException();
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

                    if (this._closeJsonWriter)
                    {
                        this._writer.Close();
                    }
                }

                this._disposed = true;
            }
        }

        private void EndDataSet()
        {
            this._writer.WriteEndObject();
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