// -----------------------------------------------------------------------
// <copyright file="InMemoryRetrievalManager.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureRetrieval.
//     SdmxStructureRetrieval is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureRetrieval is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureRetrieval.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.Collections.Generic;

using log4net;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Manager.Persist;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.CrossReference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.Query;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Engine;
using Org.Sdmxsource.Sdmx.Util.Objects;
using Org.Sdmxsource.Sdmx.Util.Objects.Container;

namespace Org.Sdmxsource.Sdmx.StructureRetrieval.Manager
{
    /// <summary>
    ///     The local retrieval manager provides interfaces to retrieve structures off an in memory storage of the
    ///     ISdmxObjects.
    ///     <p />
    ///     This class is able to updated its cache as if it were a local storage with the interface methods provided by the
    ///     StructurePersistenceManager.
    /// </summary>
    public class InMemoryRetrievalManager : BaseSdmxObjectRetrievalManager, IStructurePersistenceManager
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(InMemoryRetrievalManager));

        /// <summary>
        /// The _agency scheme extractor
        /// </summary>
        private readonly ResultExtractor<IAgencyScheme> _agencySchemeExtractor = new ResultExtractor<IAgencyScheme>();

        /// <summary>
        /// The _attachment constraint extractor
        /// </summary>
        private readonly ResultExtractor<IAttachmentConstraintObject> _attachmentConstraintExtractor =
            new ResultExtractor<IAttachmentConstraintObject>(new MaintainableUtil<IAttachmentConstraintObject>());

        /// <summary>
        /// The _categorisation extractor
        /// </summary>
        private readonly ResultExtractor<ICategorisationObject> _categorisationExtractor =
            new ResultExtractor<ICategorisationObject>();

        /// <summary>
        /// The _category scheme extractor
        /// </summary>
        private readonly ResultExtractor<ICategorySchemeObject> _categorySchemeExtractor =
            new ResultExtractor<ICategorySchemeObject>(new MaintainableUtil<ICategorySchemeObject>());

        /// <summary>
        /// The _codelist extractor
        /// </summary>
        private readonly ResultExtractor<ICodelistObject> _codelistExtractor =
            new ResultExtractor<ICodelistObject>(new MaintainableUtil<ICodelistObject>());

        /// <summary>
        /// The _concept scheme extractor
        /// </summary>
        private readonly ResultExtractor<IConceptSchemeObject> _conceptSchemeExtractor =
            new ResultExtractor<IConceptSchemeObject>(new MaintainableUtil<IConceptSchemeObject>());

        /// <summary>
        /// The _content constraint extractor
        /// </summary>
        private readonly ResultExtractor<IContentConstraintObject> _contentConstraintExtractor =
            new ResultExtractor<IContentConstraintObject>(new MaintainableUtil<IContentConstraintObject>());

        /// <summary>
        /// The _data consumer scheme extractor
        /// </summary>
        private readonly ResultExtractor<IDataConsumerScheme> _dataConsumerSchemeExtractor =
            new ResultExtractor<IDataConsumerScheme>();

        /// <summary>
        /// The _dataflow extractor
        /// </summary>
        private readonly ResultExtractor<IDataflowObject> _dataflowExtractor =
            new ResultExtractor<IDataflowObject>(new MaintainableUtil<IDataflowObject>());

        /// <summary>
        /// The _data provider scheme extractor
        /// </summary>
        private readonly ResultExtractor<IDataProviderScheme> _dataProviderSchemeExtractor =
            new ResultExtractor<IDataProviderScheme>();

        /// <summary>
        /// The _data structure extractor
        /// </summary>
        private readonly ResultExtractor<IDataStructureObject> _dataStructureExtractor =
            new ResultExtractor<IDataStructureObject>(new MaintainableUtil<IDataStructureObject>());

        /// <summary>
        /// The _hierarchical codelist extractor
        /// </summary>
        private readonly ResultExtractor<IHierarchicalCodelistObject> _hierarchicalCodelistExtractor =
            new ResultExtractor<IHierarchicalCodelistObject>(new MaintainableUtil<IHierarchicalCodelistObject>());

        /// <summary>
        /// The _metadata flow extractor
        /// </summary>
        private readonly ResultExtractor<IMetadataFlow> _metadataFlowExtractor =
            new ResultExtractor<IMetadataFlow>(new MaintainableUtil<IMetadataFlow>());

        /// <summary>
        /// The _metadata structure definition extractor
        /// </summary>
        private readonly ResultExtractor<IMetadataStructureDefinitionObject> _metadataStructureDefinitionExtractor =
            new ResultExtractor<IMetadataStructureDefinitionObject>(
                new MaintainableUtil<IMetadataStructureDefinitionObject>());

        /// <summary>
        /// The _organisation unit scheme extractor
        /// </summary>
        private readonly ResultExtractor<IOrganisationUnitSchemeObject> _organisationUnitSchemeExtractor =
            new ResultExtractor<IOrganisationUnitSchemeObject>(new MaintainableUtil<IOrganisationUnitSchemeObject>());

        /// <summary>
        /// The _process bean extractor
        /// </summary>
        private readonly ResultExtractor<IProcessObject> _processBeanExtractor =
            new ResultExtractor<IProcessObject>(new MaintainableUtil<IProcessObject>());

        /// <summary>
        /// The _process extend bean extractor
        /// </summary>
        private readonly ResultExtractor<IProcessExtObject> _processExtBeanExtractor =
            new ResultExtractor<IProcessExtObject>(new MaintainableUtil<IProcessExtObject>());

        /// <summary>
        /// The _provision agreement extractor
        /// </summary>
        private readonly ResultExtractor<IProvisionAgreementObject> _provisionAgreementExtractor =
            new ResultExtractor<IProvisionAgreementObject>(new MaintainableUtil<IProvisionAgreementObject>());

        /// <summary>
        /// The _reporting taxonomy extractor
        /// </summary>
        private readonly ResultExtractor<IReportingTaxonomyObject> _reportingTaxonomyExtractor =
            new ResultExtractor<IReportingTaxonomyObject>(new MaintainableUtil<IReportingTaxonomyObject>());

        /// <summary>
        ///     The beans.
        /// </summary>
        private readonly ISdmxObjects _sdmxObjects;

        /// <summary>
        /// The _structure set extractor
        /// </summary>
        private readonly ResultExtractor<IStructureSetObject> _structureSetExtractor =
            new ResultExtractor<IStructureSetObject>(new MaintainableUtil<IStructureSetObject>());

        /// <summary>
        /// The _subscription extractor
        /// </summary>
        private readonly ResultExtractor<ISubscriptionObject> _subscriptionExtractor =
            new ResultExtractor<ISubscriptionObject>(new MaintainableUtil<ISubscriptionObject>());

        /// <summary>
        ///     Initializes a new instance of the <see cref="InMemoryRetrievalManager" /> class.
        ///     Default constructor
        /// </summary>
        public InMemoryRetrievalManager()
        {
            _sdmxObjects = new SdmxObjectsImpl();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="InMemoryRetrievalManager" /> class.
        ///     Create an in memory retrieval manager using a URI as a seed, the URI may reference a file (local or external on the
        ///     web) or be a SDMX REST query
        /// </summary>
        /// <param name="seed">
        ///     The <see cref="IReadableDataLocation" /> which points to structural metadata.
        /// </param>
        /// <param name="structureParsingManager">
        ///     The structure Parsing Manager.
        /// </param>
        /// <param name="crossReferenceRetrievalManager">
        ///     The cross Reference Retrieval Manager.
        /// </param>
        /// <exception cref="SdmxSyntaxException">
        ///     - If the structure message is syntactically invalid
        /// </exception>
        /// <exception cref="CrossReferenceException">
        ///     - If the structure document references structures that can not be resolved
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     - If the structure message is syntactically correct, but the content is illegal
        /// </exception>
        public InMemoryRetrievalManager(
            IReadableDataLocation seed, 
            IStructureParsingManager structureParsingManager, 
            ICrossReferencedRetrievalManager crossReferenceRetrievalManager)
            : this()
        {
            if (crossReferenceRetrievalManager != null)
            {
                CrossReferenceRetrievalManager = crossReferenceRetrievalManager;
            }

            if (seed != null)
            {
                if (structureParsingManager != null)
                {
                    _sdmxObjects = structureParsingManager.ParseStructures(seed).GetStructureObjects(false);
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="InMemoryRetrievalManager" /> class.
        /// </summary>
        /// <param name="objects">
        ///     The beans 0.
        /// </param>
        /// <param name="crossReferenceRetrievalManager">
        ///     The cross Reference Retrieval Manager.
        /// </param>
        public InMemoryRetrievalManager(
            ISdmxObjects objects, 
            ICrossReferencedRetrievalManager crossReferenceRetrievalManager)
        {
            _agencySchemeExtractor = new ResultExtractor<IAgencyScheme>();
            _sdmxObjects = objects ?? new SdmxObjectsImpl();

            if (crossReferenceRetrievalManager != null)
            {
                CrossReferenceRetrievalManager = crossReferenceRetrievalManager;
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="InMemoryRetrievalManager" /> class.
        /// </summary>
        /// <param name="objects">
        ///     The beans 0.
        /// </param>
        public InMemoryRetrievalManager(ISdmxObjects objects)
            : this(objects, null)
        {
        }

        /// <summary>
        ///     Deletes the maintainable structures in the supplied objects
        /// </summary>
        /// <param name="maintainable">
        ///     The maintainable.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="maintainable"/> is <see langword="null" />.</exception>
        public void DeleteStructure(IMaintainableObject maintainable)
        {
            if (maintainable == null)
            {
                throw new ArgumentNullException("maintainable");
            }

            _log.DebugFormat("deleteStructure:{0}", maintainable.Urn);
            _sdmxObjects.RemoveMaintainable(maintainable);
        }

        /// <summary>
        ///     The delete structures.
        /// </summary>
        /// <param name="beans0">
        ///     The beans 0.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="beans0"/> is <see langword="null" />.</exception>
        public virtual void DeleteStructures(ISdmxObjects beans0)
        {
            if (beans0 == null)
            {
                throw new ArgumentNullException("beans0");
            }

            _log.DebugFormat("deleteStructure:{0}", beans0);

            foreach (IMaintainableObject currentMaint in beans0.GetAllMaintainables())
            {
                _sdmxObjects.RemoveMaintainable(currentMaint);
            }
        }

        /// <summary>
        ///     The get agency scheme bean.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IAgencyScheme" />.
        /// </returns>
        public virtual IAgencyScheme GetAgencySchemeObject(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IAgencyScheme>.ResolveReference(_sdmxObjects.AgenciesSchemes, xref);
            return (IAgencyScheme)maint;
        }

        /// <summary>
        ///     Returns a single agency scheme , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IAgencyScheme" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual IAgencyScheme GetAgencySchemeObject(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IAgencyScheme>.ResolveReference(_sdmxObjects.AgenciesSchemes, xref));
                return (IAgencyScheme)maint;
            }

            return GetAgencySchemeObject(xref);
        }

        /// <summary>
        ///     The get agency scheme beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{IAgencyScheme}" />.
        /// </returns>
        public virtual ISet<IAgencyScheme> GetAgencySchemeObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetAgenciesSchemes(xref);
        }

        /// <summary>
        ///     Returns AgencySchemeObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all AgencySchemeObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IAgencyScheme> GetAgencySchemeObjects(IMaintainableRefObject xref, bool returnStub)
        {
            return _agencySchemeExtractor.FilterResults(
                _sdmxObjects.GetAgenciesSchemes(xref), 
                false, 
                returnStub);
        }

        /// <summary>
        ///     The get attachment constraint.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IAttachmentConstraintObject" />.
        /// </returns>
        public virtual IAttachmentConstraintObject GetAttachmentConstraint(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IAttachmentConstraintObject>.ResolveReference(
                    _sdmxObjects.AttachmentConstraints, 
                    xref);
            return (IAttachmentConstraintObject)maint;
        }

        /// <summary>
        ///     Returns a single attachment constraint, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IAttachmentConstraintObject" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual IAttachmentConstraintObject GetAttachmentConstraint(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IAttachmentConstraintObject>.ResolveReference(
                            _sdmxObjects.AttachmentConstraints, 
                            xref));
                return (IAttachmentConstraintObject)maint;
            }

            return GetAttachmentConstraint(xref);
        }

        /// <summary>
        ///     The get attachment constraints.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{IAttachmentConstraintObject}" />.
        /// </returns>
        public virtual ISet<IAttachmentConstraintObject> GetAttachmentConstraints(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetAttachmentConstraints(xref);
        }

        /// <summary>
        ///     Returns AttachmentConstraintBeans that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IAttachmentConstraintObject> GetAttachmentConstraints(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _attachmentConstraintExtractor.FilterResults(
                _sdmxObjects.GetAttachmentConstraints(xref), 
                returnLatest, 
                returnStub);
        }

        /// <summary>
        ///     The get categorisation.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ICategorisationObject" />.
        /// </returns>
        public virtual ICategorisationObject GetCategorisation(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<ICategorisationObject>.ResolveReference(_sdmxObjects.Categorisations, xref);
            return (ICategorisationObject)maint;
        }

        /// <summary>
        ///     Returns a single Categorisation, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="ICategorisationObject" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual ICategorisationObject GetCategorisation(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<ICategorisationObject>.ResolveReference(
                            _sdmxObjects.Categorisations, 
                            xref));
                return (ICategorisationObject)maint;
            }

            return GetCategorisation(xref);
        }

        /// <summary>
        ///     The get categorisation beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<ICategorisationObject> GetCategorisationObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetCategorisations(xref);
        }

        /// <summary>
        ///     Returns CategorisationObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<ICategorisationObject> GetCategorisationObjects(
            IMaintainableRefObject xref, 
            bool returnStub)
        {
            return _categorisationExtractor.FilterResults(
                _sdmxObjects.GetCategorisations(xref), 
                false, 
                returnStub);
        }

        /// <summary>
        ///     The get category scheme.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ICategorySchemeObject" />.
        /// </returns>
        public virtual ICategorySchemeObject GetCategoryScheme(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<ICategorySchemeObject>.ResolveReference(_sdmxObjects.CategorySchemes, xref);
            return (ICategorySchemeObject)maint;
        }

        /// <summary>
        ///     Returns a single CategoryScheme , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="ICategorySchemeObject" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual ICategorySchemeObject GetCategoryScheme(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<ICategorySchemeObject>.ResolveReference(
                            _sdmxObjects.CategorySchemes, 
                            xref));
                return (ICategorySchemeObject)maint;
            }

            return GetCategoryScheme(xref);
        }

        /// <summary>
        ///     The get category scheme beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<ICategorySchemeObject> GetCategorySchemeObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetCategorySchemes(xref);
        }

        /// <summary>
        ///     Returns CategorySchemeObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CategorySchemeObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<ICategorySchemeObject> GetCategorySchemeObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _categorySchemeExtractor.FilterResults(
                _sdmxObjects.GetCategorySchemes(xref), 
                returnLatest, 
                returnStub);
        }

        /// <summary>
        ///     The get codelist.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ICodelistObject" />.
        /// </returns>
        public virtual ICodelistObject GetCodelist(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<ICodelistObject>.ResolveReference(
                _sdmxObjects.Codelists, 
                xref);
            return (ICodelistObject)maint;
        }

        /// <summary>
        ///     Returns a single CodeList , this expects the reference object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="ICodelistObject" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual ICodelistObject GetCodelist(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<ICodelistObject>.ResolveReference(_sdmxObjects.Codelists, xref));
                return (ICodelistObject)maint;
            }

            return GetCodelist(xref);
        }

        /// <summary>
        ///     The get codelist beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<ICodelistObject> GetCodelistObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetCodelists(xref);
        }

        /// <summary>
        ///     Returns CodelistObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<ICodelistObject> GetCodelistObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _codelistExtractor.FilterResults(_sdmxObjects.GetCodelists(xref), returnLatest, returnStub);
        }

        /// <summary>
        ///     The get concept scheme.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IConceptSchemeObject" />.
        /// </returns>
        public virtual IConceptSchemeObject GetConceptScheme(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IConceptSchemeObject>.ResolveReference(_sdmxObjects.ConceptSchemes, xref);
            return (IConceptSchemeObject)maint;
        }

        /// <summary>
        ///     Returns a single ConceptScheme , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IConceptSchemeObject" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual IConceptSchemeObject GetConceptScheme(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IConceptSchemeObject>.ResolveReference(_sdmxObjects.ConceptSchemes, xref));
                return (IConceptSchemeObject)maint;
            }

            return GetConceptScheme(xref);
        }

        /// <summary>
        ///     The get concept scheme beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IConceptSchemeObject> GetConceptSchemeObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetConceptSchemes(xref);
        }

        /// <summary>
        ///     Returns ConceptSchemeObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ConceptSchemeObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IConceptSchemeObject> GetConceptSchemeObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _conceptSchemeExtractor.FilterResults(
                _sdmxObjects.GetConceptSchemes(xref), 
                returnLatest, 
                returnStub);
        }

        /// <summary>
        ///     The get content constraint.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IContentConstraintObject" />.
        /// </returns>
        public virtual IContentConstraintObject GetContentConstraint(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IContentConstraintObject>.ResolveReference(
                    _sdmxObjects.ContentConstraintObjects, 
                    xref);
            return (IContentConstraintObject)maint;
        }

        /// <summary>
        ///     Returns a single content constraint, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IContentConstraintObject" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual IContentConstraintObject GetContentConstraint(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IContentConstraintObject>.ResolveReference(
                            _sdmxObjects.ContentConstraintObjects, 
                            xref));
                return (IContentConstraintObject)maint;
            }

            return GetContentConstraint(xref);
        }

        /// <summary>
        ///     The get content constraints.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IContentConstraintObject> GetContentConstraints(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetContentConstraintObjects(xref);
        }

        /// <summary>
        ///     Returns ContentConstraintObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all CodelistObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IContentConstraintObject> GetContentConstraints(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _contentConstraintExtractor.FilterResults(
                _sdmxObjects.GetContentConstraintObjects(xref), 
                returnLatest, 
                returnStub);
        }

        /// <summary>
        ///     The get data consumer scheme bean.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IDataConsumerScheme" />.
        /// </returns>
        public virtual IDataConsumerScheme GetDataConsumerSchemeObject(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IDataConsumerScheme>.ResolveReference(_sdmxObjects.DataConsumerSchemes, xref);
            return (IDataConsumerScheme)maint;
        }

        /// <summary>
        ///     Returns a single data consumer scheme , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IDataConsumerScheme" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual IDataConsumerScheme GetDataConsumerSchemeObject(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IDataConsumerScheme>.ResolveReference(
                            _sdmxObjects.DataConsumerSchemes, 
                            xref));
                return (IDataConsumerScheme)maint;
            }

            return GetDataConsumerSchemeObject(xref);
        }

        /// <summary>
        ///     The get data consumer scheme beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IDataConsumerScheme> GetDataConsumerSchemeObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetDataConsumerSchemes(xref);
        }

        /// <summary>
        ///     Returns DataConsumerSchemeObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all DataConsumerSchemeObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IDataConsumerScheme> GetDataConsumerSchemeObjects(
            IMaintainableRefObject xref, 
            bool returnStub)
        {
            return _dataConsumerSchemeExtractor.FilterResults(
                _sdmxObjects.GetDataConsumerSchemes(xref), 
                false, 
                returnStub);
        }

        /// <summary>
        ///     The get dataflow.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IDataflowObject" />.
        /// </returns>
        public virtual IDataflowObject GetDataflow(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IDataflowObject>.ResolveReference(
                _sdmxObjects.Dataflows, 
                xref);
            return (IDataflowObject)maint;
        }

        /// <summary>
        ///     Returns a single Dataflow , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IDataflowObject" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual IDataflowObject GetDataflow(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IDataflowObject>.ResolveReference(_sdmxObjects.Dataflows, xref));
                return (IDataflowObject)maint;
            }

            return GetDataflow(xref);
        }

        /// <summary>
        ///     The get dataflow beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IDataflowObject> GetDataflowObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetDataflows(xref);
        }

        /// <summary>
        /// Returns DataflowObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all DataflowObjects
        /// </summary>
        /// <param name="xref">The reference object defining the search parameters, can be empty or null</param>
        /// <param name="returnLatest">If true then the latest versions of the structures that match the query will be returned.  If version information
        /// is supplied
        /// then it will be ignored</param>
        /// <param name="returnStub">If true then a stub object will be returned</param>
        /// <returns>
        /// Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IDataflowObject> GetDataflowObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _dataflowExtractor.FilterResults(_sdmxObjects.GetDataflows(xref), returnLatest, returnStub);
        }

        /// <summary>
        /// Returns DataflowObjects that match the parameters in the ref object.  If the ref object is null or
        /// has no attributes set, then this will be interpreted as a search for all DataflowObjects
        /// </summary>
        /// <param name="xref">The reference object defining the search parameters, can be empty or null</param>
        /// <param name="metadata">The query metadata</param>
        /// <returns>Set of sdmxObjects that match the search criteria</returns>
        public override ISet<IDataflowObject> GetDataflowObjects(
           IMaintainableRefObject xref, IObjectQueryMetadata metadata)
        {
            return _dataflowExtractor.FilterResults(_sdmxObjects.GetDataflows(xref), metadata.IsReturnLatest, metadata.IsReturnStub);
        }

        /// <summary>
        ///     The get data provider scheme bean.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IDataProviderScheme" />.
        /// </returns>
        public virtual IDataProviderScheme GetDataProviderSchemeObject(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IDataProviderScheme>.ResolveReference(_sdmxObjects.DataProviderSchemes, xref);
            return (IDataProviderScheme)maint;
        }

        /// <summary>
        ///     Returns a single data provider scheme , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IDataProviderScheme" /> .
        /// </returns>
        public virtual IDataProviderScheme GetDataProviderSchemeObject(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IDataProviderScheme>.ResolveReference(
                            _sdmxObjects.DataProviderSchemes, 
                            xref));
                return (IDataProviderScheme)maint;
            }

            return GetDataProviderSchemeObject(xref);
        }

        /// <summary>
        ///     The get data provider scheme beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IDataProviderScheme> GetDataProviderSchemeObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetDataProviderSchemes(xref);
        }

        /// <summary>
        ///     Returns DataProviderSchemeObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all DataProviderSchemeObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IDataProviderScheme> GetDataProviderSchemeObjects(
            IMaintainableRefObject xref, 
            bool returnStub)
        {
            return _dataProviderSchemeExtractor.FilterResults(
                _sdmxObjects.GetDataProviderSchemes(xref), 
                false, 
                returnStub);
        }

        /// <summary>
        ///     The get data structure.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IDataStructureObject" />.
        /// </returns>
        public virtual IDataStructureObject GetDataStructure(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IDataStructureObject>.ResolveReference(_sdmxObjects.DataStructures, xref);
            return (IDataStructureObject)maint;
        }

        /// <summary>
        ///     Returns a single DataStructure.
        ///     This expects the ref object to contain all the attributes required to uniquely identify the object.
        ///     If version information is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IDataStructureObject" /> .
        /// </returns>
        public virtual IDataStructureObject GetDataStructure(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IDataStructureObject>.ResolveReference(_sdmxObjects.DataStructures, xref));
                return (IDataStructureObject)maint;
            }

            return GetDataStructure(xref);
        }

        /// <summary>
        ///     The get data structure beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IDataStructureObject> GetDataStructureObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetDataStructures(xref);
        }

        /// <summary>
        ///     Returns DataStructureObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all DataStructureObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IDataStructureObject> GetDataStructureObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _dataStructureExtractor.FilterResults(
                _sdmxObjects.GetDataStructures(xref), 
                returnLatest, 
                returnStub);
        }

        /// <summary>
        ///     The get hierarchic code list.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IHierarchicalCodelistObject" />.
        /// </returns>
        public virtual IHierarchicalCodelistObject GetHierarchicCodeList(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IHierarchicalCodelistObject>.ResolveReference(
                    _sdmxObjects.HierarchicalCodelists, 
                    xref);
            return (IHierarchicalCodelistObject)maint;
        }

        /// <summary>
        ///     Returns a single HierarchicCodeList , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IHierarchicalCodelistObject" /> .
        /// </returns>
        public virtual IHierarchicalCodelistObject GetHierarchicCodeList(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IHierarchicalCodelistObject>.ResolveReference(
                            _sdmxObjects.HierarchicalCodelists, 
                            xref));
                return (IHierarchicalCodelistObject)maint;
            }

            return GetHierarchicCodeList(xref);
        }

        /// <summary>
        ///     The get hierarchic code list beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IHierarchicalCodelistObject> GetHierarchicCodeListObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetHierarchicalCodelists(xref);
        }

        /// <summary>
        ///     Returns HierarchicalCodelistObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all HierarchicalCodelistObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IHierarchicalCodelistObject> GetHierarchicCodeListObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _hierarchicalCodelistExtractor.FilterResults(
                _sdmxObjects.GetHierarchicalCodelists(xref), 
                returnLatest, 
                returnStub);
        }

        /// <summary>
        ///     The get metadataflow.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IMetadataFlow" />.
        /// </returns>
        public virtual IMetadataFlow GetMetadataflow(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IMetadataFlow>.ResolveReference(
                _sdmxObjects.Metadataflows, 
                xref);
            return (IMetadataFlow)maint;
        }

        /// <summary>
        ///     Returns a single Metadataflow , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IMetadataFlow" /> .
        /// </returns>
        public virtual IMetadataFlow GetMetadataflow(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IMetadataFlow>.ResolveReference(_sdmxObjects.Metadataflows, xref));
                return (IMetadataFlow)maint;
            }

            return GetMetadataflow(xref);
        }

        /// <summary>
        ///     The get metadataflow beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IMetadataFlow> GetMetadataflowObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetMetadataflows(xref);
        }

        /// <summary>
        ///     Returns MetadataFlowObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all MetadataFlowObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IMetadataFlow> GetMetadataflowObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _metadataFlowExtractor.FilterResults(
                _sdmxObjects.GetMetadataflows(xref), 
                returnLatest, 
                returnStub);
        }

        /// <summary>
        ///     The get metadata structure.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IMetadataStructureDefinitionObject" />.
        /// </returns>
        public virtual IMetadataStructureDefinitionObject GetMetadataStructure(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IMetadataStructureDefinitionObject>.ResolveReference(
                    _sdmxObjects.MetadataStructures, 
                    xref);
            return (IMetadataStructureDefinitionObject)maint;
        }

        /// <summary>
        ///     Returns a single MetadataStructure , this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IMetadataStructureDefinitionObject" /> .
        /// </returns>
        public virtual IMetadataStructureDefinitionObject GetMetadataStructure(
            IMaintainableRefObject xref, 
            bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IMetadataStructureDefinitionObject>.ResolveReference(
                            _sdmxObjects.MetadataStructures, 
                            xref));
                return (IMetadataStructureDefinitionObject)maint;
            }

            return GetMetadataStructure(xref);
        }

        /// <summary>
        ///     The get metadata structure beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IMetadataStructureDefinitionObject> GetMetadataStructureObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetMetadataStructures(xref);
        }

        /// <summary>
        ///     Returns MetadataStructureObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all MetadataStructureObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IMetadataStructureDefinitionObject> GetMetadataStructureObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return
                _metadataStructureDefinitionExtractor.FilterResults(
                    _sdmxObjects.GetMetadataStructures(xref), 
                    returnLatest, 
                    returnStub);
        }

        /// <summary>
        ///     Returns a copy of the underlying beans for this retrieval Manager
        /// </summary>
        /// <returns>
        ///     The <see cref="ISdmxObjects" />.
        /// </returns>
        public ISdmxObjects GetObjects()
        {
            return new SdmxObjectsImpl(_sdmxObjects);
        }

        /// <summary>
        ///     The get organisation unit scheme.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IOrganisationUnitSchemeObject" />.
        /// </returns>
        public virtual IOrganisationUnitSchemeObject GetOrganisationUnitScheme(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IOrganisationUnitSchemeObject>.ResolveReference(
                    _sdmxObjects.OrganisationUnitSchemes, 
                    xref);
            return (IOrganisationUnitSchemeObject)maint;
        }

        /// <summary>
        ///     Returns a single organisation unit scheme, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IOrganisationUnitSchemeObject" /> .
        /// </returns>
        public virtual IOrganisationUnitSchemeObject GetOrganisationUnitScheme(
            IMaintainableRefObject xref, 
            bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IOrganisationUnitSchemeObject>.ResolveReference(
                            _sdmxObjects.OrganisationUnitSchemes, 
                            xref));
                return (IOrganisationUnitSchemeObject)maint;
            }

            return GetOrganisationUnitScheme(xref);
        }

        /// <summary>
        ///     The get organisation unit scheme beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IOrganisationUnitSchemeObject> GetOrganisationUnitSchemeObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetOrganisationUnitSchemes(xref);
        }

        /// <summary>
        ///     Returns OrganisationUnitSchemeObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all OrganisationUnitSchemeObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IOrganisationUnitSchemeObject> GetOrganisationUnitSchemeObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return
                _organisationUnitSchemeExtractor.FilterResults(
                    _sdmxObjects.GetOrganisationUnitSchemes(xref), 
                    returnLatest, 
                    returnStub);
        }

        /// <summary>
        ///     The get process bean.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IProcessObject" />.
        /// </returns>
        public virtual IProcessObject GetProcessObject(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IProcessObject>.ResolveReference(
                _sdmxObjects.Processes, 
                xref);
            return (IProcessObject)maint;
        }

        /// <summary>
        ///     The get process bean.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IProcessExtObject" />.
        /// </returns>
        public virtual IProcessExtObject GetProcessExtObject(IMaintainableRefObject xref)
        {
            IMaintainableObject maint = MaintainableUtil<IProcessExtObject>.ResolveReference(
                this._sdmxObjects.ProcessesExt,
                xref);
            return (IProcessExtObject)maint;
        }

        /// <summary>
        ///     Returns a process bean, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IProcessObject" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual IProcessObject GetProcessObject(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IProcessObject>.ResolveReference(_sdmxObjects.Processes, xref));
                return (IProcessObject)maint;
            }

            return GetProcessObject(xref);
        }

        /// <summary>
        ///     Returns a process extend bean, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IProcessObject" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual IProcessExtObject GetProcessExtObject(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    this.ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IProcessExtObject>.ResolveReference(this._sdmxObjects.ProcessesExt, xref));
                return (IProcessExtObject)maint;
            }

            return this.GetProcessExtObject(xref);
        }

        /// <summary>
        ///     The get process beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IProcessObject> GetProcessObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetProcesses(xref);
        }

        /// <summary>
        ///     The get process extend beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IProcessExtObject> GetProcessExtObjects(IMaintainableRefObject xref)
        {
            return this._sdmxObjects.GetProcessesExt(xref);
        }

        /// <summary>
        ///     Returns ProcessObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ProcessObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IProcessObject> GetProcessObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _processBeanExtractor.FilterResults(
                _sdmxObjects.GetProcesses(xref), 
                returnLatest, 
                returnStub);
        }

        /// <summary>
        ///     Returns ProcessExtObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ProcessExtObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IProcessExtObject> GetProcessExtObjects(
            IMaintainableRefObject xref,
            bool returnLatest,
            bool returnStub)
        {
            return this._processExtBeanExtractor.FilterResults(
                this._sdmxObjects.GetProcessesExt(xref),
                returnLatest,
                returnStub);
        }

        /// <summary>
        ///     The get provision agreement bean.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IProvisionAgreementObject" />.
        /// </returns>
        public virtual IProvisionAgreementObject GetProvisionAgreementObject(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IProvisionAgreementObject>.ResolveReference(
                    _sdmxObjects.ProvisionAgreements, 
                    xref);
            return (IProvisionAgreementObject)maint;
        }

        /// <summary>
        ///     Returns a provision agreement bean, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IProvisionAgreementObject" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual IProvisionAgreementObject GetProvisionAgreementObject(
            IMaintainableRefObject xref, 
            bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IProvisionAgreementObject>.ResolveReference(
                            _sdmxObjects.ProvisionAgreements, 
                            xref));
                return (IProvisionAgreementObject)maint;
            }

            return GetProvisionAgreementObject(xref);
        }

        /// <summary>
        ///     The get provision agreement beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IProvisionAgreementObject> GetProvisionAgreementObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetProvisionAgreements(xref);
        }

        /// <summary>
        ///     Returns ProvisionAgreementObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ProvisionAgreementObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IProvisionAgreementObject> GetProvisionAgreementObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _provisionAgreementExtractor.FilterResults(
                _sdmxObjects.GetProvisionAgreements(xref), 
                returnLatest, 
                returnStub);
        }

        /// <summary>
        ///     The get reporting taxonomy.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IReportingTaxonomyObject" />.
        /// </returns>
        public virtual IReportingTaxonomyObject GetReportingTaxonomy(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IReportingTaxonomyObject>.ResolveReference(_sdmxObjects.ReportingTaxonomys, xref);
            return (IReportingTaxonomyObject)maint;
        }

        /// <summary>
        ///     Returns a reporting taxonomy bean, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IReportingTaxonomyObject" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual IReportingTaxonomyObject GetReportingTaxonomy(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IReportingTaxonomyObject>.ResolveReference(
                            _sdmxObjects.ReportingTaxonomys, 
                            xref));
                return (IReportingTaxonomyObject)maint;
            }

            return GetReportingTaxonomy(xref);
        }

        /// <summary>
        ///     The get reporting taxonomy beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IReportingTaxonomyObject> GetReportingTaxonomyObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetReportingTaxonomys(xref);
        }

        /// <summary>
        ///     Returns ReportingTaxonomyObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all ReportingTaxonomyObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IReportingTaxonomyObject> GetReportingTaxonomyObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _reportingTaxonomyExtractor.FilterResults(
                _sdmxObjects.GetReportingTaxonomys(xref), 
                returnLatest, 
                returnStub);
        }

        /// <summary>
        ///     The get structure set.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="IStructureSetObject" />.
        /// </returns>
        public virtual IStructureSetObject GetStructureSet(IMaintainableRefObject xref)
        {
            IMaintainableObject maint =
                MaintainableUtil<IStructureSetObject>.ResolveReference(_sdmxObjects.StructureSets, xref);
            return (IStructureSetObject)maint;
        }

        /// <summary>
        ///     Returns a structure set bean, this expects the ref object to contain
        ///     all the attributes required to uniquely identify the object.  If version information
        ///     is missing then the latest version is assumed.
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, this is expected to uniquely identify one object
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     The <see cref="IStructureSetObject" /> .
        /// </returns>
        /// <exception cref="NotImplementedException">
        ///     Not implemented.
        /// </exception>
        public virtual IStructureSetObject GetStructureSet(IMaintainableRefObject xref, bool returnStub)
        {
            if (returnStub)
            {
                IMaintainableObject maint =
                    ServiceRetrievalManager.CreateStub(
                        MaintainableUtil<IStructureSetObject>.ResolveReference(_sdmxObjects.StructureSets, xref));
                return (IStructureSetObject)maint;
            }

            return GetStructureSet(xref);
        }

        /// <summary>
        ///     The get structure set beans.
        /// </summary>
        /// <param name="xref">
        ///     The maintainable reference..
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" />.
        /// </returns>
        public virtual ISet<IStructureSetObject> GetStructureSetObjects(IMaintainableRefObject xref)
        {
            return _sdmxObjects.GetStructureSets(xref);
        }

        /// <summary>
        ///     Returns StructureSetObjects that match the parameters in the ref object.  If the ref object is null or
        ///     has no attributes set, then this will be interpreted as a search for all StructureSetObjects
        /// </summary>
        /// <param name="xref">
        ///     The reference object defining the search parameters, can be empty or null
        /// </param>
        /// <param name="returnLatest">
        ///     If true then the latest versions of the structures that match the query will be returned.  If version information
        ///     is supplied
        ///     then it will be ignored
        /// </param>
        /// <param name="returnStub">
        ///     If true then a stub object will be returned
        /// </param>
        /// <returns>
        ///     Set of sdmxObjects that match the search criteria
        /// </returns>
        public override ISet<IStructureSetObject> GetStructureSetObjects(
            IMaintainableRefObject xref, 
            bool returnLatest, 
            bool returnStub)
        {
            return _structureSetExtractor.FilterResults(
                _sdmxObjects.GetStructureSets(xref), 
                returnLatest, 
                returnStub);
        }

        /// <summary>
        /// Gets the subscription objects.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference..</param>
        /// <param name="returnLatest">if set to <c>true</c> [return latest].</param>
        /// <param name="returnStub">if set to <c>true</c> [return stub].</param>
        /// <returns>The <see cref="ISet{ISubscriptionObject}" />.</returns>
        public override ISet<ISubscriptionObject> GetSubscriptionObjects(
            IMaintainableRefObject maintainableRef, 
            bool returnLatest, 
            bool returnStub)
        {
            return _subscriptionExtractor.FilterResults(_sdmxObjects.GetSubscriptions(maintainableRef), returnLatest, returnStub);
        }

        /// <summary>
        ///     Saves the maintainable
        /// </summary>
        /// <param name="maintainable">
        ///     The maintainable.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="maintainable"/> is <see langword="null" />.</exception>
        public void SaveStructure(IMaintainableObject maintainable)
        {
            if (maintainable == null)
            {
                throw new ArgumentNullException("maintainable");
            }

            _log.DebugFormat("saveStructure:{0}", maintainable.Urn);
            _sdmxObjects.AddIdentifiable(maintainable);
        }

        /// <summary>
        ///     The save structures.
        /// </summary>
        /// <param name="beans0">
        ///     The beans 0.
        /// </param>
        public virtual void SaveStructures(ISdmxObjects beans0)
        {
            _log.DebugFormat("saveStructure:{0}", beans0);
            _sdmxObjects.Merge(beans0);
        }

        /// <summary>
        ///     If set then will be used to create stubs
        /// </summary>
        /// <param name="serviceRetrievalManager">
        ///     The service retrieval manager
        /// </param>
        public void SetServiceRetrievalManager(IServiceRetrievalManager serviceRetrievalManager)
        {
            ServiceRetrievalManager = serviceRetrievalManager;
        }

        /// <summary>
        ///     The get maintainables.
        /// </summary>
        /// <param name="query">
        ///     The query.
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{IMaintainableObject}" />.
        /// </returns>
        /// <exception cref="SdmxNotImplementedException">
        ///     <paramref name="query" /> is not for a maintainable.
        /// </exception>
        private ISet<IMaintainableObject> GetMaintainables(IStructureReference query)
        {
            if (!query.TargetReference.IsMaintainable)
            {
                throw new SdmxNotImplementedException(
                    ExceptionCode.Unsupported, 
                    query.TargetReference + " is not maintainable");
            }

            IMaintainableRefObject xref = query.MaintainableReference;
            switch (query.TargetReference.EnumType)
            {
                case SdmxStructureEnumType.AgencyScheme:
                    return new HashSet<IMaintainableObject>(GetAgencySchemeObjects(xref));
                case SdmxStructureEnumType.DataConsumerScheme:
                    return new HashSet<IMaintainableObject>(GetDataConsumerSchemeObjects(xref));
                case SdmxStructureEnumType.AttachmentConstraint:
                    return new HashSet<IMaintainableObject>(GetAttachmentConstraints(xref));
                case SdmxStructureEnumType.ContentConstraint:
                    return new HashSet<IMaintainableObject>(GetContentConstraints(xref));
                case SdmxStructureEnumType.DataProviderScheme:
                    return new HashSet<IMaintainableObject>(GetDataProviderSchemeObjects(xref));
                case SdmxStructureEnumType.Categorisation:
                    return new HashSet<IMaintainableObject>(GetCategorisationObjects(xref));
                case SdmxStructureEnumType.CategoryScheme:
                    return new HashSet<IMaintainableObject>(GetCategorySchemeObjects(xref));
                case SdmxStructureEnumType.CodeList:
                    return new HashSet<IMaintainableObject>(GetCodelistObjects(xref));
                case SdmxStructureEnumType.ConceptScheme:
                    return new HashSet<IMaintainableObject>(GetConceptSchemeObjects(xref));
                case SdmxStructureEnumType.Dataflow:
                    return new HashSet<IMaintainableObject>(GetDataflowObjects(xref));
                case SdmxStructureEnumType.HierarchicalCodelist:
                    return new HashSet<IMaintainableObject>(GetHierarchicCodeListObjects(xref));
                case SdmxStructureEnumType.Dsd:
                    return new HashSet<IMaintainableObject>(GetDataStructureObjects(xref));
                case SdmxStructureEnumType.MetadataFlow:
                    return new HashSet<IMaintainableObject>(GetMetadataflowObjects(xref));
                case SdmxStructureEnumType.Msd:
                    return new HashSet<IMaintainableObject>(GetMetadataStructureObjects(xref));
                case SdmxStructureEnumType.OrganisationUnitScheme:
                    return new HashSet<IMaintainableObject>(GetOrganisationUnitSchemeObjects(xref));
                case SdmxStructureEnumType.Process:
                    return new HashSet<IMaintainableObject>(GetProcessObjects(xref));
                case SdmxStructureEnumType.ProcessExt:
                    return new HashSet<IMaintainableObject>(this.GetProcessExtObjects(xref));
                case SdmxStructureEnumType.ReportingTaxonomy:
                    return new HashSet<IMaintainableObject>(GetReportingTaxonomyObjects(xref));
                case SdmxStructureEnumType.StructureSet:
                    return new HashSet<IMaintainableObject>(GetStructureSetObjects(xref));
                case SdmxStructureEnumType.ProvisionAgreement:
                    return new HashSet<IMaintainableObject>(GetProvisionAgreementObjects(xref));
                default:
                    throw new SdmxNotImplementedException(ExceptionCode.Unsupported, query.TargetReference);
            }
        }

        /// <summary>
        ///     The resolve references.
        /// </summary>
        /// <param name="beans0">
        ///     The beans 0.
        /// </param>
        private void ResolveReferences(ISdmxObjects beans0)
        {
            if (CrossReferenceRetrievalManager != null)
            {
                _log.Debug("resolve references for beans use crossRefControl");

                int numberBeansCurrent = -1;

                ISdmxObjects allBeans = beans0;
                ISdmxObjects referencesToResolve = beans0;
                ISdmxObjects newReferencesToResolve = new SdmxObjectsImpl();

                int numberBeansLast;
                do
                {
                    numberBeansLast = numberBeansCurrent;

                    ISet<string> agencyReferences = new HashSet<string>(StringComparer.Ordinal);

                    foreach (IMaintainableObject maint in referencesToResolve.GetAllMaintainables())
                    {
                        agencyReferences.Add(maint.AgencyId);
                        newReferencesToResolve.AddIdentifiables(
                            CrossReferenceRetrievalManager.GetCrossReferencedStructures(maint, false));

                        foreach (IIdentifiableObject ident in maint.IdentifiableComposites)
                        {
                            newReferencesToResolve.AddIdentifiables(
                                CrossReferenceRetrievalManager.GetCrossReferencedStructures(ident, false));
                        }
                    }

                    foreach (string currentRef in agencyReferences)
                    {
                        foreach (IAgency acy in _sdmxObjects.Agencies)
                        {
                            if (acy.FullId.Equals(currentRef))
                            {
                                newReferencesToResolve.AddIdentifiable(acy);
                                break;
                            }
                        }
                    }

                    allBeans.Merge(newReferencesToResolve);
                    referencesToResolve = newReferencesToResolve;
                    numberBeansCurrent = allBeans.GetAllMaintainables().Count;
                }
                while (numberBeansCurrent != numberBeansLast);
            }
            else
            {
                _log.Debug("resolve references for beans create new cross reference resolver engine");
                ICrossReferenceResolverEngine resolver = new CrossReferenceResolverEngineCore();
                IDictionary<IIdentifiableObject, ISet<IIdentifiableObject>> crossReferenceMap =
                    resolver.ResolveReferences(beans0, false, 0, this);

                foreach (var keyValuePair in crossReferenceMap)
                {
                    beans0.AddIdentifiable(keyValuePair.Key);

                    foreach (IIdentifiableObject valueren in keyValuePair.Value)
                    {
                        beans0.AddIdentifiable(valueren);
                    }
                }
            }

            _log.Debug("resolve references complete");
        }

        /// <summary>
        /// ResultExtractor class
        /// </summary>
        /// <typeparam name="T">The maintainable object</typeparam>
        private class ResultExtractor<T>
            where T : IMaintainableObject
        {
            /// <summary>
            /// The _maintainable utility
            /// </summary>
            private readonly MaintainableUtil<T> _maintainableUtil;

            /// <summary>
            ///     The service retrieval manager
            /// </summary>
            private IServiceRetrievalManager _serviceRetrievalManager;

            /// <summary>
            ///     Initializes a new instance of the <see cref="ResultExtractor{T}" /> class.
            ///     Default constructor
            /// </summary>
            public ResultExtractor()
            {
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="ResultExtractor{T}" /> class.
            /// </summary>
            /// <param name="maintainableUtil">The maintainable</param>
            public ResultExtractor(MaintainableUtil<T> maintainableUtil)
            {
                _maintainableUtil = maintainableUtil;
            }

            /// <summary>
            ///     Gets or sets the service retrieval manager
            /// </summary>
            //// TODO FIXME
            public IServiceRetrievalManager ServiceRetrieval
            {
                get
                {
                    return _serviceRetrievalManager;
                }

                set
                {
                    _serviceRetrievalManager = value;
                }
            }

            /// <summary>
            /// Filter Results
            /// </summary>
            /// <param name="results">The results set</param>
            /// <param name="returnLatest">If true then the latest versions of the structures that match the query will be returned.  If version information
            /// is supplied
            /// then it will be ignored</param>
            /// <param name="returnStub">If true then a stub object will be returned</param>
            /// <returns>
            /// The set of maintainable objects
            /// </returns>
            public ISet<T> FilterResults(ISet<T> results, bool returnLatest, bool returnStub)
            {
                if (returnLatest && _maintainableUtil != null)
                {
                    results = _maintainableUtil.FilterCollectionGetLatestOfType(results);
                }

                if (returnStub && ServiceRetrieval != null)
                {
                    ISet<T> newSet = new HashSet<T>();
                    foreach (T result in results)
                    {
                        newSet.Add((T)ServiceRetrieval.CreateStub(result));
                    }

                    results = newSet;
                }

                return results;
            }
        }
    }
}