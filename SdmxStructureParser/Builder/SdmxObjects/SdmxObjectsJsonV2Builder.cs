// -----------------------------------------------------------------------
// <copyright file="SdmxObjectsJsonBuilder.cs" company="EUROSTAT">
//   Date Created : 2016-07-21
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

namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SdmxObjects
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    using Newtonsoft.Json.Linq;

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Api.Model.Mutable.CategoryScheme;
    using Sdmx.SdmxObjects.Model.Mutable.ConceptScheme;
    using Sdmx.SdmxObjects.Model.Objects.ConceptScheme;
    using Api.Model.Mutable.ConceptScheme;

    /// <summary>
    ///     This is the Parser for Json Structure message.
    ///     For the time being it handles Dataflow, AgencyScheme, CategoryScheme requests
    /// </summary>
    //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "It is OK. Big number of SDMX v2.1 artefacts")]
    //[System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1401:FieldsMustBePrivate", Justification = "Reviewed. They are used in private classes and for de-serialization.")]
    public class SdmxObjectsJsonV2Builder : AbstractSdmxObjectsBuilder, IBuilder<ISdmxObjects, JObject>
    {

        /// <summary>
        /// The _sdmx structure json format.
        /// </summary>
        private readonly SdmxStructureJsonFormat _sdmxStructureJsonFormat;


        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxObjectsJsonV2Builder"/> class. 
        /// Main constructor based on a given SdmxStructureJsonFormat
        /// </summary>
        /// <param name="sdmxStructureJsonFormat">
        /// This parameter is used to get the default language and the Type of the Request
        /// </param>
        public SdmxObjectsJsonV2Builder(SdmxStructureJsonFormat sdmxStructureJsonFormat)
        {
            if (sdmxStructureJsonFormat == null)
            {
                throw new ArgumentNullException("sdmxStructureJsonFormat");
            }

            this._sdmxStructureJsonFormat = sdmxStructureJsonFormat;
        }

        /// <summary>
        /// Build beans from Json Structure Document
        /// </summary>
        /// <param name="buildFrom">
        /// The structures Doc.
        /// </param>
        /// <returns>
        /// The <see cref="ISdmxObjects"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="buildFrom"/> is <see langword="null"/>.
        /// </exception>
        public ISdmxObjects Build(JObject buildFrom)
        {
            if (buildFrom == null)
            {
                throw new ArgumentNullException("buildFrom");
            }

            JToken headerToken;
            if (buildFrom.TryGetValue("meta", StringComparison.OrdinalIgnoreCase, out headerToken))
            {
                return this.Build(buildFrom, this.ProcessHeader(headerToken), null);
            }
            else
            {
                return new SdmxObjectsImpl();
            }
        }

        /// <summary>
        /// Build SDMX objects from v2.1 structures
        /// </summary>
        /// <param name="structures">
        /// The structures
        /// </param>
        /// <param name="header">
        /// The header.
        /// </param>
        /// <param name="action">
        /// The action.
        /// </param>
        /// <returns>
        /// the container of all beans built
        /// </returns>
        private ISdmxObjects Build(JObject structures, IHeader header, DatasetAction action)
        {
            var beans = new SdmxObjectsImpl(header, action);
            JObject data = (JObject)structures["data"];

            if (data != null && data.Count > 0)
            {
                this.ProcessDataflows(data["dataflows"], beans);
                this.ProcessAgencySchemes(data["agencySchemes"], beans);
                this.ProcessCategorySchemes(data["categorySchemes"], beans);
                this.ProcessCategorisations(data["categorisations"], beans);
                this.ProcessConceptSchemes(data["conceptSchemes"], beans);
            }

            return beans;
        }

        /// <summary>
        /// Create Annotations based on the input Annotations
        /// </summary>
        /// <param name="data">
        /// JArray of Annotations
        /// </param>
        /// /// <param name="annotableMutableObject">
        /// 
        /// </param>
        /// <returns>
        /// The <see cref="IList{IAnnotationMutableObject}"/>.
        /// </returns>
        private void ProcessAnnotations(JToken data, IAnnotableMutableObject annotableMutableObject)
        {
            if (data["annotations"] != null && annotableMutableObject != null)
            {
                IAnnotationMutableObject mutable;
                JObject joAnnotation;

                foreach (JToken annotation in (JArray)data["annotations"])
                {
                    joAnnotation = (JObject)annotation;
                    mutable = new AnnotationMutableCore();

                    if (joAnnotation["id"] != null)
                    {
                        mutable.Id = joAnnotation.Value<string>("id");
                    }

                    if (joAnnotation["title"] != null)
                    {
                        mutable.Title = joAnnotation.Value<string>("title");
                    }

                    if (joAnnotation["type"] != null)
                    {
                        mutable.Type = joAnnotation.Value<string>("type");
                    }

                    if (joAnnotation["text"] != null)
                    {
                        setLocalTexts((JObject)joAnnotation["text"], mutable.Text);
                    }

                    if (joAnnotation["links"] != null)
                    {
                        //Todo: "links": {
                        //"$ref": "#/definitions/links",
                        //"description": "Also used to specify the Annotation URL which points to an external resource which may contain or supplement the annotation (using 'self' as relationship). If a specific behavior is desired, an annotation type should be defined which specifies the use of this field more exactly. If appropriate, a collection of links to additional external resources."
                        //mutable.Uri = new Uri(joAnnotation.Value<string>("url"));
                    }

                    annotableMutableObject.AddAnnotation(mutable);
                }
            }
        }

        private void setLocalTexts(JObject data, IList<ITextTypeWrapperMutableObject> textTypeWrapper)
        {
            if(data != null && textTypeWrapper != null)
            {
                foreach (var local in data)
                {
                    textTypeWrapper.Add(new TextTypeWrapperMutableCore(local.Key, local.Value.Value<string>()));
                }
            }
        }

        /// <summary>
        /// Creates AgencyScheme based on the input Agency Scheme.
        /// </summary>
        /// <param name="agencySchemes">
        /// - if null will not add anything to the beans container
        /// </param>
        /// <param name="beans">
        /// - to add AgencyScheme to beans
        /// </param>
        private void ProcessAgencySchemes(JToken agencySchemes, ISdmxObjects beans)
        {
            if(agencySchemes != null && beans != null)
            {
                var urns = new HashSet<Uri>();//Todo: See how to manage/fill this list

                AgencySchemeMutableCore asmc;
                Core core;

                foreach (var agencyScheme in agencySchemes)
                {
                    asmc = new AgencySchemeMutableCore();
                    core = this.ProcessMaintainableMutableObject((JObject)agencyScheme, asmc);

                    if(agencyScheme["isPartial"] != null)
                    {
                        asmc.IsPartial = agencyScheme.Value<bool>("isPartial");
                    }

                    ProcessItems<IAgencyMutableObject, AgencyMutableCore>((JArray)agencyScheme["agencies"], "agencies", asmc.Items);

                    try
                    {
                        this.AddIfNotDuplicateURN(beans, urns, new AgencySchemeCore(asmc));
                    }
                    catch (Exception th)
                    {
                        throw new MaintainableObjectException(th, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.AgencyScheme), core.agencyID, core.identifiable.Id, core.version);
                    }
                }
            }
        }

        private void ProcessConceptSchemes(JToken conceptSchemes, ISdmxObjects beans)
        {
            if (conceptSchemes != null && beans != null)
            {
                var urns = new HashSet<Uri>();//Todo: See how to manage/fill this list

                ConceptSchemeMutableCore csmc;
                Core core;

                foreach (var conceptScheme in conceptSchemes)
                {
                    csmc = new ConceptSchemeMutableCore();
                    core = this.ProcessMaintainableMutableObject((JObject)conceptScheme, csmc);

                    if (conceptScheme["isPartial"] != null)
                    {
                        csmc.IsPartial = conceptScheme.Value<bool>("isPartial");
                    }

                    ProcessItems<IConceptMutableObject, ConceptMutableCore>((JArray)conceptScheme["concepts"], "concepts", csmc.Items);

                    try
                    {
                        this.AddIfNotDuplicateURN(beans, urns, new ConceptSchemeObjectCore(csmc));
                    }
                    catch (Exception th)
                    {
                        throw new MaintainableObjectException(th, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ConceptScheme), core.agencyID, core.identifiable.Id, core.version);
                    }
                }
            }
        }

        /// <summary>
        /// Creates categorisations based on the input categorisation schemes
        /// </summary>
        /// <param name="categorisations">
        /// - if null will not add anything to the beans container
        /// </param>
        /// <param name="beans">
        /// - to add categorisations to
        /// </param>
        private void ProcessCategorisations(JToken categorisations, ISdmxObjects beans)
        {
            var urns = new HashSet<Uri>();

            if (categorisations != null && beans != null)
            {
                CategorisationMutableCore cm;
                Core core;

                foreach (var categorisation in categorisations)
                {
                    cm = new CategorisationMutableCore();
                    core = this.ProcessMaintainableMutableObject((JObject)categorisation, cm);
                    
                    if (categorisation["target"] != null)
                    {
                        cm.CategoryReference = new StructureReferenceImpl(categorisation.Value<string>("target"));
                    }

                    if (categorisation["source"] != null)
                    {
                        cm.StructureReference = new StructureReferenceImpl(categorisation.Value<string>("source"));
                    }

                    try
                    {
                        this.AddIfNotDuplicateURN(beans, urns, new CategorisationObjectCore(cm));
                    }
                    catch (Exception th)
                    {
                        throw new MaintainableObjectException(th, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Categorisation), core.agencyID, core.identifiable.Id, core.version);
                    }
                }
            }
        }

        /// <summary>
        /// Creates category schemes based on the input category schemes.
        /// </summary>
        /// <param name="categorySchemes">
        /// - if null will not add anything to the beans container
        /// </param>
        /// <param name="beans">
        /// - to add category schemes to
        /// </param>
        private void ProcessCategorySchemes(JToken categorySchemes, ISdmxObjects beans)
        {
            if (categorySchemes != null && beans != null)
            {
                var urns = new HashSet<Uri>();//Todo: See how to manage/fill this list

                CategorySchemeMutableCore csmc;
                Core core;

                foreach (var categoryScheme in categorySchemes)
                {
                    csmc = new CategorySchemeMutableCore();
                    core = this.ProcessMaintainableMutableObject((JObject)categoryScheme, csmc);

                    if (categoryScheme["isPartial"] != null)
                    {
                        csmc.IsPartial = categoryScheme.Value<bool>("isPartial");
                    }

                    ProcessItems< ICategoryMutableObject, CategoryMutableCore > ((JArray)categoryScheme["categories"], "categories", csmc.Items);

                    try
                    {
                        this.AddIfNotDuplicateURN(beans, urns, new CategorySchemeObjectCore(csmc));
                    }
                    catch (Exception th)
                    {
                        throw new MaintainableObjectException(th, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CategoryScheme), core.agencyID, core.identifiable.Id, core.version);
                    }
                }
            }
        }

        private void ProcessItems<T, V>(JArray items, string type, IList<T> itemScheme) where T : class, IItemMutableObject where V : T, new ()
        {
            if (items != null && itemScheme != null)
            {
                foreach (var item in items)
                {
                    T itemMutable = (new V()) as T;

                    if (itemMutable != null)
                    {
                        var identifiableObject = new IdentifiableObject((JObject)item, itemMutable.StructureType.EnumType);
                        itemMutable.Id = identifiableObject.Id;
                        itemMutable.Uri = identifiableObject.Uri;
                        
                        ProcessNameableMutableObject((JObject)item, itemMutable);

                        var conceptMutableObject = itemMutable as IConceptMutableObject;

                        if (conceptMutableObject != null)
                        {
                            ProcessConceptSpecific((JObject)item, conceptMutableObject);
                        }

                        var hierarchicalItemMutable = itemMutable as IHierarchicalItemMutableObject<T>;

                        if (item[type] != null && hierarchicalItemMutable != null)
                        {
                            ProcessItems<T, V>((JArray)item[type], type, hierarchicalItemMutable.Items);
                        }

                        itemScheme.Add(itemMutable);
                    }
                }
            }
        }

        private void ProcessConceptSpecific(JObject conceptData, IConceptMutableObject conceptMutableObject)
        {
            if(conceptData != null && conceptMutableObject != null)
            {
                var coreRepresentation = conceptData["coreRepresentation"];
                if (coreRepresentation != null)
                {
                    conceptMutableObject.CoreRepresentation = new RepresentationMutableCore();
                    if(coreRepresentation["enumeration"] != null)
                    {
                        conceptMutableObject.CoreRepresentation.Representation = new StructureReferenceImpl(coreRepresentation.Value<string>("enumeration"));
                    }

                    if (coreRepresentation["textFormat"] != null)
                    {
                        conceptMutableObject.CoreRepresentation.TextFormat = new TextFormatMutableCore();
                        ProcessTextFormat((JObject)coreRepresentation["textFormat"], conceptMutableObject.CoreRepresentation.TextFormat);
                    }
                }

                if (conceptData["isoConceptReference"] != null)
                {
                    conceptMutableObject.IsoConceptReference = new StructureReferenceImpl(conceptData.Value<string>("isoConceptReference"));
                }
            }
        }

        private void ProcessTextFormat(JObject textFormatData, ITextFormatMutableObject textFormatMutableObject)
        {
            if (textFormatData != null && textFormatMutableObject != null)
            {
                if (textFormatData["textType"] != null)
                {
                    //todo: Manage Exception about parsing the Enum
                    textFormatMutableObject.TextType = TextType.GetFromEnum((TextEnumType)Enum.Parse(typeof(TextEnumType), textFormatData.Value<string>("textType")));
                }

                if (textFormatData["decimals"] != null)
                {
                    textFormatMutableObject.Decimals = textFormatData.Value<long?>("decimals");
                }

                if (textFormatData["startValue"] != null)
                {
                    textFormatMutableObject.StartValue = textFormatData.Value<decimal?>("startValue");
                }

                if (textFormatData["endValue"] != null)
                {
                    textFormatMutableObject.EndValue = textFormatData.Value<decimal?>("endValue");
                }

                if (textFormatData["interval"] != null)
                {
                    textFormatMutableObject.Interval = textFormatData.Value<decimal?>("interval");
                }

                if (textFormatData["isSequence"] != null)
                {
                    textFormatMutableObject.Sequence = TertiaryBool.ParseBoolean(textFormatData.Value<bool>("interval"));
                }

                if (textFormatData["maxLength"] != null)
                {
                    textFormatMutableObject.MaxLength = textFormatData.Value<long?>("maxLength");
                }

                if (textFormatData["minLength"] != null)
                {
                    textFormatMutableObject.MinLength = textFormatData.Value<long?>("minLength");
                }

                if (textFormatData["pattern"] != null)
                {
                    textFormatMutableObject.Pattern = textFormatData.Value<string>("pattern");
                }

                if (textFormatData["minValue"] != null)
                {
                    textFormatMutableObject.MinValue = textFormatData.Value<decimal?>("minValue");
                }

                if (textFormatData["maxValue"] != null)
                {
                    textFormatMutableObject.MaxValue = textFormatData.Value<decimal?>("maxValue");
                }

                if (textFormatData["startTime"] != null)
                {
                    textFormatMutableObject.StartTime = getSdmxDate(textFormatData.Value<DateTime?>("startTime"), TimeFormatEnumType.DateTime);
                }

                if (textFormatData["endTime"] != null)
                {
                    textFormatMutableObject.EndTime = getSdmxDate(textFormatData.Value<DateTime?>("endTime"), TimeFormatEnumType.DateTime);
                }

                if (textFormatData["timeInterval"] != null)
                {
                    textFormatMutableObject.TimeInterval = textFormatData.Value<string>("timeInterval");
                }

                if (textFormatData["isMultiLingual"] != null)
                {
                    textFormatMutableObject.Multilingual = TertiaryBool.ParseBoolean(textFormatData.Value<bool>("isMultiLingual"));
                }
            }
        }

        private SdmxDateCore getSdmxDate(DateTime? dateTime, TimeFormatEnumType timeFormatEnumType)
        {
           return new SdmxDateCore(dateTime, timeFormatEnumType);
        }

        /// <summary>
        /// Creates dataflows based on the input dataflows.
        /// </summary>
        /// <param name="dataflows">
        /// - if null will not add anything to the beans container
        /// </param>
        /// <param name="beans">
        /// - to add dataflows to beans
        /// </param>
        private void ProcessDataflows(JToken dataflows, ISdmxObjects beans)
        {
            if (dataflows != null && beans != null)
            {
                DataflowMutableCore dmc;
                Core core;

                foreach (var dataflow in dataflows)
                {
                    if (dataflow["structure"] != null)//Todo: confirm that if no Structure is defined then we skip the DF
                    {
                        dmc = new DataflowMutableCore();
                        core = this.ProcessMaintainableMutableObject((JObject)dataflow, dmc);
                        dmc.DataStructureRef = new StructureReferenceImpl(dataflow.Value<string>("structure"));

                        try
                        {
                            this.AddIfNotDuplicateURN(beans, new HashSet<Uri>(), new DataflowObjectCore(dmc));
                        }
                        catch (Exception th)
                        {
                            throw new MaintainableObjectException(th, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow), core.agencyID, core.identifiable.Id, core.version);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Process the header.
        /// </summary>
        /// <param name="baseHeaderType">
        /// The base header type.
        /// </param>
        /// <returns>
        /// The <see cref="IHeader"/>.
        /// </returns>
        private IHeader ProcessHeader(JToken baseHeaderType)
        {
            string id = null;
            DateTime? prepared = null;
            DateTime? reportingBegin = null;
            DateTime? reportingEnd = null;
            IList<IParty> receiver = null;
            IParty sender = null;
            bool isTest = false;

            IDictionary<string, string> additionalAttributes = null;
            IList<IDatasetStructureReference> structures = null;
            IStructureReference dataProviderReference = null;
            DatasetAction datasetAction = null;
            string datasetId = null;
            DateTime? embargoDate = null;
            DateTime? extracted = null;
            IList<ITextTypeWrapper> name = null;
            IList<ITextTypeWrapper> source = null;

            if (baseHeaderType["id"] != null)
            {
                id = baseHeaderType.Value<string>("id");
            }

            if (baseHeaderType["prepared"] != null)
            {
                prepared = baseHeaderType.Value<DateTime>("prepared");
            }

            if (baseHeaderType["receiver"] != null)
            {
                JArray jaReceiver = (JArray)baseHeaderType["receiver"];

                if (jaReceiver.HasValues)
                {
                    List<ITextTypeWrapper> receiverName = new List<ITextTypeWrapper>();
                    receiver = new List<IParty>();

                    foreach (JObject joReceiver in jaReceiver)
                    {
                        if (joReceiver["name"] != null)
                        {
                            //receiverName.Add(new TextTypeWrapperImpl(this._locale, joReceiver.Value<string>("name"), null));
                        }

                        receiver.Add(new PartyCore(receiverName, joReceiver.Value<string>("id"), new List<IContact>(), null));
                    }
                }
            }

            if (baseHeaderType["sender"] != null)
            {
                JObject joSender = (JObject)baseHeaderType["sender"];

                if (joSender.HasValues)
                {
                    List<ITextTypeWrapper> senderName = null;
                    if (joSender["name"] != null)
                    {
                        //senderName = new List<ITextTypeWrapper> { new TextTypeWrapperImpl(this._locale, joSender.Value<string>("name"), null) };
                    }

                    sender = new PartyCore(senderName, joSender.Value<string>("id"), null, null);
                }
            }

            if (baseHeaderType["reportingBegin"] != null)
            {
                reportingBegin = baseHeaderType.Value<DateTime>("reportingBegin");
            }

            if (baseHeaderType["reportingEnd"] != null)
            {
                reportingEnd = baseHeaderType.Value<DateTime>("reportingEnd");
            }

            if (baseHeaderType["test"] != null)
            {
                isTest = baseHeaderType.Value<bool>("test");
            }

            return new HeaderImpl(additionalAttributes, structures, dataProviderReference, datasetAction, id, datasetId, embargoDate, extracted, prepared, reportingBegin, reportingEnd, name, source, receiver, sender, isTest);
        }

        ///// <summary>
        ///// Process a base Item properties to be used by an ItemMutableCore such as a Category.
        ///// </summary>
        ///// <param name = "itemMutableCore" >
        ///// Item to fill properties
        ///// </param>
        ///// <param name = "item" >
        ///// Json Object data
        ///// </param>
        //private void ProcessItemMutableCore(ItemMutableCore itemMutableCore, JObject item)
        //{
        //    var identifiableObject = new IdentifiableObject(item, SdmxStructureEnumType.Any); //todo: type
        //    if (item["annotations"] != null)
        //    {
        //        foreach (IAnnotationMutableObject annotation in this.GetAnnotations((JArray)item["annotations"]))
        //        {
        //            itemMutableCore.AddAnnotation(annotation);
        //        }
        //    }

        //    itemMutableCore.Id = identifiableObject.Id;
        //    itemMutableCore.Uri = identifiableObject.Uri;
        //    itemMutableCore.Urn = identifiableObject.Urn;
        //    ProcessNameableMutableObject(item, itemMutableCore);
        //}

        /// <summary>
        /// Process the relationship link between a Category and a dataflow and create the Categorisation accordingly.
        /// </summary>
        /// <param name="targetCategory">
        /// The target Category
        /// </param>
        /// <param name="link">
        /// The link
        /// </param>
        /// <param name="beans">
        /// - if null will not add anything to the beans container
        /// </param>
        private void ProcessLink(CategoryMutableCore targetCategory, JObject link, ISdmxObjects beans)
        {
            var urns = new HashSet<Uri>();

            if (link != null && link.HasValues && link["href"] != null)
            {
                CategorisationMutableCore cm = new CategorisationMutableCore();

                cm.CategoryReference = new StructureReferenceImpl(targetCategory.Urn.ToString());
                cm.StructureReference = new StructureReferenceImpl(link.Value<string>("href"));
                cm.Id = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", cm.CategoryReference.GetHashCode(), cm.StructureReference.GetHashCode());
                cm.AgencyId = cm.StructureReference.AgencyId;

                string name = string.Format(CultureInfo.InvariantCulture, "Categorisation between: {0} and {1} {2}", cm.CategoryReference, cm.StructureReference.TargetReference.StructureType, cm.StructureReference.MaintainableReference);

                //cm.AddName(this._locale, name);

                try
                {
                    this.AddIfNotDuplicateURN(beans, urns, new CategorisationObjectCore(cm));
                }
                catch (Exception th)
                {
                    throw new MaintainableObjectException(th, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Categorisation), cm.AgencyId, cm.Id, string.Empty);
                }
            }
        }

        /// <summary>
        /// Processing base object properties to be used by IMaintainableMutableObject such as Dataflow, Category Scheme, Agency Scheme, etc.
        /// </summary>
        /// <param name="mutableCore">
        /// IMaintainableMutableObject to fill the properties
        /// </param>
        /// <param name="data">
        /// Json Object data
        /// </param>
        /// <returns>
        /// The <see cref="Core"/>.
        /// </returns>
        private Core ProcessMaintainableMutableObject(JObject data, IMaintainableMutableObject mutableCore)
        {
            Core core = new Core(data);
            mutableCore.AgencyId = core.agencyID;

            mutableCore.FinalStructure = TertiaryBool.ParseBoolean(core.isFinal);
            mutableCore.Id = core.identifiable.Id;
            mutableCore.StartDate = core.startDate;
            mutableCore.EndDate = core.endDate;
            mutableCore.Uri = core.identifiable.Uri;
            mutableCore.Version = core.version;

            ProcessNameableMutableObject(data, mutableCore);

            return core;
        }

        private void ProcessNameableMutableObject(JObject data, INameableMutableObject nameableObject)
        {
            if (data != null && nameableObject != null)
            {
                setLocalTexts((JObject)data["name"], nameableObject.Names);
                setLocalTexts((JObject)data["description"], nameableObject.Descriptions);

                this.ProcessAnnotations(data, nameableObject);
            }
        }

        /// <summary>
        /// Internal class to get a core equivalent of an artefact.
        /// </summary>
        private class Core
        {
            /// <summary>
            /// The agency id.
            /// </summary>
            public string agencyID = null;

            /// <summary>
            /// The end date.
            /// </summary>
            public DateTime? endDate;

            /// <summary>
            /// The is final.
            /// </summary>
            public bool? isFinal = null;

            /// <summary>
            /// The nameable.
            /// </summary>
            public IdentifiableObject identifiable = null;

            /// <summary>
            /// The start date.
            /// </summary>
            public DateTime? startDate;

            /// <summary>
            /// The version.
            /// </summary>
            public string version = null;

            public bool? isExternalReference = null;

            /// <summary>
            /// Initializes a new instance of the <see cref="Core"/> class.
            /// </summary>
            /// <param name="jo">
            /// The jo.
            /// </param>
            public Core(JObject jo)
            {
                //Uri ServiceURL { get; set; }
                //Uri StructureURL { get; set; }
                //bool Stub { get; set; }
                
                if (jo["agencyID"] != null)
                {
                    this.agencyID = jo.Value<string>("agencyID");
                }//todo: Else throw exception because field is mandatory

                if (jo["isFinal"] != null)
                {
                    this.isFinal = jo.Value<bool>("isFinal");
                }

                if (jo["version"] != null)
                {
                    this.version = jo.Value<string>("version");
                }//todo: Else throw exception because field is mandatory

                if (jo["validFrom"] != null)
                {
                    this.startDate = jo.Value<DateTime>("validFrom");
                }

                if (jo["validTo"] != null)
                {
                    this.endDate = jo.Value<DateTime>("validTo");
                }
                
                if (jo["isExternalReference"] != null)
                {
                    this.isExternalReference = jo.Value<bool>("isExternalReference");
                }

                this.identifiable = new IdentifiableObject(jo, SdmxStructureEnumType.Any); //todo: Type
            }
        }

        /// <summary>
        /// Internal Base class to get the Identifiable Object properties
        /// </summary>
        private class IdentifiableObject : IIdentifiableMutableObject
        {
            private readonly JObject _jidentifiableObject;
            private readonly SdmxStructureType _structureType;

            /// <summary>
            /// Initializes a new instance of the <see cref="IdentifiableObject"/> class.
            /// </summary>
            /// <param name="jo"></param>
            /// <param name="structureType"></param>
            public IdentifiableObject(JObject jo, SdmxStructureEnumType structureType)
            {
                _jidentifiableObject = jo;
                //_structureType = structureType; //todo
            }

            public IList<IAnnotationMutableObject> Annotations
            {
                get
                {
                    throw new NotImplementedException();
                }
            }

            public string Id
            {
                get
                {
                    return _jidentifiableObject.Value<string>("id");
                }

                set
                {
                    throw new NotImplementedException();
                }
            }

            public SdmxStructureType StructureType
            {
                get
                {
                    return _structureType;
                }
            }

            public Uri Uri
            {
                get
                {
                    return _jidentifiableObject["uri"] != null ? new Uri(_jidentifiableObject.Value<string>("uri")) : null;
                }

                set
                {
                    throw new NotImplementedException();
                }
            }

            public Uri Urn
            {
                get
                {
                    return _jidentifiableObject["urn"] != null ? new Uri(_jidentifiableObject.Value<string>("urn")) : null;
                }
            }

            public void AddAnnotation(IAnnotationMutableObject annotation)
            {
                throw new NotImplementedException();
            }

            public IAnnotationMutableObject AddAnnotation(string title, string type, string url)
            {
                throw new NotImplementedException();
            }
        }

        /// <summary>
        /// Internal class to get the Nameable Object properties
        /// </summary>
        private class NameableObject : IdentifiableObject
        {
            /// <summary>
            /// The description.
            /// </summary>
            public Dictionary<string, string> descriptions = null;

            /// <summary>
            /// The name.
            /// </summary>
            public Dictionary<string, string> names = null;

            /// <summary>
            /// Initializes a new instance of the <see cref="NameableObject"/> class.
            /// </summary>
            /// <param name="jo">
            /// The jo.
            /// </param>
            public NameableObject(JObject jo, SdmxStructureEnumType structureType)
                : base(jo, structureType)
            {
                if (jo["name"] != null)
                {
                    //this.names = jo.Value<string>("name");
                }

                if (jo["description"] != null)
                {
                    //this.descriptions = jo.Value<string>("description");
                }
            }
        }
    }
}