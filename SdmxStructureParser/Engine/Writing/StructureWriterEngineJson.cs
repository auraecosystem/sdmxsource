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
    using Api.Model.Objects.CategoryScheme;
    using Translator;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using SdmxObjects.Model;/// <summary>
                            ///     The structure writing engine for SDMX Json.
                            /// </summary>
    public class StructureWriterEngineJson : IStructureWriterEngine
    {
        #region Internal fields
        private JsonGenerator _jsonGenerator;
        private SdmxStructureJsonFormat _sdmxStructureJsonFormat;
        //private readonly ITranslator _translator;
        //private readonly Encoding _encoding;
        #endregion

        #region Internal static readonly fields
        private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        #endregion

        #region Constructors
        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureWriterEngineJson" /> class.
        /// </summary>
        /// <param name="outputStream">
        /// <param name="translator">
        /// <param name="encoding">
        ///     The output stream.
        /// </param>
        public StructureWriterEngineJson(Stream outputStream, SdmxStructureJsonFormat sdmxStructureJsonFormat)//ITranslator translator, Encoding encoding
        {
            if (outputStream == null)
                throw new ArgumentNullException("outputStream");

            if (sdmxStructureJsonFormat.Translator == null)
                throw new ArgumentNullException("translator");

            if (sdmxStructureJsonFormat.Encoding == null)
                throw new ArgumentNullException("encoding");

            _jsonGenerator = new JsonGenerator(new StreamWriter(outputStream, Encoding.UTF8));
            _jsonGenerator.WriteStartObject(); //The container for the message

            //_translator = translator;
            //_encoding = encoding;
            
            _sdmxStructureJsonFormat = sdmxStructureJsonFormat;
        }
        #endregion

        #region Private methods
        private void WriteDataflow(IDataflowObject dataflow, bool IsReference)
        {
            /*
            
            dataflow.PassNoNull("dataflow").validTo, 
                dataflow.PassNoNull("dataflow").validFrom, 
            
            */

            if (IsReference)
                _jsonGenerator.WriteObjectFieldStart(dataflow.Urn.ToString());
            else
                _jsonGenerator.WriteStartObject();

            WriteIMaintainableObject(dataflow);

            //Write DSD Ref
            _jsonGenerator.WriteObjectFieldStart("structure");
            _jsonGenerator.WriteStringField("urn", dataflow.DataStructureRef.TargetUrn.ToString());
            _jsonGenerator.WriteEndObject();

            //_log.Debug("{/}");
            _jsonGenerator.WriteEndObject();
        }

        private void WriteAnnotations(IList<IAnnotation> annotations)
        {
            if (ObjectUtil.ValidCollection(annotations))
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
                //IList<ITextTypeWrapper> text = annotation.Text;
                //ITextTypeWrapper defaultLocale = TextTypeUtil.GetDefaultLocale(text);
                //_jsonGenerator.WriteStringField("text", defaultLocale.Value);
                _jsonGenerator.WriteStringField("text", _sdmxStructureJsonFormat.Translator.GetTranslation(annotation.Text));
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

            WriteParty(sender);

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

            _jsonGenerator.WriteArrayFieldStart("receiver");

            foreach (IParty receiver in header.Receiver)
            {
                _jsonGenerator.WriteStartObject();
                WriteParty(receiver);
                _jsonGenerator.WriteEndObject();
            }
                

            _log.Debug("{/receiver}");
            _jsonGenerator.WriteEndArray();
        }

        private void WriteParty(IParty partyObject)
        {
            string senderId = "unknown";
            string senderName = "unknown";

            if (partyObject != null)
            {
                senderId = partyObject.Id;
                if (ObjectUtil.ValidCollection(partyObject.Name))
                    senderName = partyObject.Name[0].Value; //Todo: Why the first one only?

                if (ObjectUtil.ValidCollection(partyObject.Contacts))
                {
                    _jsonGenerator.WriteArrayFieldStart("contacts");
                    foreach (IContact contact in partyObject.Contacts)
                        WriteContact(contact);

                    _jsonGenerator.WriteEndArray();
                }
            }

            _jsonGenerator.WriteStringField("id", senderId);
            _jsonGenerator.WriteStringField("name", senderName);
        }

        private void WriteContact(IContact contact)
        {
            if (contact != null)
            {
                _jsonGenerator.WriteStartObject();
                _log.Debug("{contact}");

                if (contact.Id != null)
                    _jsonGenerator.WriteStringField("id", contact.Id);
                if (ObjectUtil.ValidCollection(contact.Name))
                    _jsonGenerator.WriteStringField("name", contact.Name[0].Value);
                if (ObjectUtil.ValidCollection(contact.Departments))
                    _jsonGenerator.WriteStringField("department", contact.Departments[0].Value);
                if (ObjectUtil.ValidCollection(contact.Role))
                    _jsonGenerator.WriteStringField("role", contact.Role[0].Value);
                if (ObjectUtil.ValidCollection(contact.Email))
                    _jsonGenerator.WriteStringField("email", contact.Email[0]);
                if (ObjectUtil.ValidCollection(contact.Fax))
                    _jsonGenerator.WriteStringField("fax", contact.Fax[0]);
                if (ObjectUtil.ValidCollection(contact.Telephone))
                    _jsonGenerator.WriteStringField("telephone", contact.Telephone[0]);
                if (ObjectUtil.ValidCollection(contact.Uri))
                    _jsonGenerator.WriteStringField("uri", contact.Uri[0]);
                if (ObjectUtil.ValidCollection(contact.X400))
                    _jsonGenerator.WriteStringField("x400", contact.X400[0]);

                _log.Debug("{/contact}");
                _jsonGenerator.WriteEndObject();
            }
        }

        private void WriteIMaintainableObject(IMaintainableObject maintainableObject)
        {
            if (maintainableObject !=null)
            {
                //todo: What about? -> ServiceUrl

                if (maintainableObject.Id != null)
                    _jsonGenerator.WriteStringField("id", maintainableObject.Id);

                if (maintainableObject.Name != null)
                    _jsonGenerator.WriteStringField("name", _sdmxStructureJsonFormat.Translator.GetTranslation(maintainableObject.Names));
                if (maintainableObject.Description != null)
                    _jsonGenerator.WriteStringField("description", _sdmxStructureJsonFormat.Translator.GetTranslation(maintainableObject.Descriptions));

                if (maintainableObject.AgencyId != null)
                    _jsonGenerator.WriteStringField("agencyID", maintainableObject.AgencyId);

                if (maintainableObject.Version != null)
                    _jsonGenerator.WriteStringField("version", maintainableObject.Version);

                if (maintainableObject.IsFinal != null && maintainableObject.IsFinal.IsSet())
                    _jsonGenerator.WriteBooleanField("isFinal", maintainableObject.IsFinal.IsTrue);

                if (maintainableObject.Urn != null)
                    _jsonGenerator.WriteStringField("urn", maintainableObject.Urn.ToString());

                if (maintainableObject.Uri != null)
                    _jsonGenerator.WriteStringField("uri", maintainableObject.Uri.ToString());

                WriteAnnotations(maintainableObject.Annotations);

                if (maintainableObject.StartDate != null && maintainableObject.StartDate.Date.HasValue)
                    _jsonGenerator.WriteStringField("validFrom", DateUtil.FormatDate(maintainableObject.StartDate.Date.Value, TimeFormatEnumType.DateTime));

                if (maintainableObject.EndDate != null && maintainableObject.EndDate.Date.HasValue)
                    _jsonGenerator.WriteStringField("validTo", DateUtil.FormatDate(maintainableObject.EndDate.Date.Value, TimeFormatEnumType.DateTime));

                if(maintainableObject.IsExternalReference != null && maintainableObject.IsExternalReference.IsSet())
                    _jsonGenerator.WriteBooleanField("IsExternalReference", maintainableObject.IsExternalReference.IsTrue);

                if (maintainableObject.StructureUrl != null)
                    _jsonGenerator.WriteStringField("structureUrl", maintainableObject.StructureUrl.ToString());
            }
        }

        private void WriteCategorisation(ICategorisationObject categorisation)
        {
            if (categorisation != null)
            {
                _jsonGenerator.WriteObjectFieldStart(categorisation.Urn.ToString());

                WriteIMaintainableObject(categorisation);

                _jsonGenerator.WriteObjectFieldStart("source");
                _jsonGenerator.WriteStringField("urn", categorisation.StructureReference.TargetUrn.ToString());
                _jsonGenerator.WriteEndObject();

                _jsonGenerator.WriteObjectFieldStart("target");
                _jsonGenerator.WriteStringField("urn", categorisation.CategoryReference.TargetUrn.ToString());
                _jsonGenerator.WriteEndObject();

                _jsonGenerator.WriteEndObject();
            }
        }

        private void WriteCategoryScheme(ICategorySchemeObject categoryScheme, ISet<ICategorisationObject> categorisations, bool IsReference)
        {
            if (categoryScheme != null)
            {
                if (IsReference)
                    _jsonGenerator.WriteObjectFieldStart(categoryScheme.Urn.ToString());
                else
                    _jsonGenerator.WriteStartObject();

                WriteIMaintainableObject(categoryScheme);
                WriteCategories(categoryScheme.Items, categorisations);

                _jsonGenerator.WriteEndObject();
            }
        }

        private void WriteCategories(IList<ICategoryObject> categories, ISet<ICategorisationObject> categorisations)
        {
            if (categories != null)
            {
                _jsonGenerator.WriteArrayFieldStart("items");
                foreach (ICategoryObject cat in categories)
                    WriteCategory(cat, categorisations);

                _jsonGenerator.WriteEndArray();
            }
        }

        private void WriteCategory(ICategoryObject category, ISet<ICategorisationObject> categorisations)
        {
            if (category != null)
            {
                //_jsonGenerator.WriteObjectFieldStart(category.Urn.ToString());
                _jsonGenerator.WriteStartObject();

                if (category.Id != null)
                    _jsonGenerator.WriteStringField("id", category.Id);

                if (category.Name != null)
                    _jsonGenerator.WriteStringField("name", _sdmxStructureJsonFormat.Translator.GetTranslation(category.Names));
                if (category.Description != null)
                    _jsonGenerator.WriteStringField("description", _sdmxStructureJsonFormat.Translator.GetTranslation(category.Descriptions));

                if (category.Urn != null)
                    _jsonGenerator.WriteStringField("urn", category.Urn.ToString());

                if (category.Uri != null)
                    _jsonGenerator.WriteStringField("uri", category.Uri.ToString());

                WriteAnnotations(category.Annotations);

                PopulatedCategorisations(category, categorisations);

                if (category.Items.Count > 0)
                {
                    _jsonGenerator.WriteArrayFieldStart("items");
                    foreach (ICategoryObject cat in category.Items)
                        WriteCategory(cat, categorisations);
                    _jsonGenerator.WriteEndArray();
                }

                _jsonGenerator.WriteEndObject();
            }
        }
        private void WriteAgencyScheme(IAgencyScheme agencyScheme, bool IsReference)
        {
            if (agencyScheme != null)
            {
                if (IsReference)
                    _jsonGenerator.WriteObjectFieldStart(agencyScheme.Urn.ToString());
                else
                    _jsonGenerator.WriteStartObject();

                WriteIMaintainableObject(agencyScheme);

                if (agencyScheme.Items != null)
                    WriteItems<IAgency>(agencyScheme.Items);

                _jsonGenerator.WriteEndObject();
            }
        }

        private void WriteItems<T>(IList<T> items)
            where T : IItemObject
        {
            if (items.Count > 0)
            {
                _jsonGenerator.WriteArrayFieldStart("items");
                foreach (T it in items)
                {
                    _jsonGenerator.WriteStartObject();

                    if(it.Id != null)
                        _jsonGenerator.WriteStringField("id", it.Id);
                    if (it.Urn != null)
                        _jsonGenerator.WriteStringField("urn", it.Urn.ToString());
                    if (it.Name != null)
                        _jsonGenerator.WriteStringField("name", _sdmxStructureJsonFormat.Translator.GetTranslation(it.Names));
                    if (it.Description != null)
                        _jsonGenerator.WriteStringField("description", _sdmxStructureJsonFormat.Translator.GetTranslation(it.Descriptions));

                    WriteAnnotations(it.Annotations);

                    _jsonGenerator.WriteEndObject();
                }

                _jsonGenerator.WriteEndArray();
            }
        }

        /// <summary>
        ///     Populate categorisations to <paramref name="builtObj" /> if <paramref name="categorisations" /> is not null
        /// </summary>
        /// <param name="buildFrom">
        ///     The source object.
        /// </param>
        /// <param name="categorisations">
        ///     The categorisations.
        /// </param>
        private void PopulatedCategorisations(IIdentifiableObject buildFrom,IEnumerable<ICategorisationObject> categorisations)
        {
            if (categorisations != null)
            {
                List <DataflowRefType> dataflowRefTypes = new List<DataflowRefType>();

                /* foreach */
                foreach (ICategorisationObject cat in categorisations)
                {
                    ICrossReference catRef = cat.CategoryReference;
                    if (catRef.IsMatch(buildFrom))
                    {
                        switch (cat.StructureReference.TargetReference.EnumType)
                        {
                            case SdmxStructureEnumType.Dataflow:
                                {
                                    var dataflowRefType = new DataflowRefType();

                                    IMaintainableRefObject maintainableReference = cat.StructureReference.MaintainableReference;
                                    string str1 = maintainableReference.AgencyId;
                                    if (!string.IsNullOrWhiteSpace(str1))
                                        dataflowRefType.AgencyID = maintainableReference.AgencyId;

                                    string str3 = maintainableReference.MaintainableId;
                                    if (!string.IsNullOrWhiteSpace(str3))
                                        dataflowRefType.DataflowID = maintainableReference.MaintainableId;

                                    string str4 = maintainableReference.Version;
                                    if (!string.IsNullOrWhiteSpace(str4))
                                        dataflowRefType.Version = maintainableReference.Version;

                                    dataflowRefType.URN = cat.StructureReference.TargetUrn;

                                    dataflowRefTypes.Add(dataflowRefType);
                                }

                                break;
                        }
                    }
                }

                if (dataflowRefTypes.Count > 0)
                {
                    //Todo: create a method for writting links !
                    _jsonGenerator.WriteArrayFieldStart("links");

                    foreach (DataflowRefType drt in dataflowRefTypes)
                    {
                        _jsonGenerator.WriteStartObject();

                        _jsonGenerator.WriteStringField("href", drt.URN.ToString());
                        _jsonGenerator.WriteStringField("rel", "dataflow");

                        _jsonGenerator.WriteEndObject();
                    }

                    _jsonGenerator.WriteEndArray();
                }
            }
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

            /*if (sdmxObjects.HasDataflows)
            {
                _log.Debug("{resources}");
                _jsonGenerator.WriteArrayFieldStart("resources");

                foreach (IDataflowObject df in sdmxObjects.Dataflows)
                    WriteDataflow(df);

                _jsonGenerator.WriteEndArray();
                _log.Debug("{/resources}");
            }*/

            _log.Debug("{resources}");
            _jsonGenerator.WriteArrayFieldStart("resources");

            switch (_sdmxStructureJsonFormat.RequestedStructureType)
            {
                case SdmxStructureEnumType.Dataflow:
                    {
                        foreach (IDataflowObject df in sdmxObjects.Dataflows)
                            WriteDataflow(df, false);

                        break;
                    }
                case SdmxStructureEnumType.CategoryScheme:
                    {
                        foreach (ICategorySchemeObject catSch in sdmxObjects.CategorySchemes)
                            WriteCategoryScheme(catSch, sdmxObjects.Categorisations, false);
                        break;
                    }
                case SdmxStructureEnumType.AgencyScheme:
                    {
                        foreach (IAgencyScheme agSch in sdmxObjects.AgenciesSchemes)
                            WriteAgencyScheme(agSch, false);
                        break;
                    }
            }

            _jsonGenerator.WriteEndArray();
            _log.Debug("{/resources}");

            _log.Debug("{references}");
            _jsonGenerator.WriteObjectFieldStart("references");

            if (_sdmxStructureJsonFormat.RequestedStructureType != SdmxStructureEnumType.Dataflow)
                foreach (IDataflowObject df in sdmxObjects.Dataflows)
                    WriteDataflow(df, true);

            if (_sdmxStructureJsonFormat.RequestedStructureType != SdmxStructureEnumType.CategoryScheme)
                foreach (ICategorySchemeObject catSch in sdmxObjects.CategorySchemes)
                    WriteCategoryScheme(catSch, sdmxObjects.Categorisations, true);

            //Categorisation has no meaning in the Data Discovery use case, SDMX-JSON doesn’t return that artefact but returns DataFlows directly 
            //as children of Categories, resolving the relationship dynamically
            /*foreach (ICategorisationObject cat in sdmxObjects.Categorisations)
                WriteCategorisation(cat);
             */

            if (_sdmxStructureJsonFormat.RequestedStructureType != SdmxStructureEnumType.AgencyScheme)
                foreach (IAgencyScheme agSch in sdmxObjects.AgenciesSchemes)
                    WriteAgencyScheme(agSch, true);
                
            _jsonGenerator.WriteEndObject();
            _log.Debug("{/references}");

            _jsonGenerator.Flush();
            _jsonGenerator.Close(); //Todo: We should Close on Dispose?
        }
        #endregion

        #region properties
        ///// <summary>
        ///// 
        ///// </summary>
        //public Encoding Encoding
        //{
        //    get
        //    {
        //        return this._encoding;
        //    }
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        //public ITranslator Translator
        //{
        //    get
        //    {
        //        return this._translator;
        //    }
        //}

        /// <summary>
        /// 
        /// </summary>
        public SdmxStructureJsonFormat SdmxStructureJsonFormat
        {
            get
            {
                return this._sdmxStructureJsonFormat;
            }
        }
        #endregion
    }
}