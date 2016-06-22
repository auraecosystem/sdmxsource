// -----------------------------------------------------------------------
// <copyright file="SdmxObjectsV21Builder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SdmxObjects
{
    using System;
    using System.Collections.Generic;
    using Api.Builder;
    using Api.Model.Mutable.Base;
    using Api.Model.Objects.Base;
    using Api.Model.Objects.Reference;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.CategoryScheme;

    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;

    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Util;
    using Sdmx.SdmxObjects.Model.Mutable.Base;
    using Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
    using Sdmx.SdmxObjects.Model.Objects.Base;
    using Util.Objects.Reference;    //using DataStructureType = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure.DataStructureType;
    //using StructureType = Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message.StructureType;

    /// <summary>
    ///     
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "It is OK. Big number of SDMX v2.1 artefacts")]
    public class SdmxObjectsJsonBuilder : AbstractSdmxObjectsBuilder, IBuilder<ISdmxObjects, JObject>
    {
        private static string locale = "en"; //Todo: How to define the Language.

        /// <summary>
        ///     Build beans from Json Structure Document
        /// </summary>
        /// <param name="structuresDoc">
        ///     The structures Doc.
        /// </param>
        /// <returns>
        ///     The <see cref="ISdmxObjects" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="structuresDoc"/> is <see langword="null" />.</exception>
        public ISdmxObjects Build(JObject structuresDoc)
        {
            if (structuresDoc == null)
            {
                throw new ArgumentNullException("structuresDoc");
            }

            JToken headerToken;
            if (structuresDoc.TryGetValue("header", StringComparison.OrdinalIgnoreCase, out headerToken))
                return this.Build(structuresDoc, ProcessHeader(headerToken), null);
            else
                return new SdmxObjectsImpl();
        }


        /// <summary>
        ///     Process the header.
        /// </summary>
        /// <param name="baseHeaderType">
        ///     The base header type.
        /// </param>
        /// <returns>
        ///     The <see cref="IHeader" />.
        /// </returns>
        private static IHeader ProcessHeader(JToken baseHeaderType)
        {
            var test = baseHeaderType["test"];

            string id = null;
            DateTime? prepared = null;
            DateTime? reportingBegin = null;
            DateTime? reportingEnd = null;
            IList<IParty> receiver = null;
            IParty sender = null;
            bool isTest = false;

            IDictionary<string, string> additionalAttributes = null;
            IList< IDatasetStructureReference > structures = null;
            IStructureReference dataProviderReference = null;
            DatasetAction datasetAction = null;
            string datasetId = null;
            DateTime? embargoDate = null;
            DateTime? extracted = null;
            IList<ITextTypeWrapper> name = null;
            IList<ITextTypeWrapper> source = null;

            if (baseHeaderType["id"] != null)
                id = baseHeaderType.Value<string>("id");
            if (baseHeaderType["prepared"] != null)
                prepared = baseHeaderType.Value<DateTime>("prepared");

            if (baseHeaderType["receiver"] != null)
            {
                JObject joReceiver = (JObject)baseHeaderType["receiver"];

                if (joReceiver.HasValues)
                {
                    List<ITextTypeWrapper> receiverName = null;
                    if (joReceiver["name"] != null)//
                        receiverName = new List<ITextTypeWrapper> { new TextTypeWrapperImpl(locale, joReceiver.Value<string>("name"), null) };

                    receiver = new List<IParty> { new PartyCore(receiverName, joReceiver.Value<string>("id"), new List<IContact>(), null) };
                }
            }

            if (baseHeaderType["sender"] != null)
            {
                JObject joSender = (JObject)baseHeaderType["sender"];

                if (joSender.HasValues)
                {
                    List<ITextTypeWrapper> senderName = null;
                    if (joSender["name"] != null)//
                        senderName = new List<ITextTypeWrapper> { new TextTypeWrapperImpl(locale, joSender.Value<string>("name"), null) };

                    sender = new PartyCore(senderName, joSender.Value<string>("id"), null, null);
                }
                    
            }

            if (baseHeaderType["reportingBegin"] != null)
                reportingBegin = baseHeaderType.Value<DateTime>("reportingBegin");

            if (baseHeaderType["reportingEnd"] != null)
                reportingEnd = baseHeaderType.Value<DateTime>("reportingEnd");

            if (baseHeaderType["test"] != null)
                isTest = baseHeaderType.Value<bool>("test");

                return new HeaderImpl(additionalAttributes, structures, dataProviderReference, datasetAction, id, datasetId, embargoDate, extracted, prepared, reportingBegin, reportingEnd, name, source, receiver, sender, isTest);
        }

        /// <summary>
        /// Build SDMX objects from v2.1 structures
        /// </summary>
        /// <param name="structures">The structures</param>
        /// <param name="header">The header.</param>
        /// <param name="action">The action.</param>
        /// <returns>the container of all beans built</returns>
        private ISdmxObjects Build(JObject structures, IHeader header, DatasetAction action)
        {
            var beans = new SdmxObjectsImpl(header, action);
            if (structures["resources"] != null)
                this.ProcessDataflows((JArray)structures["resources"], beans);
            //this.ProcessCategorySchemes(structures.CategorySchemes, beans);
            //this.ProcessCategorisations(structures.Categorisations, beans);
            //this.ProcessDataStructures(structures.DataStructures, beans);
            //this.ProcessStructureSets(structures.StructureSets, beans);
            return beans;
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////
        //////////            VERSION 2.1 METHODS FOR STRUCTURES          ///////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////

        ///// <summary>
        /////     Creates categorisations based on the input categorisation schemes
        ///// </summary>
        ///// <param name="categorisations">
        /////     - if null will not add anything to the beans container
        ///// </param>
        ///// <param name="beans">
        /////     - to add categorisations to
        ///// </param>
        //private void ProcessCategorisations(CategorisationsType categorisations, ISdmxObjects beans)
        //{
        //    var urns = new HashSet<Uri>();
        //    if (categorisations != null && ObjectUtil.ValidCollection(categorisations.Categorisation))
        //    {
        //        /* foreach */
        //        foreach (CategorisationType currentCategorisation in categorisations.Categorisation)
        //        {
        //            try
        //            {
        //                ICategorisationObject categorisationObject = new CategorisationObjectCore(currentCategorisation);
        //                this.AddIfNotDuplicateURN(beans, urns, categorisationObject);
        //            }
        //            catch (Exception th)
        //            {
        //                throw new MaintainableObjectException(
        //                    th, 
        //                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Categorisation), 
        //                    currentCategorisation.agencyID, 
        //                    currentCategorisation.id, 
        //                    currentCategorisation.version);
        //            }
        //        }
        //    }
        //}

        ///// <summary>
        /////     Creates category schemes based on the input category schemes
        ///// </summary>
        ///// <param name="catSchemes">
        /////     - if null will not add anything to the beans container
        ///// </param>
        ///// <param name="beans">
        /////     - to add category schemes to
        ///// </param>
        //private void ProcessCategorySchemes(CategorySchemesType catSchemes, ISdmxObjects beans)
        //{
        //    var urns = new HashSet<Uri>();
        //    if (catSchemes != null && ObjectUtil.ValidCollection(catSchemes.CategoryScheme))
        //    {
        //        /* foreach */
        //        foreach (CategorySchemeType currentCatScheme in catSchemes.CategoryScheme)
        //        {
        //            try
        //            {
        //                ICategorySchemeObject categorySchemeObject = new CategorySchemeObjectCore(currentCatScheme);
        //                this.AddIfNotDuplicateURN(beans, urns, categorySchemeObject);
        //            }
        //            catch (Exception th)
        //            {
        //                throw new MaintainableObjectException(
        //                    th, 
        //                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CategoryScheme), 
        //                    currentCatScheme.agencyID, 
        //                    currentCatScheme.id, 
        //                    currentCatScheme.version);
        //            }
        //        }
        //    }
        //}

        /// <summary>
        ///     Creates dataflows and categorisations based on the input dataflows
        /// </summary>
        /// <param name="dataflows">
        ///     - if null will not add anything to the beans container
        /// </param>
        /// <param name="beans">
        ///     - to add dataflows to beans
        /// </param>
        private void ProcessDataflows(JArray dataflows, ISdmxObjects beans)
        {
            var urns = new HashSet<Uri>();

            //ObjectUtil.ValidArray(dataflows);

            if (dataflows != null && dataflows.Count > 0)
            {
                JObject df = null;
                foreach (JToken currentType in dataflows)
                {
                    //System.Diagnostics.Debug.WriteLine(((JObject)currentType).Value<string>("id"));
                    df = (JObject)currentType;
                    string agencyId = null;
                    string id = null;
                    bool? isFinal = null;
                    string name = null;
                    string description = null;
                    Uri DsdUrn = null;
                    Uri urn = null;

                    string version = null;

                    if (df["agencyID"] != null)
                        agencyId = df.Value<string>("agencyID");

                    if (df["id"] != null)
                        id = df.Value<string>("id");

                    if (df["name"] != null)
                        name = df.Value<string>("name");

                    if (df["description"] != null)
                        description = df.Value<string>("description");

                    if (df["structure"] != null)
                    {
                        JObject joDsd = (JObject)df["structure"];

                        if (joDsd.HasValues && joDsd["urn"] != null)
                            DsdUrn = new Uri(joDsd.Value<string>("urn"));
                    }

                    if (df["isFinal"] != null)
                        isFinal = df.Value<bool>("isFinal");

                    if (df["urn"] != null)
                        urn = new Uri(df.Value<string>("urn"));

                    if (df["version"] != null)
                        version = df.Value<string>("version");

                   try
                    {
                        DataflowMutableCore dmc = new DataflowMutableCore();
                        dmc.AgencyId = agencyId;

                        if (df["annotations"] != null)
                        {
                            JArray jaAnnotations = (JArray)df["annotations"];

                            foreach (JToken annotation in jaAnnotations)
                            {
                                JObject joAnnotation = (JObject)annotation;
                                IAnnotationMutableObject mutable = new AnnotationMutableCore();

                                mutable.Title = joAnnotation.Value<string>("title");
                                if (joAnnotation["text"] != null)
                                    mutable.AddText(locale, joAnnotation.Value<string>("text"));
                                mutable.Type = joAnnotation.Value<string>("type");
                                if (joAnnotation["url"] != null)
                                    mutable.Uri = new Uri(joAnnotation.Value<string>("url"));

                                dmc.AddAnnotation(mutable);
                            }
                        }

                        dmc.DataStructureRef = new StructureReferenceImpl(DsdUrn);
                        dmc.AddDescription(locale, description);
                        //dmc.EndDate
                        //dmc.ExternalReference
                        dmc.FinalStructure = TertiaryBool.ParseBoolean(isFinal);
                        dmc.Id = id;
                        dmc.AddName(locale, name);
                        //dmc.ServiceURL
                        //dmc.StartDate
                        //dmc.StructureType
                        //dmc.StructureURL
                        //dmc.Uri
                        dmc.Urn = urn;
                        dmc.Version = version;

                        IDataflowObject currentDataflow = new DataflowObjectCore(dmc);

                        this.AddIfNotDuplicateURN(beans, urns, currentDataflow);
                    }
                    catch (Exception th)
                    {
                        throw new MaintainableObjectException(
                            th,
                            SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow),
                            agencyId,
                            id,
                            version);
                    }
                }
            }
        }


        ///// <summary>
        /////     Creates DataStructures based on the input DataStructures
        ///// </summary>
        ///// <param name="keyfamilies">
        /////     - if null will not add anything to the beans container
        ///// </param>
        ///// <param name="beans">
        /////     - to add concepts to
        ///// </param>
        //private void ProcessDataStructures(DataStructuresType keyfamilies, ISdmxObjects beans)
        //{
        //    var urns = new HashSet<Uri>();
        //    if (keyfamilies != null && keyfamilies.DataStructure != null)
        //    {
        //        /* foreach */
        //        foreach (DataStructureType currentType in keyfamilies.DataStructure)
        //        {
        //            try
        //            {
        //                this.AddIfNotDuplicateURN(beans, urns, new DataStructureObjectCore(currentType));
        //            }
        //            catch (Exception th)
        //            {
        //                throw new MaintainableObjectException(
        //                    th, 
        //                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dsd), 
        //                    currentType.agencyID, 
        //                    currentType.id, 
        //                    currentType.version);
        //            }
        //        }
        //    }
        //}
    }
}