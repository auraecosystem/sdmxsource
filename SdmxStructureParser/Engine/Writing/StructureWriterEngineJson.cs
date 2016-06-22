// -----------------------------------------------------------------------
// <copyright file="StructureWriterEngineJson.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing
{
    using System;
    using System.IO;
    using Org.Sdmxsource.Json;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;

    using Api.Model.Objects.Base;
    using System.Text;
    using System.Collections.Generic;
    using SdmxObjects.Util;
    using Api.Model.Objects.DataStructure;
    using log4net;
    using Api.Model.Header;
    using Util.Date;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Api.Model.Objects.Reference;
    using Api.Model.Objects.CategoryScheme;    /// <summary>
                                               ///     The structure writing engine for SDMX Json.
                                               /// </summary>
    public class StructureWriterEngineJson : IStructureWriterEngine
    {
        #region Internal fields
        private JsonGenerator _jsonGenerator;
        #endregion

        #region Internal static readonly fields
        private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        #endregion

        #region Constructors
        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureWriterEngineJson" /> class.
        /// </summary>
        /// <param name="outputStream">
        ///     The output stream.
        /// </param>
        public StructureWriterEngineJson(Stream outputStream)
        {
            _jsonGenerator = new JsonGenerator(new StreamWriter(outputStream, Encoding.UTF8));
            _jsonGenerator.WriteStartObject(); //The container for the message
        }
        #endregion

        #region Private methods
        private void WriteDataflow(IDataflowObject dataflow)
        {

            /*
            
            dataflow.PassNoNull("dataflow").validTo, 
                dataflow.PassNoNull("dataflow").validFrom, 
            
            */
            _jsonGenerator.WriteStartObject();

            if (dataflow.Id != null)
                _jsonGenerator.WriteStringField("id", dataflow.Id);

            if (dataflow.Name != null)
                _jsonGenerator.WriteStringField("name", dataflow.Name);
            if (dataflow.Description != null)
                _jsonGenerator.WriteStringField("description", dataflow.Description);

            if (dataflow.AgencyId != null)
                _jsonGenerator.WriteStringField("agencyID", dataflow.AgencyId);

            if (dataflow.Version != null)
                _jsonGenerator.WriteStringField("version", dataflow.Version);

            if (dataflow.IsFinal != null && dataflow.IsFinal.IsSet())
                _jsonGenerator.WriteStringField("isFinal", dataflow.IsFinal.IsTrue.ToString());

            if (dataflow.Urn != null)
                _jsonGenerator.WriteStringField("urn", dataflow.Urn.ToString());

            if (dataflow.Uri != null)
                _jsonGenerator.WriteStringField("uri", dataflow.Uri.ToString());

            WriteAnnotations(dataflow.Annotations);

            if (dataflow.StartDate != null && dataflow.StartDate.Date.HasValue)
                _jsonGenerator.WriteStringField("validFrom", DateUtil.FormatDate(dataflow.StartDate.Date.Value, TimeFormatEnumType.DateTime));

            if (dataflow.EndDate != null && dataflow.EndDate.Date.HasValue)
                _jsonGenerator.WriteStringField("validTo", DateUtil.FormatDate(dataflow.EndDate.Date.Value, TimeFormatEnumType.DateTime));

            //Write DSD Ref
            _jsonGenerator.WriteObjectFieldStart("structure");
            _jsonGenerator.WriteStringField("urn", dataflow.DataStructureRef.TargetUrn.ToString());
            _jsonGenerator.WriteEndObject();

            //_log.Debug("{/}");
            _jsonGenerator.WriteEndObject();
        }

        private void WriteAnnotations(IList<IAnnotation> annotations)
        {
            if (annotations != null && annotations.Count > 0)
            {
                _jsonGenerator.WriteArrayFieldStart("annotations");

                foreach (IAnnotation annotation in annotations)
                    WriteAnnotation(annotation);

                _jsonGenerator.WriteEndArray();
            }
        }

        private void WriteAnnotation(IAnnotation annotation)
        {
            _log.Debug("{}");
            _jsonGenerator.WriteStartObject();

            if (annotation.Id != null)
            {
                _jsonGenerator.WriteStringField("id", annotation.Id);
            }

            if (annotation.Title != null)
            {
                _jsonGenerator.WriteStringField("title", annotation.Title);
            }

            if (annotation.Type != null)
            {
                _jsonGenerator.WriteStringField("type", annotation.Type);
            }

            if (annotation.Uri != null)
            {
                _jsonGenerator.WriteStringField("uri", annotation.Uri.ToString());
            }

            if (annotation.Text.Count > 0)
            {
                IList<ITextTypeWrapper> text = annotation.Text;
                ITextTypeWrapper defaultLocale = TextTypeUtil.GetDefaultLocale(text);
                _jsonGenerator.WriteStringField("text", defaultLocale.Value);
            }

            _log.Debug("{/}");
            _jsonGenerator.WriteEndObject();
        }

        private void WriteSender(IHeader header)
        {
            _log.Debug("{sender}");
            _jsonGenerator.WriteObjectFieldStart("sender");

            IParty sender = null;
            if (header != null)
            {
                sender = header.Sender;
            }

            WriteContact(sender);

            _log.Debug("{/sender}");
            _jsonGenerator.WriteEndObject();
        }

        private void WriteReceiver(IHeader header)
        {
            if (header == null || !ObjectUtil.ValidCollection(header.Receiver))
            {
                // Do not write receiver since it's empty
                return;
            }

            _log.Debug("{receiver}");

            _jsonGenerator.WriteObjectFieldStart("receiver");

            // Simply use the first receiver
            IParty receiver = header.Receiver[0];
            WriteContact(receiver);

            _log.Debug("{/receiver}");
            _jsonGenerator.WriteEndObject();
        }

        private void WriteContact(IParty partyObject)
        {
            string senderId = "unknown";
            string senderName = "unknown";

            if (partyObject != null)
            {
                senderId = partyObject.Id;
                if (ObjectUtil.ValidCollection(partyObject.Name))
                {
                    senderName = partyObject.Name[0].Value;
                }
            }

            _jsonGenerator.WriteStringField("id", senderId);
            _jsonGenerator.WriteStringField("name", senderName);
        }
        #endregion

        #region Protected methods
        /// <summary>
        /// Write the document header
        /// </summary>
        /// <param name="header"></param>
        protected void WriteDocumentHeader(IHeader header)
        {
            string id;
            DateTime prepared;
            bool isTest;

            if (header != null)
            {
                id = header.Id;
                prepared = header.Prepared.GetValueOrDefault(DateTime.Now);
                //there is no option for null DateTime in C#
                isTest = header.Test;
            }
            else
            {
                id = Guid.NewGuid().ToString();
                prepared = DateTime.Now;
                isTest = false;
            }

            _log.Debug("{Header}");
            _jsonGenerator.WriteObjectFieldStart("header");
            _jsonGenerator.WriteStringField("id", id);
            _jsonGenerator.WriteStringField("prepared", DateUtil.FormatDate(prepared, TimeFormatEnumType.DateTime));
            _jsonGenerator.WriteBooleanField("test", isTest);

            WriteSender(header);
            WriteReceiver(header);

            _jsonGenerator.WriteEndObject();
            _log.Debug("{/Header}");
        }
        #endregion

        #region Public methods
        void IStructureWriterEngine.WriteStructure(IMaintainableObject maintainableObject)
        {
            throw new NotImplementedException();
        }

        void IStructureWriterEngine.WriteStructures(ISdmxObjects sdmxObjects)
        {
            if (sdmxObjects.Header != null)
                WriteDocumentHeader(sdmxObjects.Header);

            if (sdmxObjects.HasDataflows)
            {
                _log.Debug("{resources}");
                _jsonGenerator.WriteArrayFieldStart("resources");

                foreach (IDataflowObject df in sdmxObjects.Dataflows)
                    WriteDataflow(df);

                _jsonGenerator.WriteEndArray();
                _log.Debug("{/resources}");
            }

            if (sdmxObjects.HasCategorisations)
            {
                _log.Debug("{references}");
                //_jsonGenerator.WriteArrayFieldStart("references");
                _jsonGenerator.WriteObjectFieldStart("references");

                foreach (ICategorisationObject cat in sdmxObjects.Categorisations)
                    WriteCategorisation(cat);

                // _jsonGenerator.WriteEndArray();
                _jsonGenerator.WriteEndObject();
                _log.Debug("{/references}");
            }

                _jsonGenerator.Flush();
            _jsonGenerator.Close(); //Todo: We should Close on Dispose?
        }
        #endregion

        private void WriteCategorisation(ICategorisationObject categorisation)
        {

            _jsonGenerator.WriteObjectFieldStart(categorisation.Urn.ToString());
            _jsonGenerator.WriteStringField("id", categorisation.Id);
            _jsonGenerator.WriteStringField("urn", categorisation.Urn.ToString());
            _jsonGenerator.WriteStringField("name", categorisation.Name);

            _jsonGenerator.WriteObjectFieldStart("source");
            _jsonGenerator.WriteStringField("urn", categorisation.StructureReference.TargetUrn.ToString());
            _jsonGenerator.WriteEndObject();

            _jsonGenerator.WriteObjectFieldStart("target");
            _jsonGenerator.WriteStringField("urn", categorisation.CategoryReference.TargetUrn.ToString());
            _jsonGenerator.WriteEndObject();

            _jsonGenerator.WriteEndObject();
        }
    }
}