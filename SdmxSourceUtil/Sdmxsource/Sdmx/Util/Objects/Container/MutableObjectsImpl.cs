// -----------------------------------------------------------------------
// <copyright file="MutableObjectsImpl.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtil.
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------


using System;
using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Process;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ProcessExt;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Valuelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;

namespace Org.Sdmxsource.Sdmx.Util.Objects.Container
{
    /// <summary>
    ///     The mutable objects impl.
    /// </summary>
    public class MutableObjectsImpl : IMutableObjects
    {
        /// <summary>
        ///     The _agency scheme.
        /// </summary>
        private readonly HashSet<IAgencySchemeMutableObject> _agencyScheme;

        // FUNC this needs to be implemented    
        // private Set<AttachmentConstraintMutableBean> attachmentConstraint = new HashSet<AttachmentConstraintMutableBean>();

        /// <summary>
        ///     The _categorisations.
        /// </summary>
        private readonly HashSet<ICategorisationMutableObject> _categorisations;

        /// <summary>
        ///     The _category schemes.
        /// </summary>
        private readonly HashSet<ICategorySchemeMutableObject> _categorySchemes;

        /// <summary>
        ///     The _codelists.
        /// </summary>
        private readonly HashSet<ICodelistMutableObject> _codelists;

        /// <summary>
        ///    The _geoGridCodelist
        /// </summary>
        private readonly HashSet<IGeoGridCodelistMutableObject> _geoGridCodelist;

        /// <summary>
        ///   The _geographicCodelist
        /// </summary>
        private readonly HashSet<IGeographicCodelistMutableObject> _geographicCodelist;

        /// <summary>
        ///     The _concept schemes.
        /// </summary>
        private readonly HashSet<IConceptSchemeMutableObject> _conceptSchemes;

        /// <summary>
        ///     The _content constraint.
        /// </summary>
        private readonly HashSet<IContentConstraintMutableObject> _contentConstraint;

        /// <summary>
        ///     The _data consumer scheme.
        /// </summary>
        private readonly HashSet<IDataConsumerSchemeMutableObject> _dataConsumerScheme;

        /// <summary>
        ///     The _dataflows.
        /// </summary>
        private readonly HashSet<IDataflowMutableObject> _dataflows;

        /// <summary>
        ///     The _data provider scheme.
        /// </summary>
        private readonly HashSet<IDataProviderSchemeMutableObject> _dataProviderScheme;

        /// <summary>
        ///     The _data structures.
        /// </summary>
        private readonly HashSet<IDataStructureMutableObject> _dataStructures;

        /// <summary>
        ///     The _hcls.
        /// </summary>
        private readonly HashSet<IHierarchicalCodelistMutableObject> _hcls;

        /// <summary>
        ///     The _metadataflows.
        /// </summary>
        private readonly HashSet<IMetadataFlowMutableObject> _metadataflows;

        /// <summary>
        ///     The _metadata structures.
        /// </summary>
        private readonly HashSet<IMetadataStructureDefinitionMutableObject> _metadataStructures;

        /// <summary>
        ///     The _organisation unit scheme.
        /// </summary>
        private readonly HashSet<IOrganisationUnitSchemeMutableObject> _organisationUnitScheme;

        /// <summary>
        ///     The _processes.
        /// </summary>
        private readonly HashSet<IProcessMutableObject> _processes;

        /// <summary>
        ///     The _processesExt.
        /// </summary>
        private readonly HashSet<IProcessExtMutableObject> _processesExt;

        /// <summary>
        ///     The _provision agreement.
        /// </summary>
        private readonly HashSet<IProvisionAgreementMutableObject> _provisionAgreement;

        /// <summary>
        ///     The _registrations.
        /// </summary>
        private readonly HashSet<IRegistrationMutableObject> _registrations;

        /// <summary>
        ///     The _reporting taxonomy.
        /// </summary>
        private readonly HashSet<IReportingTaxonomyMutableObject> _reportingTaxonomy;

        /// <summary>
        ///     The _structure set.
        /// </summary>
        private readonly HashSet<IStructureSetMutableObject> _structureSet;

        /// <summary>
        ///     The _structureMapV3.
        /// </summary>
        private readonly HashSet<IStructureMapV3Mutable> _structureMapV3;

        /// <summary>
        ///     The _subscriptions.
        /// </summary>
        private readonly HashSet<ISubscriptionMutableObject> _subscriptions;

        /// <summary>
        ///    The _hierarchyV30
        /// </summary>
        private readonly HashSet<IHierarchyMutableObjectV30> _hierarchyV30;

        /// <summary>
        ///    The _hierarchyAssociation
        /// </summary>
        private readonly HashSet<IHierarchyAssociationMutableObject> _hierarchyAssociation;

        /// <summary>
        ///    The _representation map
        /// </summary>
        private readonly HashSet<IRepresentationMapMutableObject> _representationMap;

        /// <summary>
        ///    The _metadata provision agreement
        /// </summary>
        private readonly HashSet<IMetadataProvisionAgreementMutable> _metadataProvisionAgreement;
        
        /// <summary>
        /// Collection of value lists
        /// </summary>
        private readonly HashSet<IValueListMutableObject> _valueLists;

        /// <summary>
        ///   The metada providerSchemes
        /// </summary>
        private readonly HashSet<IMetadataProviderSchemeMutable> _metadataProviderSchemes;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MutableObjectsImpl" /> class.
        /// </summary>
        public MutableObjectsImpl()
        {
            _agencyScheme = new HashSet<IAgencySchemeMutableObject>();
            _dataProviderScheme = new HashSet<IDataProviderSchemeMutableObject>();
            _dataConsumerScheme = new HashSet<IDataConsumerSchemeMutableObject>();
            _organisationUnitScheme = new HashSet<IOrganisationUnitSchemeMutableObject>();
            _categorisations = new HashSet<ICategorisationMutableObject>();
            _categorySchemes = new HashSet<ICategorySchemeMutableObject>();
            _codelists = new HashSet<ICodelistMutableObject>();
            _geoGridCodelist = new HashSet<IGeoGridCodelistMutableObject>();
            _geographicCodelist = new HashSet<IGeographicCodelistMutableObject>();
            _conceptSchemes = new HashSet<IConceptSchemeMutableObject>();
            _contentConstraint = new HashSet<IContentConstraintMutableObject>();
            _dataflows = new HashSet<IDataflowMutableObject>();
            _hcls = new HashSet<IHierarchicalCodelistMutableObject>();
            _dataStructures = new HashSet<IDataStructureMutableObject>();
            _metadataflows = new HashSet<IMetadataFlowMutableObject>();
            _metadataStructures = new HashSet<IMetadataStructureDefinitionMutableObject>();
            _processes = new HashSet<IProcessMutableObject>();
            _processesExt = new HashSet<IProcessExtMutableObject>();
            _structureSet = new HashSet<IStructureSetMutableObject>();
            _structureMapV3 = new HashSet<IStructureMapV3Mutable>();
            _reportingTaxonomy = new HashSet<IReportingTaxonomyMutableObject>();
            _provisionAgreement = new HashSet<IProvisionAgreementMutableObject>();
            _registrations = new HashSet<IRegistrationMutableObject>();
            _subscriptions = new HashSet<ISubscriptionMutableObject>();
            _hierarchyV30 = new HashSet<IHierarchyMutableObjectV30>();
            _hierarchyAssociation = new HashSet<IHierarchyAssociationMutableObject>();
            _representationMap = new HashSet<IRepresentationMapMutableObject>();
            _metadataProvisionAgreement = new HashSet<IMetadataProvisionAgreementMutable>();
            _valueLists = new HashSet<IValueListMutableObject>();
            _metadataProviderSchemes = new HashSet<IMetadataProviderSchemeMutable>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MutableObjectsImpl" /> class.
        /// </summary>
        /// <param name="maintainables">
        ///     The maintainables.
        /// </param>
        public MutableObjectsImpl(IEnumerable<IMaintainableMutableObject> maintainables) : this()
        {
            if (maintainables != null)
            {
                foreach (IMaintainableMutableObject currentMaintainable in maintainables)
                {
                    AddIdentifiable(currentMaintainable);
                }
            }
        }

        /// <summary>
        ///     Gets the agency scheme mutable objects.
        /// </summary>
        public ISet<IAgencySchemeMutableObject> AgencySchemeMutableObjects
        {
            get
            {
                return _agencyScheme;
            }
        }

        /// <summary>
        ///     Gets the all maintainables.
        /// </summary>
        public ISet<IMaintainableMutableObject> AllMaintainables
        {
            get
            {
                var returnSet = new HashSet<IMaintainableMutableObject>();

                returnSet.UnionWith(_agencyScheme);

                // FUNC this needs to be implemented        
                // returnSet.addAll(this.attachmentConstraint);
                returnSet.UnionWith(_dataConsumerScheme);
                returnSet.UnionWith(_dataProviderScheme);
                returnSet.UnionWith(_organisationUnitScheme);
                returnSet.UnionWith(_categorisations);
                returnSet.UnionWith(_categorySchemes);
                returnSet.UnionWith(_codelists);
                returnSet.UnionWith(_geoGridCodelist);
                returnSet.UnionWith(_geographicCodelist);
                returnSet.UnionWith(_conceptSchemes);
                returnSet.UnionWith(_contentConstraint);
                returnSet.UnionWith(_dataflows);
                returnSet.UnionWith(_hcls);
                returnSet.UnionWith(_dataStructures);
                returnSet.UnionWith(_metadataflows);
                returnSet.UnionWith(_metadataStructures);
                returnSet.UnionWith(_processes);
                returnSet.UnionWith(_processesExt);
                returnSet.UnionWith(_structureSet);
                returnSet.UnionWith(_structureMapV3);
                returnSet.UnionWith(_reportingTaxonomy);
                returnSet.UnionWith(_provisionAgreement);
                returnSet.UnionWith(_registrations);
                returnSet.UnionWith(_subscriptions);
                returnSet.UnionWith(_hierarchyAssociation);
                returnSet.UnionWith(_hierarchyV30);
                returnSet.UnionWith(_representationMap);
                returnSet.UnionWith(_metadataProvisionAgreement);
                returnSet.UnionWith(_valueLists);
                returnSet.UnionWith(_metadataProviderSchemes);
                return returnSet;
            }
        }

        /// <summary>
        ///     Gets the categorisations.
        /// </summary>
        public ISet<ICategorisationMutableObject> Categorisations
        {
            get
            {
                return _categorisations;
            }
        }

        /// <summary>
        ///     Gets the category schemes.
        /// </summary>
        public ISet<ICategorySchemeMutableObject> CategorySchemes
        {
            get
            {
                return _categorySchemes;
            }
        }

        /// <summary>
        ///     Gets the codelists.
        /// </summary>
        public ISet<ICodelistMutableObject> Codelists
        {
            get
            {
                return _codelists;
            }
        }

        /// <summary>
        ///     Gets the geoGridcodelists.
        /// </summary>
        public ISet<IGeoGridCodelistMutableObject> GeoGridCodelist
        {
            get
            {
                return _geoGridCodelist;
            }
        }

        /// <summary>
        ///    Gets the geographicCodelists.
        /// </summary>
        public ISet<IGeographicCodelistMutableObject> GeographicCodelist
        {
            get
            {
                return _geographicCodelist;
            }
        }


        /// <summary>
        ///     Gets the concept schemes.
        /// </summary>
        public ISet<IConceptSchemeMutableObject> ConceptSchemes
        {
            get
            {
                return _conceptSchemes;
            }
        }

        /// <summary>
        ///     Gets the content constraints.
        /// </summary>
        public ISet<IContentConstraintMutableObject> ContentConstraints
        {
            get
            {
                return _contentConstraint;
            }
        }

        /// <summary>
        ///     Gets the data consumber scheme mutable objects.
        /// </summary>
        public ISet<IDataConsumerSchemeMutableObject> DataConsumberSchemeMutableObjects
        {
            get
            {
                return _dataConsumerScheme;
            }
        }

        /// <summary>
        ///     Gets the dataflows.
        /// </summary>
        public ISet<IDataflowMutableObject> Dataflows
        {
            get
            {
                return _dataflows;
            }
        }

        /// <summary>
        ///     Gets the data provider scheme mutable objects.
        /// </summary>
        public ISet<IDataProviderSchemeMutableObject> DataProviderSchemeMutableObjects
        {
            get
            {
                return _dataProviderScheme;
            }
        }

        /// <summary>
        ///     Gets the data structures.
        /// </summary>
        public ISet<IDataStructureMutableObject> DataStructures
        {
            get
            {
                return _dataStructures;
            }
        }

        /// <summary>
        ///     Gets the hierarchical codelists.
        /// </summary>
        public ISet<IHierarchicalCodelistMutableObject> HierarchicalCodelists
        {
            get
            {
                return _hcls;
            }
        }

        /// <summary>
        ///    Gets the metadata providersSchemes
        /// </summary>
        public ISet<IMetadataProviderSchemeMutable> MetadataProviderSchemes
        {
            get
            {
                return _metadataProviderSchemes;
            }
        }

        /// <summary>
        ///     Gets the immutable collection.
        /// </summary>
        public ISdmxObjects ImmutableObjects
        {
            get
            {
                var returnBeans = new SdmxObjectsImpl();
                foreach (IMaintainableMutableObject currentMaint in AllMaintainables)
                {
                    returnBeans.AddIdentifiable(currentMaint.ImmutableInstance);
                }

                return returnBeans;
            }
        }

        /// <summary>
        ///     Gets the metadataflows.
        /// </summary>
        public ISet<IMetadataFlowMutableObject> Metadataflows
        {
            get
            {
                return _metadataflows;
            }
        }

        /// <summary>
        ///     Gets the metadata structures.
        /// </summary>
        public ISet<IMetadataStructureDefinitionMutableObject> MetadataStructures
        {
            get
            {
                return _metadataStructures;
            }
        }

        /// <summary>
        ///     Gets the organisation unit schemes.
        /// </summary>
        public ISet<IOrganisationUnitSchemeMutableObject> OrganisationUnitSchemes
        {
            get
            {
                return _organisationUnitScheme;
            }
        }

        /// <summary>
        ///     Gets the processes.
        /// </summary>
        public ISet<IProcessMutableObject> Processes
        {
            get
            {
                return _processes;
            }
        }


        /// <summary>
        ///     Gets the processes extra.
        /// </summary>
        public ISet<IProcessExtMutableObject> ProcessesExt
        {
            get
            {
                return _processesExt;
            }
        }

        /// <summary>
        ///     Gets the provisions.
        /// </summary>
        public ISet<IProvisionAgreementMutableObject> Provisions
        {
            get
            {
                return _provisionAgreement;
            }
        }

        /// <summary>
        ///     Gets the registrations.
        /// </summary>
        public ISet<IRegistrationMutableObject> Registrations
        {
            get
            {
                return _registrations;
            }
        }

        /// <summary>
        ///     Gets the reporting taxonomys.
        /// </summary>
        public ISet<IReportingTaxonomyMutableObject> ReportingTaxonomys
        {
            get
            {
                return _reportingTaxonomy;
            }
        }

        /// <summary>
        ///     Gets the structure sets.
        /// </summary>
        public ISet<IStructureSetMutableObject> StructureSets
        {
            get
            {
                return _structureSet;
            }
        }

        /// <summary>
        ///     Gets the structure map v3
        /// </summary>
        public ISet<IStructureMapV3Mutable> StructureMapV3Mutables
        {
            get
            {
                return _structureMapV3;
            }
        }

        /// <summary>
        ///     Gets the subscriptions.
        /// </summary>
        public ISet<ISubscriptionMutableObject> Subscriptions
        {
            get
            {
                return _subscriptions;
            }
        }

        /// <summary>
        ///    Gets the hierarchies
        /// </summary>
        public ISet<IHierarchyMutableObjectV30> Hierarchies
        {
            get
            {
                return _hierarchyV30;
            }
        }

        /// <summary>
        ///   Gets the hierarchyAssociations
        /// </summary>
        public ISet<IHierarchyAssociationMutableObject> HierarchyAssociations 
        {
            get
            {
                return _hierarchyAssociation;
            }
        }

        /// <summary>
        ///   Gets the representation maps
        /// </summary>
        public ISet<IRepresentationMapMutableObject> RepresentationMaps 
        { 
            get
            { 
                return _representationMap;
            }
        }

        /// <summary>
        ///  Gets the metadata provision agreements
        /// </summary>
        public ISet<IMetadataProvisionAgreementMutable> MetadataProvisionAgreements 
        { 
            get
            {
                return _metadataProvisionAgreement;
            }            
        }

        public ISet<IValueListMutableObject> ValueLists
        {
            get
            {
                return _valueLists;
            }
        }

        /// <summary>
        ///     The add agency scheme.
        /// </summary>
        /// <param name="agencySchemeMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddAgencyScheme(IAgencySchemeMutableObject agencySchemeMutableObject)
        {
            if (agencySchemeMutableObject != null)
            {
                _agencyScheme.Add(agencySchemeMutableObject);
            }
        }

        // FUNC - implement AttachmentConstraintMutableBean
        /*
        public void addAttachmentConstraint(AttachmentConstraintMutableBean agencySchemeMutableObject) {
            if(agencySchemeMutableObject != null) {
                this.attachmentConstraint.remove(agencySchemeMutableObject);
                this.attachmentConstraint.add(agencySchemeMutableObject);
            }
        }
        */

        /// <summary>
        ///     The add categorisation.
        /// </summary>
        /// <param name="categorisationMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddCategorisation(ICategorisationMutableObject categorisationMutableObject)
        {
            if (categorisationMutableObject != null)
            {
                _categorisations.Add(categorisationMutableObject);
            }
        }

        /// <summary>
        ///     The add category scheme.
        /// </summary>
        /// <param name="categorySchemeMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddCategoryScheme(ICategorySchemeMutableObject categorySchemeMutableObject)
        {
            if (categorySchemeMutableObject != null)
            {
                _categorySchemes.Add(categorySchemeMutableObject);
            }
        }

        /// <summary>
        ///     The add codelist.
        /// </summary>
        /// <param name="codelistMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddCodelist(ICodelistMutableObject codelistMutableObject)
        {
            if (codelistMutableObject != null)
            {
                _codelists.Add(codelistMutableObject);
            }
        }

        /// <summary>
        ///     The add codelist.
        /// </summary>
        /// <param name="codelistMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddGeoGridCodelist(IGeoGridCodelistMutableObject codelistMutableObject)
        {
            if (codelistMutableObject != null)
            {
                _geoGridCodelist.Add(codelistMutableObject);
            }
        }

        /// <summary>
        ///     The add codelist.
        /// </summary>
        /// <param name="codelistMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddGeographicCodelist(IGeographicCodelistMutableObject codelistMutableObject)
        {
            if (codelistMutableObject != null)
            {
                _geographicCodelist.Add(codelistMutableObject);
            }
        }

        /// <summary>
        ///     The add concept scheme.
        /// </summary>
        /// <param name="conceptSchemeMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddConceptScheme(IConceptSchemeMutableObject conceptSchemeMutableObject)
        {
            if (conceptSchemeMutableObject != null)
            {
                _conceptSchemes.Add(conceptSchemeMutableObject);
            }
        }

        /// <summary>
        ///     The add content constraint.
        /// </summary>
        /// <param name="contentConstraintMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddContentConstraint(IContentConstraintMutableObject contentConstraintMutableObject)
        {
            if (contentConstraintMutableObject != null)
            {
                _contentConstraint.Add(contentConstraintMutableObject);
            }
        }

        /// <summary>
        ///     The add data consumer scheme.
        /// </summary>
        /// <param name="dataConsumerSchemeMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddDataConsumerScheme(IDataConsumerSchemeMutableObject dataConsumerSchemeMutableObject)
        {
            if (dataConsumerSchemeMutableObject != null)
            {
                _dataConsumerScheme.Add(dataConsumerSchemeMutableObject);
            }
        }

        /// <summary>
        ///     The add dataflow.
        /// </summary>
        /// <param name="dataflowMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddDataflow(IDataflowMutableObject dataflowMutableObject)
        {
            if (dataflowMutableObject != null)
            {
                _dataflows.Add(dataflowMutableObject);
            }
        }

        /// <summary>
        ///     The add data provider scheme.
        /// </summary>
        /// <param name="dataProviderSchemeMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddDataProviderScheme(IDataProviderSchemeMutableObject dataProviderSchemeMutableObject)
        {
            if (dataProviderSchemeMutableObject != null)
            {
                _dataProviderScheme.Add(dataProviderSchemeMutableObject);
            }
        }

        /// <summary>
        ///     The add data structure.
        /// </summary>
        /// <param name="dataStructureMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddDataStructure(IDataStructureMutableObject dataStructureMutableObject)
        {
            if (dataStructureMutableObject != null)
            {
                _dataStructures.Add(dataStructureMutableObject);
            }
        }

        /// <summary>
        ///     The add hierarchical codelist.
        /// </summary>
        /// <param name="hierarchicalCodelistMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddHierarchicalCodelist(IHierarchicalCodelistMutableObject hierarchicalCodelistMutableObject)
        {
            if (hierarchicalCodelistMutableObject != null)
            {
                _hcls.Add(hierarchicalCodelistMutableObject);
            }
        }

        /// <summary>
        ///     The add identifiable.
        /// </summary>
        /// <param name="identifiableMutableObject">
        ///     The agencySchemeMutableObject.
        /// </param>
        public void AddIdentifiable(IIdentifiableMutableObject identifiableMutableObject)
        {
            if (identifiableMutableObject == null)
            {
                return;
            }

            var agencySchemeMutableObject = identifiableMutableObject as IAgencySchemeMutableObject;
            if (agencySchemeMutableObject != null)
            {
                AddAgencyScheme(agencySchemeMutableObject);
                return;
            }

            var dataProviderSchemeMutableObject = identifiableMutableObject as IDataProviderSchemeMutableObject;
            if (dataProviderSchemeMutableObject != null)
            {
                AddDataProviderScheme(dataProviderSchemeMutableObject);
                return;
            }

            var dataConsumerSchemeMutableObject = identifiableMutableObject as IDataConsumerSchemeMutableObject;
            if (dataConsumerSchemeMutableObject != null)
            {
                AddDataConsumerScheme(dataConsumerSchemeMutableObject);
                return;
            }

            var organisationUnitSchemeMutableObject = identifiableMutableObject as IOrganisationUnitSchemeMutableObject;
            if (organisationUnitSchemeMutableObject != null)
            {
                AddOrganisationUnitScheme(organisationUnitSchemeMutableObject);
                return;
            }

            var categorisationMutableObject = identifiableMutableObject as ICategorisationMutableObject;
            if (categorisationMutableObject != null)
            {
                AddCategorisation(categorisationMutableObject);
                return;
            }

            var categorySchemeMutableObject = identifiableMutableObject as ICategorySchemeMutableObject;
            if (categorySchemeMutableObject != null)
            {
                AddCategoryScheme(categorySchemeMutableObject);
                return;
            }

            var codelistMutableObject = identifiableMutableObject as ICodelistMutableObject;
            if (codelistMutableObject != null)
            {
                AddCodelist(codelistMutableObject);
                return;
            }

            var geoGridCodelistMutableObject = identifiableMutableObject as IGeoGridCodelistMutableObject;
            if (geoGridCodelistMutableObject != null)
            {
                AddGeoGridCodelist(geoGridCodelistMutableObject);
                return;
            }

            var geographicCodelistMutableObject = identifiableMutableObject as IGeographicCodelistMutableObject;
            if (geographicCodelistMutableObject != null)
            {
                AddGeographicCodelist(geographicCodelistMutableObject);
                return;
            }

            var conceptSchemeMutableObject = identifiableMutableObject as IConceptSchemeMutableObject;
            if (conceptSchemeMutableObject != null)
            {
                AddConceptScheme(conceptSchemeMutableObject);
                return;
            }

            var contentConstraintMutableObject = identifiableMutableObject as IContentConstraintMutableObject;
            if (contentConstraintMutableObject != null)
            {
                AddContentConstraint(contentConstraintMutableObject);
                return;
            }

            var dataflowMutableObject = identifiableMutableObject as IDataflowMutableObject;
            if (dataflowMutableObject != null)
            {
                AddDataflow(dataflowMutableObject);
                return;
            }

            var hierarchicalCodelistMutableObject = identifiableMutableObject as IHierarchicalCodelistMutableObject;
            if (hierarchicalCodelistMutableObject != null)
            {
                AddHierarchicalCodelist(hierarchicalCodelistMutableObject);
                return;
            }

            var dataStructureMutableObject = identifiableMutableObject as IDataStructureMutableObject;
            if (dataStructureMutableObject != null)
            {
                AddDataStructure(dataStructureMutableObject);
                return;
            }

            var metadataFlowMutableObject = identifiableMutableObject as IMetadataFlowMutableObject;
            if (metadataFlowMutableObject != null)
            {
                AddMetadataFlow(metadataFlowMutableObject);
                return;
            }

            var metadataStructureDefinitionMutableObject =
                identifiableMutableObject as IMetadataStructureDefinitionMutableObject;
            if (metadataStructureDefinitionMutableObject != null)
            {
                AddMetadataStructure(metadataStructureDefinitionMutableObject);
                return;
            }

            var processMutableObject = identifiableMutableObject as IProcessMutableObject;
            if (processMutableObject != null)
            {
                AddProcess(processMutableObject);
                return;
            }

            var processExtMutableObject = identifiableMutableObject as IProcessExtMutableObject;
            if (processExtMutableObject != null)
            {
                AddProcessExt(processExtMutableObject);
                return;
            }

            var subscription = identifiableMutableObject as ISubscriptionMutableObject;
            if (subscription != null)
            {
                AddSubscription(subscription);
                return;
            }

            var reportingTaxonomyMutableObject = identifiableMutableObject as IReportingTaxonomyMutableObject;
            if (reportingTaxonomyMutableObject != null)
            {
                AddReportingTaxonomy(reportingTaxonomyMutableObject);
                return;
            }

            var structureSetMutableObject = identifiableMutableObject as IStructureSetMutableObject;
            if (structureSetMutableObject != null)
            {
                AddStructureSet(structureSetMutableObject);
                return;
            }

            var structureMapV3Mutable = identifiableMutableObject as IStructureMapV3Mutable;
            if (structureMapV3Mutable != null)
            {
                AddStructureV3Map(structureMapV3Mutable);
            }

            var registrationMutableObject = identifiableMutableObject as IRegistrationMutableObject;
            if (registrationMutableObject != null)
            {
                AddRegistration(registrationMutableObject);
            }

            var provisionAgreementMutableObject = identifiableMutableObject as IProvisionAgreementMutableObject;
            if (provisionAgreementMutableObject != null)
            {
                AddProvision(provisionAgreementMutableObject);
            }

            var hierarchyMutableObjectV30 = identifiableMutableObject as IHierarchyMutableObjectV30;
            if(hierarchyMutableObjectV30 != null)
            {
                AddHierarchyV30(hierarchyMutableObjectV30);
            }

            var hierarchyAssociationMutableObject = identifiableMutableObject as IHierarchyAssociationMutableObject;
            if(hierarchyAssociationMutableObject != null)
            {
                AddHierarchyAssociation(hierarchyAssociationMutableObject);
            }

            var representationMap = identifiableMutableObject as IRepresentationMapMutableObject;
            if(representationMap != null)
            {
                AddRepresentationMap(representationMap);
            }

            var metadataprovisionAgreement = identifiableMutableObject as IMetadataProvisionAgreementMutable;
            if(metadataprovisionAgreement != null)
            {
                AddMetadataProvisionAgreement(metadataprovisionAgreement);
            }

            var valueList = identifiableMutableObject as IValueListMutableObject;
            if (valueList != null)
            {
                AddValueList(valueList);
            }

            var metadataproviderScheme = identifiableMutableObject as IMetadataProviderSchemeMutable;
            if( metadataproviderScheme != null)
            {
                AddMetadataProviderScheme(metadataproviderScheme);
            }
        }

        /// <summary>
        /// Adds an identifiable to the SdmxObjects container.  If the agencySchemeMutableObject is a maintainable
        /// then it will be added directly into the container.  If the agencySchemeMutableObject is an identifiable that
        /// has a maintainable ancestor, then the maintainable ancestor will be added to the container,
        /// and will be retrievable through the respective getter method.
        /// </summary>
        /// <typeparam name="T">The generic type parameter.</typeparam>
        /// <param name="collection">The collection.</param>
        /// <exception cref="ArgumentNullException"><paramref name="collection" /> is <see langword="null" />.</exception>
        public void AddIdentifiables<T>(ICollection<T> collection) where T : IIdentifiableMutableObject
        {
            if (collection == null)
            {
                throw new ArgumentNullException("collection");
            }

            foreach (T identifiable in collection)
            {
                AddIdentifiable(identifiable);
            }
        }

        /// <summary>
        ///     The add metadata flow.
        /// </summary>
        /// <param name="metadataFlowMutableObject">
        ///     The metadata flow mutable object.
        /// </param>
        public void AddMetadataFlow(IMetadataFlowMutableObject metadataFlowMutableObject)
        {
            if (metadataFlowMutableObject != null)
            {
                _metadataflows.Add(metadataFlowMutableObject);
            }
        }

        /// <summary>
        ///     The add metadata structure.
        /// </summary>
        /// <param name="metadataStructureDefinitionMutableObject">
        ///     The metadata structure definition mutable object.
        /// </param>
        public void AddMetadataStructure(
            IMetadataStructureDefinitionMutableObject metadataStructureDefinitionMutableObject)
        {
            if (metadataStructureDefinitionMutableObject != null)
            {
                _metadataStructures.Add(metadataStructureDefinitionMutableObject);
            }
        }

        /// <summary>
        ///     The add organisation unit scheme.
        /// </summary>
        /// <param name="organisationUnitSchemeMutableObject">
        ///     The organisation unit scheme mutable object.
        /// </param>
        public void AddOrganisationUnitScheme(IOrganisationUnitSchemeMutableObject organisationUnitSchemeMutableObject)
        {
            if (organisationUnitSchemeMutableObject != null)
            {
                _organisationUnitScheme.Add(organisationUnitSchemeMutableObject);
            }
        }

        /// <summary>
        ///     The add process.
        /// </summary>
        /// <param name="processMutableObject">
        ///     The process mutable object.
        /// </param>
        public void AddProcess(IProcessMutableObject processMutableObject)
        {
            if (processMutableObject != null)
            {
                _processes.Add(processMutableObject);
            }
        }

        /// <summary>
        ///     The add process.
        /// </summary>
        /// <param name="processExtMutableObject">
        ///     The process mutable object.
        /// </param>
        public void AddProcessExt(IProcessExtMutableObject processExtMutableObject)
        {
            if (processExtMutableObject != null)
            {
                _processesExt.Add(processExtMutableObject);
            }
        }

        /// <summary>
        ///     The add provision.
        /// </summary>
        /// <param name="provisionAgreementMutableObject">
        ///     The provision agreement mutable object.
        /// </param>
        public void AddProvision(IProvisionAgreementMutableObject provisionAgreementMutableObject)
        {
            if (provisionAgreementMutableObject != null)
            {
                _provisionAgreement.Add(provisionAgreementMutableObject);
            }
        }

        /// <summary>
        ///     The add registration.
        /// </summary>
        /// <param name="registrationMutableObject">
        ///     The registration mutable object.
        /// </param>
        public void AddRegistration(IRegistrationMutableObject registrationMutableObject)
        {
            if (registrationMutableObject != null)
            {
                _registrations.Add(registrationMutableObject);
            }
        }

        /// <summary>
        ///     The add reporting taxonomy.
        /// </summary>
        /// <param name="reportingTaxonomyMutableObject">
        ///     The reporting taxonomy mutable object.
        /// </param>
        public void AddReportingTaxonomy(IReportingTaxonomyMutableObject reportingTaxonomyMutableObject)
        {
            if (reportingTaxonomyMutableObject != null)
            {
                _reportingTaxonomy.Add(reportingTaxonomyMutableObject);
            }
        }

        /// <summary>
        ///     The add structure set.
        /// </summary>
        /// <param name="structureSetMutableObject">
        ///     The structure set mutable object.
        /// </param>
        public void AddStructureSet(IStructureSetMutableObject structureSetMutableObject)
        {
            if (structureSetMutableObject != null)
            {
                _structureSet.Add(structureSetMutableObject);
            }
        }

        /// <summary>
        ///   The add structure map v3
        /// </summary>
        /// <param name="structureMapV3Mutable"></param>
        public void AddStructureV3Map(IStructureMapV3Mutable structureMapV3Mutable)
        {
            if(structureMapV3Mutable != null)
            {
                _structureMapV3.Add(structureMapV3Mutable);
            }
        }

        /// <summary>
        ///     The add subscription.
        /// </summary>
        /// <param name="subscriptionMutableObject">
        ///     The subscription mutable object.
        /// </param>
        public void AddSubscription(ISubscriptionMutableObject subscriptionMutableObject)
        {
            if (subscriptionMutableObject != null)
            {
                _subscriptions.Add(subscriptionMutableObject);
            }
        }

        /// <summary>
        ///    The add hierarchyV30
        /// </summary>
        /// <param name="hierarchyMutableObjectV30"></param>
        public void AddHierarchyV30(IHierarchyMutableObjectV30 hierarchyMutableObjectV30)
        {
            if (hierarchyMutableObjectV30 != null)
            {
                _hierarchyV30.Add(hierarchyMutableObjectV30);
            }
        }

        /// <summary>
        ///    The add hierarchyAssociation
        /// </summary>
        /// <param name="hierarchyAssociationMutableObject"></param>
        public void AddHierarchyAssociation(IHierarchyAssociationMutableObject hierarchyAssociationMutableObject)
        {
            if (hierarchyAssociationMutableObject != null)
            {
                _hierarchyAssociation.Add(hierarchyAssociationMutableObject);
            }
        }

        /// <summary>
        ///   The add representation map
        /// </summary>
        /// <param name="representationMapMutableObject"></param>
        public void AddRepresentationMap(IRepresentationMapMutableObject representationMapMutableObject) 
        {
            if(representationMapMutableObject != null)
            {
                _representationMap.Add(representationMapMutableObject);
            }
        }

        /// <summary>
        ///  The add metadataprovision agreement
        /// </summary>
        /// <param name="metadataProvisionAgreementMutable"></param>
        public void AddMetadataProvisionAgreement(IMetadataProvisionAgreementMutable metadataProvisionAgreementMutable)
        {
            if (metadataProvisionAgreementMutable != null)
            {
                _metadataProvisionAgreement.Add(metadataProvisionAgreementMutable);
            }
        }

        /// <summary>
        ///  The add metadata provider scheme
        /// </summary>
        /// <param name="metadataProviderSchemeMutable"></param>
        public void AddMetadataProviderScheme(IMetadataProviderSchemeMutable metadataProviderSchemeMutable)
        {
            if (metadataProviderSchemeMutable != null)
            {
                _metadataProviderSchemes.Add(metadataProviderSchemeMutable);
            }
        }

        /// <summary>
        ///  Add Value List
        /// </summary>
        /// <param name="valueList"></param>
        public void AddValueList(IValueListMutableObject valueList)
        {
            if (valueList != null)
            {
                _valueLists.Add(valueList);
            }
        }
        /// <summary>
        ///     Gets all the maintainables of a given type
        /// </summary>
        /// <param name="structureType">
        ///     Structure type
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{T}" /> .
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="structureType"/> is <see langword="null" />.</exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Big switch statement. It is OK")]
        public ISet<IMaintainableMutableObject> GetMaintainables(SdmxStructureType structureType)
        {
            if (structureType == null)
            {
                throw new ArgumentNullException("structureType");
            }

            SdmxStructureEnumType sdmxStructureEnumType = structureType.EnumType;
            switch (sdmxStructureEnumType)
            {
                case SdmxStructureEnumType.AgencyScheme:
                    return new HashSet<IMaintainableMutableObject>(_agencyScheme);
                case SdmxStructureEnumType.DataConsumerScheme:
                    return new HashSet<IMaintainableMutableObject>(_dataConsumerScheme);
                case SdmxStructureEnumType.DataProviderScheme:
                    return new HashSet<IMaintainableMutableObject>(_dataProviderScheme);
                case SdmxStructureEnumType.OrganisationUnitScheme:
                    return new HashSet<IMaintainableMutableObject>(_organisationUnitScheme);
                case SdmxStructureEnumType.Categorisation:
                    return new HashSet<IMaintainableMutableObject>(_categorisations);
                case SdmxStructureEnumType.CategoryScheme:
                    return new HashSet<IMaintainableMutableObject>(_categorySchemes);
                case SdmxStructureEnumType.CodeList:
                    return new HashSet<IMaintainableMutableObject>(_codelists);
                case SdmxStructureEnumType.GeographicCodeList:
                    return new HashSet<IMaintainableMutableObject>(_geographicCodelist);
                case SdmxStructureEnumType.GeoGridCodeList:
                    return new HashSet<IMaintainableMutableObject>(_geoGridCodelist);
                case SdmxStructureEnumType.ConceptScheme:
                    return new HashSet<IMaintainableMutableObject>(_conceptSchemes);             
                case SdmxStructureEnumType.ContentConstraint:
                    return new HashSet<IMaintainableMutableObject>(_contentConstraint);
                case SdmxStructureEnumType.Dataflow:
                    return new HashSet<IMaintainableMutableObject>(_dataflows);
                case SdmxStructureEnumType.HierarchicalCodelist:
                    return new HashSet<IMaintainableMutableObject>(_hcls);
                case SdmxStructureEnumType.Dsd:
                    return new HashSet<IMaintainableMutableObject>(_dataStructures);
                case SdmxStructureEnumType.MetadataFlow:
                    return new HashSet<IMaintainableMutableObject>(_metadataflows);
                case SdmxStructureEnumType.Msd:
                    return new HashSet<IMaintainableMutableObject>(_metadataStructures);
                case SdmxStructureEnumType.Process:
                    return new HashSet<IMaintainableMutableObject>(_processes);
                case SdmxStructureEnumType.ProcessExt:
                    return new HashSet<IMaintainableMutableObject>(_processesExt);                 
                case SdmxStructureEnumType.StructureSet:
                    return new HashSet<IMaintainableMutableObject>(_structureSet);
                case SdmxStructureEnumType.StructureMapV30:
                    return new HashSet<IMaintainableMutableObject>(_structureMapV3);
                case SdmxStructureEnumType.ReportingTaxonomy:
                    return new HashSet<IMaintainableMutableObject>(_reportingTaxonomy);
                case SdmxStructureEnumType.ProvisionAgreement:
                    return new HashSet<IMaintainableMutableObject>(_provisionAgreement);
                case SdmxStructureEnumType.Registration:
                    return new HashSet<IMaintainableMutableObject>(_registrations);
                case SdmxStructureEnumType.Subscription:
                    return new HashSet<IMaintainableMutableObject>(_subscriptions);
                case SdmxStructureEnumType.MetadataProvisionAgreement:
                    return new HashSet<IMaintainableMutableObject>(_metadataProvisionAgreement);
                case SdmxStructureEnumType.ValueList:
                    return new HashSet<IMaintainableMutableObject>(_valueLists);
                case SdmxStructureEnumType.MetadataProviderScheme:
                    return new HashSet<IMaintainableMutableObject>(_metadataProviderSchemes);
                default:
                    throw new ArgumentException(
                        "Can not return structure type:" + sdmxStructureEnumType, 
                        "structureType");
            }
        }

        // REMOVERS

        /// <summary>
        ///     The remove agency scheme mutable objects.
        /// </summary>
        /// <param name="agencySchemeMutableObject">
        ///     The agency scheme mutable object.
        /// </param>
        public void RemoveAgencySchemeMutableObjects(IAgencySchemeMutableObject agencySchemeMutableObject)
        {
            _agencyScheme.Remove(agencySchemeMutableObject);
        }

        /// <summary>
        ///     The remove categorisation.
        /// </summary>
        /// <param name="categorisationMutableObject">
        ///     The categorisation mutable object.
        /// </param>
        public void RemoveCategorisation(ICategorisationMutableObject categorisationMutableObject)
        {
            _categorisations.Remove(categorisationMutableObject);
        }

        /// <summary>
        ///     The remove category scheme.
        /// </summary>
        /// <param name="categorySchemeMutableObject">
        ///     The category scheme mutable object.
        /// </param>
        public void RemoveCategoryScheme(ICategorySchemeMutableObject categorySchemeMutableObject)
        {
            _categorySchemes.Remove(categorySchemeMutableObject);
        }

        /// <summary>
        ///     The remove codelist.
        /// </summary>
        /// <param name="codelistMutableObject">
        ///     The codelist mutable object.
        /// </param>
        public void RemoveCodelist(ICodelistMutableObject codelistMutableObject)
        {
            _codelists.Remove(codelistMutableObject);
        }

        /// <summary>
        ///     The remove concept scheme.
        /// </summary>
        /// <param name="conceptSchemeMutableObject">
        ///     The concept scheme mutable object.
        /// </param>
        public void RemoveConceptScheme(IConceptSchemeMutableObject conceptSchemeMutableObject)
        {
            _conceptSchemes.Remove(conceptSchemeMutableObject);
        }

        /// <summary>
        ///     The remove content constraint.
        /// </summary>
        /// <param name="contentConstraintMutableObject">
        ///     The content constraint mutable object.
        /// </param>
        public void RemoveContentConstraint(IContentConstraintMutableObject contentConstraintMutableObject)
        {
            _contentConstraint.Remove(contentConstraintMutableObject);
        }

        /// <summary>
        ///     The remove data consumber scheme mutable objects.
        /// </summary>
        /// <param name="dataConsumerSchemeMutableObject">
        ///     The data consumer scheme mutable object.
        /// </param>
        public void RemoveDataConsumberSchemeMutableObjects(
            IDataConsumerSchemeMutableObject dataConsumerSchemeMutableObject)
        {
            _dataConsumerScheme.Remove(dataConsumerSchemeMutableObject);
        }

        /// <summary>
        ///     The remove dataflow.
        /// </summary>
        /// <param name="dataflowMutableObject">
        ///     The dataflow mutable object.
        /// </param>
        public void RemoveDataflow(IDataflowMutableObject dataflowMutableObject)
        {
            _dataflows.Remove(dataflowMutableObject);
        }

        /// <summary>
        ///     The remove data provider scheme mutable objects.
        /// </summary>
        /// <param name="dataProviderSchemeMutableObject">
        ///     The data provider scheme mutable object.
        /// </param>
        public void RemoveDataProviderSchemeMutableObjects(
            IDataProviderSchemeMutableObject dataProviderSchemeMutableObject)
        {
            _dataProviderScheme.Remove(dataProviderSchemeMutableObject);
        }

        /// <summary>
        ///     The remove data structure.
        /// </summary>
        /// <param name="dataStructureMutableObject">
        ///     The data structure mutable object.
        /// </param>
        public void RemoveDataStructure(IDataStructureMutableObject dataStructureMutableObject)
        {
            _dataStructures.Remove(dataStructureMutableObject);
        }

        /// <summary>
        ///     The remove hierarchical codelist.
        /// </summary>
        /// <param name="hierarchicalCodelistMutableObject">
        ///     The hierarchical codelist mutable object.
        /// </param>
        public void RemoveHierarchicalCodelist(IHierarchicalCodelistMutableObject hierarchicalCodelistMutableObject)
        {
            _hcls.Remove(hierarchicalCodelistMutableObject);
        }

        /// <summary>
        ///     The remove metadata flow.
        /// </summary>
        /// <param name="metadataFlowMutableObject">
        ///     The metadata flow mutable object.
        /// </param>
        public void RemoveMetadataFlow(IMetadataFlowMutableObject metadataFlowMutableObject)
        {
            _metadataflows.Remove(metadataFlowMutableObject);
        }

        /// <summary>
        ///     The remove metadata structure.
        /// </summary>
        /// <param name="metadataStructureDefinitionMutableObject">
        ///     The metadata structure definition mutable object.
        /// </param>
        public void RemoveMetadataStructure(
            IMetadataStructureDefinitionMutableObject metadataStructureDefinitionMutableObject)
        {
            _metadataStructures.Remove(metadataStructureDefinitionMutableObject);
        }

        /// <summary>
        ///     The remove organisation unit scheme.
        /// </summary>
        /// <param name="organisationUnitSchemeMutableObject">
        ///     The organisation unit scheme mutable object.
        /// </param>
        public void RemoveOrganisationUnitScheme(
            IOrganisationUnitSchemeMutableObject organisationUnitSchemeMutableObject)
        {
            _organisationUnitScheme.Remove(organisationUnitSchemeMutableObject);
        }

        /// <summary>
        ///     The remove process.
        /// </summary>
        /// <param name="processMutableObject">
        ///     The process mutable object.
        /// </param>
        public void RemoveProcess(IProcessMutableObject processMutableObject)
        {
            _processes.Remove(processMutableObject);
        }

        /// <summary>
        ///     The remove process.
        /// </summary>
        /// <param name="processExtMutableObject">
        ///     The process mutable object.
        /// </param>
        public void RemoveProcessExt(IProcessExtMutableObject processExtMutableObject)
        {
            _processesExt.Remove(processExtMutableObject);
        }

        /// <summary>
        ///     The remove provision.
        /// </summary>
        /// <param name="provisionAgreementMutableObject">
        ///     The provision agreement mutable object.
        /// </param>
        public void RemoveProvision(IProvisionAgreementMutableObject provisionAgreementMutableObject)
        {
            _provisionAgreement.Remove(provisionAgreementMutableObject);
        }

        /// <summary>
        ///     The remove registration.
        /// </summary>
        /// <param name="registrationMutableObject">
        ///     The registration mutable object.
        /// </param>
        public void RemoveRegistration(IRegistrationMutableObject registrationMutableObject)
        {
            _registrations.Remove(registrationMutableObject);
        }

        /// <summary>
        ///     The remove reporting taxonomy.
        /// </summary>
        /// <param name="reportingTaxonomyMutableObject">
        ///     The reporting taxonomy mutable object.
        /// </param>
        public void RemoveReportingTaxonomy(IReportingTaxonomyMutableObject reportingTaxonomyMutableObject)
        {
            _reportingTaxonomy.Remove(reportingTaxonomyMutableObject);
        }

        /// <summary>
        ///     The remove structure set.
        /// </summary>
        /// <param name="structureSetMutableObject">
        ///     The structure set mutable object.
        /// </param>
        public void RemoveStructureSet(IStructureSetMutableObject structureSetMutableObject)
        {
            _structureSet.Remove(structureSetMutableObject);
        }

        /// <summary>
        ///    The remove structure map v3
        /// </summary>
        /// <param name="structureMapV3Mutable">
        ///   The structure map v3 mutable object.
        /// </param>
        public void RemoveStructureMapV3(IStructureMapV3Mutable structureMapV3Mutable)
        {
            _structureMapV3.Remove(structureMapV3Mutable);
        }

        /// <summary>
        ///     The remove subscription.
        /// </summary>
        /// <param name="subscriptionMutableObject">
        ///     The subscription mutable object.
        /// </param>
        public void RemoveSubscription(ISubscriptionMutableObject subscriptionMutableObject)
        {
            _subscriptions.Remove(subscriptionMutableObject);
        }

        /// <summary>
        ///   The remove hierarchyV30
        /// </summary>
        /// <param name="hierarchyMutableObjectV30"></param>
        public void RemoveHierarchyV30(IHierarchyMutableObjectV30 hierarchyMutableObjectV30)
        {
            _hierarchyV30.Remove(hierarchyMutableObjectV30);
        }

        /// <summary>
        ///   The remove hierarchyAssociation
        /// </summary>
        /// <param name="hierachyAssociationMutableObject"></param>
        public void RemoveHierachyAssociation(IHierarchyAssociationMutableObject hierachyAssociationMutableObject)
        {
            _hierarchyAssociation.Remove(hierachyAssociationMutableObject);
        }

        /// <summary>
        ///  The remove representation map
        /// </summary>
        /// <param name="representationMapMutableObject"></param>
        public void RemoveRepresentationMap(IRepresentationMapMutableObject representationMapMutableObject)
        {
            _representationMap.Remove(representationMapMutableObject);
        }

        /// <summary>
        ///  Remove value list
        /// </summary>
        /// <param name="valueList"></param>
        public void RemoveValueList(IValueListMutableObject valueList)
        {
            _valueLists.Remove(valueList);
        }
        /// <summary>
        ///  The remove metadata provision agreement
        /// </summary>
        /// <param name="metadataProvisionAgreementMutable"></param>
        public void RemoveMetadataProvisionAgreement(IMetadataProvisionAgreementMutable metadataProvisionAgreementMutable)
        {
            _metadataProvisionAgreement.Remove(metadataProvisionAgreementMutable);
        }

        /// <summary>
        ///  The remove metadata provider scheme 
        /// </summary>
        /// <param name="metadataProviderSchemeMutable"></param>     
        public void RemoveMetadataProviderScheme(IMetadataProviderSchemeMutable metadataProviderSchemeMutable)
        {
            _metadataProviderSchemes.Remove(metadataProviderSchemeMutable);
        }
    }
}