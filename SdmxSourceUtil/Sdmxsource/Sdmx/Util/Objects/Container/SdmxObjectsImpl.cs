// -----------------------------------------------------------------------
// <copyright file="SdmxObjectsImpl.cs" company="EUROSTAT">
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
using System.Linq;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Valuelist;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Sdmx.Util.Sort;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Util.Extensions;

namespace Org.Sdmxsource.Sdmx.Util.Objects.Container
{
    /// <summary>
    ///     The sdmx objects impl.
    /// </summary>
    public class SdmxObjectsImpl : MetadataContainer, ISdmxObjects
    {
        /// <summary>
        ///     The _agency schemes.
        /// </summary>
        private readonly HashSet<IAgencyScheme> _agencySchemes;

        /// <summary>
        ///     The _attachment constraints.
        /// </summary>
        private readonly HashSet<IAttachmentConstraintObject> _attachmentConstraints;

        /// <summary>
        ///     The _categorisation.
        /// </summary>
        private readonly HashSet<ICategorisationObject> _categorisation;

        /// <summary>
        ///     The _category schemes.
        /// </summary>
        private readonly HashSet<ICategorySchemeObject> _categorySchemes;

        /// <summary>
        ///     The _codelists.
        /// </summary>
        private readonly HashSet<ICodelistObject> _codelists;

        /// <summary>
        ///    The _geographicCodelists
        /// </summary>
        private readonly HashSet<IGeographicCodelistObject> _geographicCodelists;

        /// <summary>
        ///    The _geoGridCodelists
        /// </summary>
        private readonly HashSet<IGeoGridCodelistObject> _geoGridCodelists;

        /// <summary>
        ///   The _valueLists
        /// </summary>
        private readonly HashSet<IValueListObject> _valueLists;

        /// <summary>
        ///     The _concept schemes.
        /// </summary>
        private readonly HashSet<IConceptSchemeObject> _conceptSchemes;

        /// <summary>
        ///     The _content constraints.
        /// </summary>
        private readonly HashSet<IContentConstraintObject> _contentConstraints;

        /// <summary>
        ///     The _data consumer schemes.
        /// </summary>
        private readonly HashSet<IDataConsumerScheme> _dataConsumerSchemes;

        /// <summary>
        ///     The _dataflows.
        /// </summary>
        private readonly HashSet<IDataflowObject> _dataflows;

        /// <summary>
        ///     The _data provider schemes.
        /// </summary>
        private readonly HashSet<IDataProviderScheme> _dataProviderSchemes;

        /// <summary>
        ///     The _data structures.
        /// </summary>
        private readonly HashSet<IDataStructureObject> _dataStructures;

        /// <summary>
        ///     The _hcls.
        /// </summary>
        private readonly HashSet<IHierarchicalCodelistObject> _hcls;

        /// <summary>
        ///     The _id
        /// </summary>
        private readonly string _id = Guid.NewGuid().ToString();

        /// <summary>
        ///     The _metadataflows.
        /// </summary>
        private readonly HashSet<IMetadataFlow> _metadataflows;

        /// <summary>
        ///     The _metadata structures.
        /// </summary>
        private readonly HashSet<IMetadataStructureDefinitionObject> _metadataStructures;

        /// <summary>
        ///     The _organisation unit schemes.
        /// </summary>
        private readonly HashSet<IOrganisationUnitSchemeObject> _organisationUnitSchemes;

        /// <summary>
        ///     The _processes.
        /// </summary>
        private readonly HashSet<IProcessObject> _processes;

        /// <summary>
        /// The _processesExt
        /// </summary>
        private readonly HashSet<IProcessExtObject> _processesExt;

        /// <summary>
        ///     The _provision agreement.
        /// </summary>
        private readonly HashSet<IProvisionAgreementObject> _provisionAgreement;

        /// <summary>
        ///     The _registrations.
        /// </summary>
        private readonly HashSet<IRegistrationObject> _registrations;

        /// <summary>
        ///     The _reporting taxonomy.
        /// </summary>
        private readonly HashSet<IReportingTaxonomyObject> _reportingTaxonomy;

        /// <summary>
        ///     The _structure set.
        /// </summary>
        private readonly HashSet<IStructureSetObject> _structureSet;

        /// <summary>
        ///     The _subscriptions.
        /// </summary>
        private readonly HashSet<ISubscriptionObject> _subscriptions;

        /// <summary>
        /// The _hierarchies
        /// </summary>
        private readonly HashSet<IHierarchyV30> _hierarchies;
        /// <summary>
        /// The hierarchyAssociations
        /// </summary>
        private readonly HashSet<IHierarchyAssociation> _hierarchyAssociations;

        /// <summary>
        /// The _metadataProviderSchemes
        /// </summary>
        private readonly HashSet<IMetadataProviderScheme> _metadataProviderSchemes;

        /// <summary>
        /// The _metadataProvisionAgreements
        /// </summary>
        private readonly HashSet<IMetadataProvisionAgreement> _metadataProvisionAgreements;

        /// <summary>
        ///  The _representationMaps
        /// </summary>
        private readonly HashSet<IRepresentationMapObject> _representationMaps;

        /// <summary>
        /// The _structureMaps
        /// </summary>
        private readonly HashSet<IStructureMapV3Object> _structureMaps;

        /// <summary>
        ///     The _action.
        /// </summary>
        private DatasetAction _action; // If Header is not available

        /// <summary>
        ///     The _header.
        /// </summary>
        private IHeader _header;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxObjectsImpl" /> class.
        /// </summary>
        public SdmxObjectsImpl()
        {
            _action = DatasetAction.GetFromEnum(DatasetActionEnumType.Information);
            _agencySchemes = new HashSet<IAgencyScheme>();
            _organisationUnitSchemes = new HashSet<IOrganisationUnitSchemeObject>();
            _dataProviderSchemes = new HashSet<IDataProviderScheme>();
            _dataConsumerSchemes = new HashSet<IDataConsumerScheme>();
            _attachmentConstraints = new HashSet<IAttachmentConstraintObject>();
            _contentConstraints = new HashSet<IContentConstraintObject>();
            _categorySchemes = new HashSet<ICategorySchemeObject>();
            _codelists = new HashSet<ICodelistObject>();
            _valueLists = new HashSet<IValueListObject>();
            _geographicCodelists = new HashSet<IGeographicCodelistObject>();
            _geoGridCodelists = new HashSet<IGeoGridCodelistObject>();
            _conceptSchemes = new HashSet<IConceptSchemeObject>();
            _dataflows = new HashSet<IDataflowObject>();
            _hcls = new HashSet<IHierarchicalCodelistObject>();
            _dataStructures = new HashSet<IDataStructureObject>();
            _metadataflows = new HashSet<IMetadataFlow>();
            _metadataStructures = new HashSet<IMetadataStructureDefinitionObject>();
            _processes = new HashSet<IProcessObject>();
            _processesExt = new HashSet<IProcessExtObject>();
            _structureSet = new HashSet<IStructureSetObject>();
            _reportingTaxonomy = new HashSet<IReportingTaxonomyObject>();
            _categorisation = new HashSet<ICategorisationObject>();
            _provisionAgreement = new HashSet<IProvisionAgreementObject>();
            _registrations = new HashSet<IRegistrationObject>();
            _subscriptions = new HashSet<ISubscriptionObject>();
            _hierarchies = new HashSet<IHierarchyV30>();
            _hierarchyAssociations = new HashSet<IHierarchyAssociation>();
            _metadataProviderSchemes = new HashSet<IMetadataProviderScheme>();
            _metadataProvisionAgreements = new HashSet<IMetadataProvisionAgreement>();          
            _structureMaps = new HashSet<IStructureMapV3Object>();
            _representationMaps = new HashSet<IRepresentationMapObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxObjectsImpl" /> class.
        /// </summary>
        /// <param name="action">
        ///     The action.
        /// </param>
        public SdmxObjectsImpl(DatasetAction action)
            : this()
        {
            _action = action;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxObjectsImpl" /> class.
        /// </summary>
        /// <param name="header">
        ///     The header.
        /// </param>
        public SdmxObjectsImpl(IHeader header)
            : this()
        {
            _header = header;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxObjectsImpl" /> class.
        /// </summary>
        /// <param name="header">The header.</param>
        /// <param name="action">The action.</param>
        public SdmxObjectsImpl(IHeader header, DatasetAction action)
            : this()
        {
            _header = header;
            _action = action;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxObjectsImpl" /> class.
        /// </summary>
        /// <param name="header">
        ///     The header.
        /// </param>
        /// <param name="maintainables">
        ///     The maintainables.
        /// </param>
        public SdmxObjectsImpl(IHeader header, IEnumerable<IMaintainableObject> maintainables)
            : this()
        {
            _header = header;
            if (maintainables != null)
            {
                foreach (IMaintainableObject currentMaintainable in maintainables)
                {
                    AddIdentifiable(currentMaintainable);
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxObjectsImpl" /> class.
        /// </summary>
        /// <param name="beans">
        ///     The identifiableObjectCollection.
        /// </param>
        public SdmxObjectsImpl(params ISdmxObjects[] beans)
            : this()
        {
            if (beans != null)
            {
                foreach (ISdmxObjects currentBean in beans)
                {
                    Merge(currentBean);
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxObjectsImpl" /> class.
        /// </summary>
        /// <param name="maintainableObjects">The maintainable objects.</param>
        public SdmxObjectsImpl(params IMaintainableObject[] maintainableObjects)
            : this()
        {
            if (maintainableObjects != null)
            {
                foreach (IMaintainableObject currentMaint in maintainableObjects)
                {
                    AddIdentifiable(currentMaint);
                }
            }
        }

        /// <summary>
        ///     Gets or sets the action.
        /// </summary>
        public DatasetAction Action
        {
            get
            {
                return _action;
            }

            set
            {
                _action = value;
            }
        }

        /// <summary>
        ///     Gets the agencies.
        /// </summary>
        public ISet<IAgency> Agencies
        {
            get
            {
                var agencySet = new HashSet<IAgency>();
                foreach (IAgencyScheme currentAgencyScheme in _agencySchemes)
                {
                    agencySet.AddAll(currentAgencyScheme.Items);
                }

                return agencySet;
            }
        }

        /// <summary>
        ///     Gets the agencies schemes.
        /// </summary>
        public ISet<IAgencyScheme> AgenciesSchemes
        {
            get
            {
                return RetrunSetCreator<IAgencyScheme>.CreateReturnSet(_agencySchemes);
            }
        }

        /// <summary>
        ///     Gets the all maintainables.
        /// </summary>
        public override ISet<IMaintainableObject> AllMaintainables
        {
            get
            {
                var returnSet =
                    new SortedSet<IMaintainableObject>(new MaintainableSortByIdentifiers<IMaintainableObject>());

                foreach (SdmxStructureType currentType in SdmxStructureType.Values)
                {
                    if (currentType.IsMaintainable)
                    {
                        returnSet.AddAll(GetMaintainables(currentType.EnumType));
                    }
                }

                /*  $$$ foreach (SdmxStructureType currentType in SdmxStructureType.Values(SdmxStructureType[])Enum.GetValues(typeof(SdmxStructureType))) {
                    if (currentType.IsMaintainable) {
                        returnSet.AddAll(GetMaintainables(currentType));
                    }
                }*/
                return returnSet;
            }
        }

        /// <summary>
        /// Gets the list of unsorted maintainables without adding them to a SortedSet
        /// </summary>
        /// <returns>An enumeration of all artefacts </returns>
        public IEnumerable<IMaintainableObject> GetUnSortedMaintainables()
        {
            foreach (var maint in _agencySchemes)
            {
                yield return maint;
            }

            foreach (var maint in _attachmentConstraints)
            {
                yield return maint;
            }

            foreach (var maint in _categorisation)
            {
                yield return maint;
            }

            foreach (var maint in _categorySchemes)
            {
                yield return maint;
            }

            foreach (var maint in _codelists)
            {
                yield return maint;
            }

            foreach (var maint in _geographicCodelists)
            {
                yield return maint;
            }

            foreach (var maint in _geoGridCodelists)
            {
                yield return maint;
            }

            foreach (var maint in _valueLists)
            {
                yield return maint;
            }

            foreach (var maint in _conceptSchemes)
            {
                yield return maint;
            }

            foreach (var maint in _contentConstraints)
            {
                yield return maint;
            }

            foreach (var maint in _dataConsumerSchemes)
            {
                yield return maint;
            }

            foreach (var maint in _dataflows)
            {
                yield return maint;
            }

            foreach (var maint in _dataProviderSchemes)
            {
                yield return maint;
            }

            foreach (var maint in _dataStructures)
            {
                yield return maint;
            }

            foreach (var maint in _hcls)
            {
                yield return maint;
            }

            foreach (var maint in _metadataflows)
            {
                yield return maint;
            }

            foreach (var maint in _metadataStructures)
            {
                yield return maint;
            }

            foreach (var maint in _organisationUnitSchemes)
            {
                yield return maint;
            }

            foreach (var maint in _processes)
            {
                yield return maint;
            }

            foreach (var maint in _processesExt)
            {
                yield return maint;
            }

            foreach (var maint in _provisionAgreement)
            {
                yield return maint;
            }

            foreach (var maint in _registrations)
            {
                yield return maint;
            }

            foreach (var maint in _reportingTaxonomy)
            {
                yield return maint;
            }

            foreach (var maint in _structureSet)
            {
                yield return maint;
            }

            foreach (var maint in _subscriptions)
            {
                yield return maint;
            }

            foreach (var maint in _hierarchies)
            {
                yield return maint;
            }

            foreach (var maint in _hierarchyAssociations)
            {
                yield return maint;
            }

            foreach (var maint in _metadataProviderSchemes)
            {
                yield return maint;
            }

            foreach (var maint in _metadataProvisionAgreements)
            {
                yield return maint;
            }

            foreach (var maint in _representationMaps)
            {
                yield return maint;
            }

            foreach (var maint in _structureMaps)
            {
                yield return maint;
            }
        }

        /// <summary>
        ///     Gets the attachment constraints.
        /// </summary>
        public ISet<IAttachmentConstraintObject> AttachmentConstraints
        {
            get
            {
                return RetrunSetCreator<IAttachmentConstraintObject>.CreateReturnSet(_attachmentConstraints);
            }
        }

        /// <summary>
        ///     Gets the categorisations.
        /// </summary>
        public ISet<ICategorisationObject> Categorisations
        {
            get
            {
                return RetrunSetCreator<ICategorisationObject>.CreateReturnSet(_categorisation);
            }
        }

        /// <summary>
        ///     Gets the category schemes.
        /// </summary>
        public ISet<ICategorySchemeObject> CategorySchemes
        {
            get
            {
                return RetrunSetCreator<ICategorySchemeObject>.CreateReturnSet(_categorySchemes);
            }
        }

        /// <summary>
        ///     Gets the codelists.
        /// </summary>
        public ISet<ICodelistObject> Codelists
        {
            get
            {
                return RetrunSetCreator<ICodelistObject>.CreateReturnSet(_codelists);
            }
        }

        /// <summary>
        ///    Gets the GeographicCodelists
        /// </summary>
        public ISet<IGeographicCodelistObject> GeographicCodelists
        {
            get
            {
                return RetrunSetCreator<IGeographicCodelistObject>.CreateReturnSet(_geographicCodelists);
            }
        }

        /// <summary>
        ///    Gets the GeoGridCodelists
        /// </summary>
        public ISet<IGeoGridCodelistObject> GeoGridCodelists
        {
            get
            {
                return RetrunSetCreator<IGeoGridCodelistObject>.CreateReturnSet(_geoGridCodelists);
            }
        }

        /// <summary>
        ///   Gets the ValueLists
        /// </summary>
        public ISet<IValueListObject> ValueLists
        {
            get
            {
                return RetrunSetCreator<IValueListObject>.CreateReturnSet(_valueLists);
            }
        }

        /// <summary>
        ///    Gets the MetadataProviderSchemes
        /// </summary>
        public ISet<IMetadataProviderScheme> MetadataProviderSchemes
        {
            get
            {
                return RetrunSetCreator<IMetadataProviderScheme>.CreateReturnSet(_metadataProviderSchemes);
            }
        }


        /// <summary>
        ///    Gets the MetadataProvisionAgreements
        /// </summary>
        public ISet<IMetadataProvisionAgreement> MetadataProvisionAgreements
        {
            get
            {
                return RetrunSetCreator<IMetadataProvisionAgreement>.CreateReturnSet(_metadataProvisionAgreements);
            }
        }

        /// <summary>
        ///     Gets the concept schemes.
        /// </summary>
        public ISet<IConceptSchemeObject> ConceptSchemes
        {
            get
            {
                return RetrunSetCreator<IConceptSchemeObject>.CreateReturnSet(_conceptSchemes);
            }
        }

        /// <summary>
        ///     Gets the content constraint objects.
        /// </summary>
        public ISet<IContentConstraintObject> ContentConstraintObjects
        {
            get
            {
                return RetrunSetCreator<IContentConstraintObject>.CreateReturnSet(_contentConstraints);
            }
        }

        /// <summary>
        ///     Gets the data consumer schemes.
        /// </summary>
        public ISet<IDataConsumerScheme> DataConsumerSchemes
        {
            get
            {
                return RetrunSetCreator<IDataConsumerScheme>.CreateReturnSet(_dataConsumerSchemes);
            }
        }

        /// <summary>
        ///     Gets the dataflows.
        /// </summary>
        public ISet<IDataflowObject> Dataflows
        {
            get
            {
                return RetrunSetCreator<IDataflowObject>.CreateReturnSet(_dataflows);
            }
        }

        /// <summary>
        ///     Gets the data provider schemes.
        /// </summary>
        public ISet<IDataProviderScheme> DataProviderSchemes
        {
            get
            {
                return RetrunSetCreator<IDataProviderScheme>.CreateReturnSet(_dataProviderSchemes);
            }
        }

        /// <summary>
        ///     Gets the data structures.
        /// </summary>
        public ISet<IDataStructureObject> DataStructures
        {
            get
            {
                return RetrunSetCreator<IDataStructureObject>.CreateReturnSet(_dataStructures);
            }
        }


        /// <summary>
        ///     Gets the structure maps v30
        /// </summary>
        public ISet<IStructureMapV3Object> StructureMaps
        {
            get
            {
                return RetrunSetCreator<IStructureMapV3Object>.CreateReturnSet(_structureMaps);
            }
        }
        /// <summary>
        ///     Gets a value indicating whether there are agency schemes in this container
        /// </summary>
        public bool HasAgenciesSchemes
        {
            get
            {
                return ObjectUtil.ValidCollection(_agencySchemes);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are attachment constraints in this container
        /// </summary>
        public bool HasAttachmentConstraints
        {
            get
            {
                return ObjectUtil.ValidCollection(_attachmentConstraints);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are categorisations in this container
        /// </summary>
        public bool HasCategorisations
        {
            get
            {
                return ObjectUtil.ValidCollection(_categorisation);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are category schemes in this container
        /// </summary>
        public bool HasCategorySchemes
        {
            get
            {
                return ObjectUtil.ValidCollection(_categorySchemes);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are codelists in this container
        /// </summary>
        public bool HasCodelists
        {
            get
            {
                return ObjectUtil.ValidCollection(_codelists);
            }
        }

        /// <summary>
        ///    Gets a value indicating whether there are codelists in this container
        /// </summary>
        public bool HasGeographicCodelists
        {
            get
            {
                return ObjectUtil.ValidCollection(_geographicCodelists);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are concept schemes in this container
        /// </summary>
        public bool HasConceptSchemes
        {
            get
            {
                return ObjectUtil.ValidCollection(_conceptSchemes);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are content constraints in this container
        /// </summary>
        public bool HasContentConstraintBeans
        {
            get
            {
                return ObjectUtil.ValidCollection(_contentConstraints);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are data consumer schemes in this container
        /// </summary>
        public bool HasDataConsumerSchemes
        {
            get
            {
                return ObjectUtil.ValidCollection(_dataConsumerSchemes);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are dataflows in this container
        /// </summary>
        public bool HasDataflows
        {
            get
            {
                return ObjectUtil.ValidCollection(_dataflows);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are data provider schemes in this container
        /// </summary>
        public bool HasDataProviderSchemes
        {
            get
            {
                return ObjectUtil.ValidCollection(_dataProviderSchemes);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are data structures in this container
        /// </summary>
        public bool HasDataStructures
        {
            get
            {
                return ObjectUtil.ValidCollection(_dataStructures);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are codelists in this container
        /// </summary>
        public bool HasHierarchicalCodelists
        {
            get
            {
                return ObjectUtil.ValidCollection(_hcls);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are metadataflows in this container
        /// </summary>
        public bool HasMetadataflows
        {
            get
            {
                return ObjectUtil.ValidCollection(_metadataflows);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are metadata structures in this container
        /// </summary>
        public bool HasMetadataStructures
        {
            get
            {
                return ObjectUtil.ValidCollection(_metadataStructures);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are organisation unit schemes in this container
        /// </summary>
        public bool HasOrganisationUnitSchemes
        {
            get
            {
                return ObjectUtil.ValidCollection(_organisationUnitSchemes);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are processes in this container
        /// </summary>
        public bool HasProcesses
        {
            get
            {
                return ObjectUtil.ValidCollection(_processes);
            }
        }

        /// <summary>
        ///   Gets a value indicating whether there are processes Extend in this container
        /// </summary>
        public bool HasProcessesExt
        {
            get
            {
                return ObjectUtil.ValidCollection(_processesExt);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are provision agreements in this container
        /// </summary>
        public bool HasProvisionAgreements
        {
            get
            {
                return ObjectUtil.ValidCollection(_provisionAgreement);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are reporting taxonomies in this container
        /// </summary>
        public bool HasReportingTaxonomys
        {
            get
            {
                return ObjectUtil.ValidCollection(_reportingTaxonomy);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether there are structure sets in this container
        /// </summary>
        public bool HasStructureSets
        {
            get
            {
                return ObjectUtil.ValidCollection(_structureSet);
            }
        }

        /// <summary>
        ///     Gets or sets the header.
        /// </summary>
        public IHeader Header
        {
            get
            {
                return _header;
            }

            set
            {
                _header = value;
            }
        }

        /// <summary>
        ///     Gets the hierarchical codelists.
        /// </summary>
        public ISet<IHierarchicalCodelistObject> HierarchicalCodelists
        {
            get
            {
                return RetrunSetCreator<IHierarchicalCodelistObject>.CreateReturnSet(_hcls);
            }
        }

        /// <summary>
        ///     Gets the Id
        /// </summary>
        public string Id
        {
            get
            {
                return _id;
            }
        }

        /// <summary>
        ///     Gets the metadataflows.
        /// </summary>
        public ISet<IMetadataFlow> Metadataflows
        {
            get
            {
                return RetrunSetCreator<IMetadataFlow>.CreateReturnSet(_metadataflows);
            }
        }

        /// <summary>
        ///     Gets the metadata structures.
        /// </summary>
        public ISet<IMetadataStructureDefinitionObject> MetadataStructures
        {
            get
            {
                return
                    RetrunSetCreator<IMetadataStructureDefinitionObject>.CreateReturnSet(_metadataStructures);
            }
        }



        /// <summary>
        ///     Gets the mutable objects.
        /// </summary>
        public IMutableObjects MutableObjects
        {
            get
            {
                var returnBeans = new MutableObjectsImpl();
                foreach (IMaintainableObject currentMaint in AllMaintainables)
                {
                    returnBeans.AddIdentifiable(currentMaint.MutableInstance);
                }

                return returnBeans;
            }
        }

        /// <summary>
        ///     Gets the organisation unit schemes.
        /// </summary>
        public ISet<IOrganisationUnitSchemeObject> OrganisationUnitSchemes
        {
            get
            {
                return
                    RetrunSetCreator<IOrganisationUnitSchemeObject>.CreateReturnSet(_organisationUnitSchemes);
            }
        }

        /// <summary>
        ///     Gets the processes.
        /// </summary>
        public ISet<IProcessObject> Processes
        {
            get
            {
                return RetrunSetCreator<IProcessObject>.CreateReturnSet(_processes);
            }
        }

        /// <summary>
        ///     Gets the processes.
        /// </summary>
        public ISet<IProcessExtObject> ProcessesExt
        {
            get
            {
                return RetrunSetCreator<IProcessExtObject>.CreateReturnSet(_processesExt);
            }
        }

        /// <summary>
        ///     Gets the provision agreements.
        /// </summary>
        public ISet<IProvisionAgreementObject> ProvisionAgreements
        {
            get
            {
                return RetrunSetCreator<IProvisionAgreementObject>.CreateReturnSet(_provisionAgreement);
            }
        }

        /// <summary>
        ///     Gets the registrations.
        /// </summary>
        public ISet<IRegistrationObject> Registrations
        {
            get
            {
                return RetrunSetCreator<IRegistrationObject>.CreateReturnSet(_registrations);
            }
        }

        /// <summary>
        ///     Gets the reporting taxonomys.
        /// </summary>
        public ISet<IReportingTaxonomyObject> ReportingTaxonomys
        {
            get
            {
                return RetrunSetCreator<IReportingTaxonomyObject>.CreateReturnSet(_reportingTaxonomy);
            }
        }

        /// <summary>
        ///    Gets the representations maps
        /// </summary>
        public ISet<IRepresentationMapObject> RepresentationMaps
        {
            get
            {
                return RetrunSetCreator<IRepresentationMapObject>.CreateReturnSet(_representationMaps);
            }
        }

        /// <summary>
        ///     Gets the sdmx objects info.
        /// </summary>
        public ISdmxObjectsInfo SdmxObjectsInfo
        {
            get
            {
                var info = new SdmxObjectsInfoImpl();
                var agencyMetadataList = new List<IAgencyMetadata>();
                var allAgencies = new List<string>();

                foreach (IMaintainableObject currentMaint in AllMaintainables)
                {
                    allAgencies.Add(currentMaint.AgencyId);
                }

                foreach (string currentAgencyId in allAgencies)
                {
                    IAgencyMetadata agencyMetadata = new AgencyMetadataImpl(currentAgencyId, this);
                    agencyMetadataList.Add(agencyMetadata);
                }

                info.AgencyMetadata.Clear();
                info.AgencyMetadata.AddAll(agencyMetadataList);
                return info;
            }
        }

        /// <summary>
        ///     Gets the structure sets.
        /// </summary>
        public ISet<IStructureSetObject> StructureSets
        {
            get
            {
                return RetrunSetCreator<IStructureSetObject>.CreateReturnSet(_structureSet);
            }
        }

        /// <summary>
        ///     Gets the subscriptions.
        /// </summary>
        public ISet<ISubscriptionObject> Subscriptions
        {
            get
            {
                return RetrunSetCreator<ISubscriptionObject>.CreateReturnSet(_subscriptions);
            }
        }

        /// <summary>
        ///     Gets the subscriptions.
        /// </summary>
        public ISet<IHierarchyV30> Hierarchies
        {
            get
            {
                return RetrunSetCreator<IHierarchyV30>.CreateReturnSet(_hierarchies);
            }
        }

        /// <summary>
        ///     Gets the subscriptions.
        /// </summary>
        public ISet<IHierarchyAssociation> HierarchyAssociations
        {
            get
            {
                return RetrunSetCreator<IHierarchyAssociation>.CreateReturnSet(_hierarchyAssociations);
            }
        }

        /// <summary>
        ///     The add agency scheme.
        /// </summary>
        /// <param name="obj">
        ///     The obj.
        /// </param>
        public void AddAgencyScheme(IAgencyScheme obj)
        {
            if (obj != null)
            {
                _agencySchemes.Add(obj);
            }
        }
       
        /// <summary>
        ///     The structure map v30.
        /// </summary>
        /// <param name="obj">
        ///     The obj.
        /// </param>
        public void AddStructureMap(IStructureMapV3Object obj)
        {
            if (obj != null)
            {
                _structureMaps.Add(obj);
            }
        }
        /// <summary>
        ///     The add attachment constraint.
        /// </summary>
        /// <param name="attachmentConstraint">
        ///     The agencyScheme.
        /// </param>
        public void AddAttachmentConstraint(IAttachmentConstraintObject attachmentConstraint)
        {
            if (attachmentConstraint != null)
            {
                _attachmentConstraints.Add(attachmentConstraint);
            }
        }

        /// <summary>
        ///     The add categorisation.
        /// </summary>
        /// <param name="categorisation">
        ///     The agencyScheme.
        /// </param>
        public void AddCategorisation(ICategorisationObject categorisation)
        {
            if (categorisation != null)
            {
                _categorisation.Add(categorisation);
            }
        }

        /// <summary>
        ///     The add category scheme.
        /// </summary>
        /// <param name="categoryScheme">
        ///     The agencyScheme.
        /// </param>
        public void AddCategoryScheme(ICategorySchemeObject categoryScheme)
        {
            if (categoryScheme != null)
            {
                _categorySchemes.Add(categoryScheme);
            }
        }

        /// <summary>
        ///     The add codelist.
        /// </summary>
        /// <param name="codelist">
        ///     The agencyScheme.
        /// </param>
        public void AddCodelist(ICodelistObject codelist)
        {
            if (codelist != null)
            {
                _codelists.Add(codelist);
            }
        }

        /// <summary>
        ///    The add valuelist.
        /// </summary>
        /// <param name="valuelist"></param>
        public void AddValuelist(IValueListObject valuelist)
        {
            if (valuelist != null)
            {
                _valueLists.Add(valuelist);
            }
        }

        /// <summary>
        ///     The add geographiccodelist.
        /// </summary>
        /// <param name="geographiccodelist">
        ///     The agencyScheme.
        /// </param>
        public void AddGeographicCodelist(IGeographicCodelistObject geographiccodelist)
        {
            if (geographiccodelist != null)
            {
                _geographicCodelists.Add(geographiccodelist);
            }
        }

        /// <summary>
        ///     The add geoGridcodelist.
        /// </summary>
        /// <param name="geoGridcodelist">
        ///     The agencyScheme.
        /// </param>
        public void AddGeoGridCodelist(IGeoGridCodelistObject geoGridcodelist)
        {
            if (geoGridcodelist != null)
            {
                _geoGridCodelists.Add(geoGridcodelist);
            }
        }

        /// <summary>
        /// Add a metadata Provider Scheme.
        /// </summary>
        /// <param name="metadataProviderScheme">
        ///     The agencyScheme.
        /// </param>
        public void AddMetadataProviderScheme(IMetadataProviderScheme metadataProviderScheme)
        {
            if (metadataProviderScheme != null)
            {
                _metadataProviderSchemes.Add(metadataProviderScheme);
            }
        }

        /// <summary>
        /// Add a metadata Provision Agreement.
        /// </summary>
        /// <param name="metadataProvisionAgreement">
        ///     The agencyScheme.
        /// </param>
        public void AddMetadataProvisionAgreement(IMetadataProvisionAgreement metadataProvisionAgreement)
        {
            if (metadataProvisionAgreement != null)
            {
                _metadataProvisionAgreements.Add(metadataProvisionAgreement);
            }
        }

        /// <summary>
        ///     The add concept scheme.
        /// </summary>
        /// <param name="conceptScheme">
        ///     The agencyScheme.
        /// </param>
        public void AddConceptScheme(IConceptSchemeObject conceptScheme)
        {
            if (conceptScheme != null)
            {
                _conceptSchemes.Add(conceptScheme);
            }
        }

        /// <summary>
        ///     The add content constraint contentConstraint.
        /// </summary>
        /// <param name="contentConstraint">
        ///     The agencyScheme.
        /// </param>
        public void AddContentConstraintObject(IContentConstraintObject contentConstraint)
        {
            if (contentConstraint != null)
            {
                _contentConstraints.Add(contentConstraint);
            }
        }

        /// <summary>
        ///     The add data consumer scheme.
        /// </summary>
        /// <param name="dataConsumerScheme">
        ///     The agencyScheme.
        /// </param>
        public void AddDataConsumerScheme(IDataConsumerScheme dataConsumerScheme)
        {
            if (dataConsumerScheme != null)
            {
                _dataConsumerSchemes.Add(dataConsumerScheme);
            }
        }

        /// <summary>
        ///     The add dataflow.
        /// </summary>
        /// <param name="dataflow">
        ///     The agencyScheme.
        /// </param>
        public void AddDataflow(IDataflowObject dataflow)
        {
            if (dataflow != null)
            {
                _dataflows.Add(dataflow);
            }
        }

        /// <summary>
        ///     The add data provider scheme.
        /// </summary>
        /// <param name="dataProviderScheme">
        ///     The agencyScheme.
        /// </param>
        public void AddDataProviderScheme(IDataProviderScheme dataProviderScheme)
        {
            if (dataProviderScheme != null)
            {
                _dataProviderSchemes.Add(dataProviderScheme);
            }
        }

        /// <summary>
        ///     The add data structure.
        /// </summary>
        /// <param name="dataStructure">
        ///     The agencyScheme.
        /// </param>
        public void AddDataStructure(IDataStructureObject dataStructure)
        {
            if (dataStructure != null)
            {
                _dataStructures.Add(dataStructure);
            }
        }

        /// <summary>
        ///     The add hierarchical codelist.
        /// </summary>
        /// <param name="hierarchicalCodelist">
        ///     The agencyScheme.
        /// </param>
        public void AddHierarchicalCodelist(IHierarchicalCodelistObject hierarchicalCodelist)
        {
            if (hierarchicalCodelist != null)
            {
                _hcls.Add(hierarchicalCodelist);
            }
        }

        /// <summary>
        ///     The add representation map.
        /// </summary>
        /// <param name="representationMap"></param>
        public void AddRepresentationMap(IRepresentationMapObject representationMap)
        {
            if (representationMap != null)
            {
                _representationMaps.Add(representationMap);
            }
        }

        /// <summary>
        ///     The add identifiable.
        /// </summary>
        /// <param name="identifiableObject">
        ///     The agencyScheme.
        /// </param>
        /// <exception cref="ArgumentException">
        ///     Throws ArgumentException
        /// </exception>
        public void AddIdentifiable(IIdentifiableObject identifiableObject)
        {
            if (identifiableObject == null)
            {
                return;
            }

            var agencyScheme = identifiableObject as IAgencyScheme;
            if (agencyScheme != null)
            {
                AddAgencyScheme(agencyScheme);
                return;
            }

            var attachmentConstraintObject = identifiableObject as IAttachmentConstraintObject;
            if (attachmentConstraintObject != null)
            {
                AddAttachmentConstraint(attachmentConstraintObject);
                return;
            }

            var contentConstraintObject = identifiableObject as IContentConstraintObject;
            if (contentConstraintObject != null)
            {
                AddContentConstraintObject(contentConstraintObject);
                return;
            }

            var dataConsumerScheme = identifiableObject as IDataConsumerScheme;
            if (dataConsumerScheme != null)
            {
                AddDataConsumerScheme(dataConsumerScheme);
                return;
            }

            var dataProviderScheme = identifiableObject as IDataProviderScheme;
            if (dataProviderScheme != null)
            {
                AddDataProviderScheme(dataProviderScheme);
                return;
            }

            var categorySchemeObject = identifiableObject as ICategorySchemeObject;
            if (categorySchemeObject != null)
            {
                AddCategoryScheme(categorySchemeObject);
                return;
            }

            var codelistObject = identifiableObject as ICodelistObject;
            if (codelistObject != null)
            {
                AddCodelist(codelistObject);
                return;
            }

            var geographicCodelist = identifiableObject as IGeographicCodelistObject;
            if (geographicCodelist != null)
            {
                AddGeographicCodelist(geographicCodelist);
                return;
            }

            var geoGridCodelist = identifiableObject as IGeoGridCodelistObject;
            if (geoGridCodelist != null)
            {
                AddGeoGridCodelist(geoGridCodelist);
                return;
            }

            var valueList = identifiableObject as IValueListObject;
            if (valueList != null)
            {
                AddValuelist(valueList);
                return;
            }

            var conceptSchemeObject = identifiableObject as IConceptSchemeObject;
            if (conceptSchemeObject != null)
            {
                AddConceptScheme(conceptSchemeObject);
                return;
            }

            var dataflowObject = identifiableObject as IDataflowObject;
            if (dataflowObject != null)
            {
                AddDataflow(dataflowObject);
                return;
            }

            var hierarchicalCodelistObject = identifiableObject as IHierarchicalCodelistObject;
            if (hierarchicalCodelistObject != null)
            {
                AddHierarchicalCodelist(hierarchicalCodelistObject);
                return;
            }

            var hierarchy = identifiableObject as IHierarchyV30;
            if (hierarchy != null)
            {
                AddHierarchy(hierarchy);
                return;
            }

            var hierarchyAssociation = identifiableObject as IHierarchyAssociation;
            if (hierarchyAssociation != null)
            {
                AddHierarchyAssociation(hierarchyAssociation);
                return;
            }

            var dataStructureObject = identifiableObject as IDataStructureObject;
            if (dataStructureObject != null)
            {
                AddDataStructure(dataStructureObject);
                return;
            }

            var metadataFlow = identifiableObject as IMetadataFlow;
            if (metadataFlow != null)
            {
                AddMetadataFlow(metadataFlow);
                return;
            }

            var metadataStructureDefinitionObject = identifiableObject as IMetadataStructureDefinitionObject;
            if (metadataStructureDefinitionObject != null)
            {
                AddMetadataStructure(metadataStructureDefinitionObject);
                return;
            }

            var organisationUnitSchemeObject = identifiableObject as IOrganisationUnitSchemeObject;
            if (organisationUnitSchemeObject != null)
            {
                AddOrganisationUnitScheme(organisationUnitSchemeObject);
                return;
            }

            var structureSetObject = identifiableObject as IStructureSetObject;
            if (structureSetObject != null)
            {
                AddStructureSet(structureSetObject);
                return;
            }

            var processObject = identifiableObject as IProcessObject;
            if (processObject != null)
            {
                AddProcess(processObject);
                return;
            }

            var processExt = identifiableObject as IProcessExtObject;
            if (processExt != null)
            {
                AddProcessExt(processExt);
                return;
            }

            var reportingTaxonomyObject = identifiableObject as IReportingTaxonomyObject;
            if (reportingTaxonomyObject != null)
            {
                AddReportingTaxonomy(reportingTaxonomyObject);
                return;
            }

            var categorisationObject = identifiableObject as ICategorisationObject;
            if (categorisationObject != null)
            {
                AddCategorisation(categorisationObject);
                return;
            }

            var provisionAgreementObject = identifiableObject as IProvisionAgreementObject;
            if (provisionAgreementObject != null)
            {
                AddProvisionAgreement(provisionAgreementObject);
                return;
            }

            var registrationObject = identifiableObject as IRegistrationObject;
            if (registrationObject != null)
            {
                AddRegistration(registrationObject);
                return;
            }

            var subscriptionObject = identifiableObject as ISubscriptionObject;
            if (subscriptionObject != null)
            {
                AddSubscription(subscriptionObject);
                return;
            }

            var metadataProviderScheme = identifiableObject as IMetadataProviderScheme;
            if (metadataProviderScheme != null)
            {
                AddMetadataProviderScheme(metadataProviderScheme);
                return;
            }


            var metadataProvisionAgreement = identifiableObject as IMetadataProvisionAgreement;
            if (metadataProvisionAgreement != null)
            {
                AddMetadataProvisionAgreement(metadataProvisionAgreement);
                return;
            }
           
            var structureMapV3 = identifiableObject as IStructureMapV3Object;
            if (structureMapV3 != null)
            {
                AddStructureMap(structureMapV3);
                return;
            }

            var representationMap = identifiableObject as IRepresentationMapObject;
            if (representationMap != null)
            {
                AddRepresentationMap(representationMap);
                return;
            }

            if (identifiableObject.IdentifiableParent != null)
            {
                AddIdentifiable(identifiableObject.IdentifiableParent);
            }
            else
            {
                throw new ArgumentException("Could not add obj " + identifiableObject.Urn + " to SdmxObjects Container");
            }

        }

        /// <summary>
        ///     The add identifiables.
        /// </summary>
        /// <param name="identifiableObjectCollection">
        ///     The identifiableObjectCollection.
        /// </param>
        /// <typeparam name="T">
        ///     Generic type param
        /// </typeparam>
        /// <exception cref="ArgumentNullException"><paramref name="identifiableObjectCollection"/> is <see langword="null" />.</exception>
        public void AddIdentifiables<T>(IEnumerable<T> identifiableObjectCollection) where T : IIdentifiableObject
        {
            if (identifiableObjectCollection == null)
            {
                throw new ArgumentNullException("identifiableObjectCollection");
            }

            foreach (T identifiable in identifiableObjectCollection)
            {
                AddIdentifiable(identifiable);
            }
        }

        /// <summary>
        ///     The add metadata flow.
        /// </summary>
        /// <param name="metadataFlow">
        ///     The agencyScheme.
        /// </param>
        public void AddMetadataFlow(IMetadataFlow metadataFlow)
        {
            if (metadataFlow != null)
            {
                _metadataflows.Add(metadataFlow);
            }
        }

        /// <summary>
        ///     The add metadata structure.
        /// </summary>
        /// <param name="metadataStructureDefinition">
        ///     The agencyScheme.
        /// </param>
        public void AddMetadataStructure(IMetadataStructureDefinitionObject metadataStructureDefinition)
        {
            if (metadataStructureDefinition != null)
            {
                _metadataStructures.Add(metadataStructureDefinition);
            }
        }

        /// <summary>
        ///     The add organisation unit scheme.
        /// </summary>
        /// <param name="organisationUnitScheme">
        ///     The agencyScheme.
        /// </param>
        public void AddOrganisationUnitScheme(IOrganisationUnitSchemeObject organisationUnitScheme)
        {
            if (organisationUnitScheme != null)
            {
                _organisationUnitSchemes.Add(organisationUnitScheme);
            }
        }

        /// <summary>
        ///     The add process.
        /// </summary>
        /// <param name="process">
        ///     The agencyScheme.
        /// </param>
        public void AddProcess(IProcessObject process)
        {
            if (process != null)
            {
                _processes.Add(process);
            }
        }

        /// <summary>
        ///   The add process extend.
        /// </summary>
        /// <param name="obj"></param>
        public void AddProcessExt(IProcessExtObject obj)
        {
            if (obj != null)
            {
                _processesExt.Add(obj);
            }
        }

        /// <summary>
        ///     The add provision agreement.
        /// </summary>
        /// <param name="bean">
        ///     The agencyScheme.
        /// </param>
        public void AddProvisionAgreement(IProvisionAgreementObject bean)
        {
            if (bean != null)
            {
                _provisionAgreement.Add(bean);
            }
        }

        /// <summary>
        ///     The add registration.
        /// </summary>
        /// <param name="registration">
        ///     The registration.
        /// </param>
        public void AddRegistration(IRegistrationObject registration)
        {
            if (registration != null)
            {
                _registrations.Add(registration);
            }
        }

        /// <summary>
        ///     The add reporting taxonomy.
        /// </summary>
        /// <param name="reportingTaxonomy">
        ///     The agencyScheme.
        /// </param>
        public void AddReportingTaxonomy(IReportingTaxonomyObject reportingTaxonomy)
        {
            if (reportingTaxonomy != null)
            {
                _reportingTaxonomy.Add(reportingTaxonomy);
            }
        }


        public void AddHierarchy(IHierarchyV30 hierarchyV30)
        {
            if (hierarchyV30 != null)
            {
                _hierarchies.Add(hierarchyV30);
            }
        }

        public void AddHierarchyAssociation(IHierarchyAssociation hierarchyAssociation)
        {
            if (hierarchyAssociation != null)
            {
                _hierarchyAssociations.Add(hierarchyAssociation);
            }
        }

        /// <summary>
        ///     The add structure set.
        /// </summary>
        /// <param name="structureSet">
        ///     The agencyScheme.
        /// </param>
        public void AddStructureSet(IStructureSetObject structureSet)
        {
            if (structureSet != null)
            {
                _structureSet.Add(structureSet);
            }
        }

        /// <summary>
        ///     The add subscription.
        /// </summary>
        /// <param name="subscription">
        ///     The subscription.
        /// </param>
        public void AddSubscription(ISubscriptionObject subscription)
        {
            if (subscription != null)
            {
                _subscriptions.Add(subscription);
            }
        }

        /// <summary>
        ///     Gets the agencies.
        /// </summary>
        /// <param name="maintainableRefObject">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IAgency> GetAgencies(IMaintainableRefObject maintainableRefObject)
        {
            return new HashSet<IAgency>(_agencySchemes.SelectMany(scheme => scheme.Items));
        }

        /// <summary>
        ///     Gets the agency schemes in this container that are maintained by the given agency, returns null if no agencies
        ///     exist
        /// </summary>
        /// <param name="agencyId">
        ///     The agency Id.
        /// </param>
        /// <returns>
        ///     The <see cref="IAgencyScheme" />; otherwise null if no agencies exist.
        /// </returns>
        public IAgencyScheme GetAgenciesScheme(string agencyId)
        {
            foreach (IAgencyScheme acyScheme in _agencySchemes)
            {
                if (acyScheme.AgencyId.Equals(agencyId))
                {
                    return acyScheme;
                }
            }

            return null;
        }

        /// <summary>
        ///     Gets the agencies schemes.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IAgencyScheme> GetAgenciesSchemes(IMaintainableRefObject xref)
        {
            return Filter<IAgencyScheme>.FilterSet(_agencySchemes, xref, SdmxStructureEnumType.AgencyScheme);
        }

        /// <summary>
        ///     Gets the all maintainables.
        /// </summary>
        /// <param name="exclude">
        ///     The exclude.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public virtual ISet<IMaintainableObject> GetAllMaintainables(params SdmxStructureEnumType[] exclude)
        {
            var returnSet =
                new SortedSet<IMaintainableObject>(new MaintainableSortByIdentifiers<IMaintainableObject>());
            var enumValues =
                new HashSet<SdmxStructureEnumType>(exclude ?? []);

            foreach (var structureType in SdmxStructureType.MaintainableStructureTypes)
            {
                if (!enumValues.Contains(structureType.EnumType) && structureType.IsMaintainable
                    && structureType.EnumType != SdmxStructureEnumType.MetadataSet)
                {
                    returnSet.AddAll(GetMaintainables(structureType.EnumType));
                }
            }

            return returnSet;
        }

        /// <summary>
        ///     Gets the attachment constraints.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IAttachmentConstraintObject> GetAttachmentConstraints(string agencyId)
        {
            return AgencyFilter<IAttachmentConstraintObject>.FilterSet(agencyId, _attachmentConstraints);
        }

        /// <summary>
        ///     Gets the attachment constraints.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IAttachmentConstraintObject> GetAttachmentConstraints(IMaintainableRefObject xref)
        {
            return
                Filter<IAttachmentConstraintObject>.FilterSet(
                    _attachmentConstraints,
                    xref,
                    SdmxStructureEnumType.AttachmentConstraint);
        }

        /// <summary>
        ///     Gets the categorisations.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<ICategorisationObject> GetCategorisations(string agencyId)
        {
            return AgencyFilter<ICategorisationObject>.FilterSet(agencyId, _categorisation);
        }

        /// <summary>
        ///     Gets the categorisations.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<ICategorisationObject> GetCategorisations(IMaintainableRefObject xref)
        {
            return
                Filter<ICategorisationObject>.FilterSet(
                    _categorisation,
                    xref,
                    SdmxStructureEnumType.Categorisation);
        }

        /// <summary>
        ///     Gets the category schemes.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<ICategorySchemeObject> GetCategorySchemes(string agencyId)
        {
            return AgencyFilter<ICategorySchemeObject>.FilterSet(agencyId, _categorySchemes);
        }

        /// <summary>
        ///     Gets the category schemes.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<ICategorySchemeObject> GetCategorySchemes(IMaintainableRefObject xref)
        {
            return
                Filter<ICategorySchemeObject>.FilterSet(
                    _categorySchemes,
                    xref,
                    SdmxStructureEnumType.CategoryScheme);
        }

        /// <summary>
        ///     Gets the codelists.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<ICodelistObject> GetCodelists(string agencyId)
        {
            return AgencyFilter<ICodelistObject>.FilterSet(agencyId, _codelists);
        }

        /// <summary>
        ///     Gets the codelists.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<ICodelistObject> GetCodelists(IMaintainableRefObject xref)
        {
            return Filter<ICodelistObject>.FilterSet(_codelists, xref, SdmxStructureEnumType.CodeList);
        }

        /// <summary>
        ///     Gets the geoGridCodelists.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IGeoGridCodelistObject> GetGeoGridCodelists(string agencyId)
        {
            return AgencyFilter<IGeoGridCodelistObject>.FilterSet(agencyId, _geoGridCodelists);
        }

        /// <summary>
        ///     Gets the geoGridCodelists.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IGeoGridCodelistObject> GetGeoGridCodelists(IMaintainableRefObject xref)
        {
            return Filter<IGeoGridCodelistObject>.FilterSet(_geoGridCodelists, xref, SdmxStructureEnumType.GeoGridCodeList);
        }

        /// <summary>
        ///     Gets the geographicCodelists.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IGeographicCodelistObject> GetGeographicCodelists(string agencyId)
        {
            return AgencyFilter<IGeographicCodelistObject>.FilterSet(agencyId, _geographicCodelists);
        }


        /// <summary>
        ///     Gets the geographicCodelists.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IGeographicCodelistObject> GetGeographicCodelists(IMaintainableRefObject xref)
        {
            return Filter<IGeographicCodelistObject>.FilterSet(_geographicCodelists, xref, SdmxStructureEnumType.GeographicCodeList);
        }

        /// <summary>
        ///     Gets the concept schemes.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IConceptSchemeObject> GetConceptSchemes(string agencyId)
        {
            return AgencyFilter<IConceptSchemeObject>.FilterSet(agencyId, _conceptSchemes);
        }

        /// <summary>
        ///     Gets the concept schemes.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IConceptSchemeObject> GetConceptSchemes(IMaintainableRefObject xref)
        {
            return Filter<IConceptSchemeObject>.FilterSet(
                _conceptSchemes,
                xref,
                SdmxStructureEnumType.ConceptScheme);
        }

        /// <summary>
        ///     Gets the content constraint objects.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IContentConstraintObject> GetContentConstraintObjects(string agencyId)
        {
            return AgencyFilter<IContentConstraintObject>.FilterSet(agencyId, _contentConstraints);
        }

        /// <summary>
        ///     Gets the content constraint objects.
        /// </summary>
        /// <param name="maintainableRefObject">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IContentConstraintObject> GetContentConstraintObjects(IMaintainableRefObject maintainableRefObject)
        {
            return
                Filter<IContentConstraintObject>.FilterSet(
                    _contentConstraints,
                    maintainableRefObject,
                    SdmxStructureEnumType.ContentConstraint);
        }

        /// <summary>
        ///     Gets all the data consumer scheme in this container that is maintained by the given agency, returns null if no data
        ///     consumer scheme exists
        /// </summary>
        /// <param name="agencyId">
        ///     The agency Id.
        /// </param>
        /// <returns>
        ///     The <see cref="IDataConsumerScheme" /> .
        /// </returns>
        public IDataConsumerScheme GetDataConsumerScheme(string agencyId)
        {
            foreach (IDataConsumerScheme scheme in _dataConsumerSchemes)
            {
                if (scheme.AgencyId.Equals(agencyId))
                {
                    return scheme;
                }
            }

            return null;
        }

        /// <summary>
        ///     Gets the data consumer schemes.
        /// </summary>
        /// <param name="maintainableRefObject">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IDataConsumerScheme> GetDataConsumerSchemes(IMaintainableRefObject maintainableRefObject)
        {
            return
                Filter<IDataConsumerScheme>.FilterSet(
                    _dataConsumerSchemes,
                    maintainableRefObject,
                    SdmxStructureEnumType.DataConsumerScheme);
        }

        /// <summary>
        ///     Gets the dataflows.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IDataflowObject> GetDataflows(string agencyId)
        {
            return AgencyFilter<IDataflowObject>.FilterSet(agencyId, _dataflows);
        }

        /// <summary>
        ///     Gets the dataflows.
        /// </summary>
        /// <param name="maintainableRefObject">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IDataflowObject> GetDataflows(IMaintainableRefObject maintainableRefObject)
        {
            return Filter<IDataflowObject>.FilterSet(
                _dataflows,
                maintainableRefObject,
                SdmxStructureEnumType.Dataflow);
        }

        /// <summary>
        ///     Returns the data provider scheme in this container that are maintained by the given agency, returns an empty set if
        ///     no data provider scheme exist
        /// </summary>
        /// <param name="agencyId">
        ///     The agency Id.
        /// </param>
        /// <returns>
        ///     The <see cref="IDataProviderScheme" /> .
        /// </returns>
        public IDataProviderScheme GetDataProviderScheme(string agencyId)
        {
            foreach (IDataProviderScheme scheme in _dataProviderSchemes)
            {
                if (scheme.AgencyId.Equals(agencyId))
                {
                    return scheme;
                }
            }

            return null;
        }

        /// <summary>
        ///     Gets the data provider schemes.
        /// </summary>
        /// <param name="maintainableRefObject">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IDataProviderScheme> GetDataProviderSchemes(IMaintainableRefObject maintainableRefObject)
        {
            return
                Filter<IDataProviderScheme>.FilterSet(
                    _dataProviderSchemes,
                    maintainableRefObject,
                    SdmxStructureEnumType.DataProviderScheme);
        }

        /// <summary>
        ///     Gets the data structures.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IDataStructureObject> GetDataStructures(string agencyId)
        {
            return AgencyFilter<IDataStructureObject>.FilterSet(agencyId, _dataStructures);
        }

        /// <summary>
        ///     Gets the data structures.
        /// </summary>
        /// <param name="maintainableRefObject">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IDataStructureObject> GetDataStructures(IMaintainableRefObject maintainableRefObject)
        {
            return Filter<IDataStructureObject>.FilterSet(
                _dataStructures,
                maintainableRefObject,
                SdmxStructureEnumType.Dsd);
        }

        /// <summary>
        ///     Gets the hierarchical codelists.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IHierarchicalCodelistObject> GetHierarchicalCodelists(string agencyId)
        {
            return AgencyFilter<IHierarchicalCodelistObject>.FilterSet(agencyId, _hcls);
        }

        /// <summary>
        ///     Gets the hierarchical codelists.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IHierarchicalCodelistObject> GetHierarchicalCodelists(IMaintainableRefObject xref)
        {
            return
                Filter<IHierarchicalCodelistObject>.FilterSet(
                    _hcls,
                    xref,
                    SdmxStructureEnumType.HierarchicalCodelist);
        }

        /// <summary>
        ///     Gets the maintainables.
        /// </summary>
        /// <param name="agency">
        ///     The agency.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IMaintainableObject> GetMaintainables(IAgency agency)
        {
            var returnSet =
                new SortedSet<IMaintainableObject>(new MaintainableSortByIdentifiers<IMaintainableObject>());
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _agencySchemes);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _dataProviderSchemes);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _dataConsumerSchemes);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _categorySchemes);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _codelists);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _geographicCodelists);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _geoGridCodelists);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _valueLists);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _conceptSchemes);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _dataflows);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _hcls);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _dataStructures);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _metadataflows);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _metadataStructures);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _organisationUnitSchemes);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _processes);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _processesExt);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _structureSet);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _reportingTaxonomy);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _categorisation);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _attachmentConstraints);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _contentConstraints);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _registrations);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _subscriptions);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _hierarchies);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _hierarchyAssociations);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _metadataProviderSchemes);
            AddAgencyMaintainedStructuresToSet(returnSet, agency, _metadataProvisionAgreements);
            return returnSet;
        }

        /// <summary>
        ///     Gets the maintainables.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        /// <exception cref="SdmxNotImplementedException">
        ///     <paramref name="structureType" /> is not supported
        /// </exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Big switch statement. It is OK.")]
        public ISet<IMaintainableObject> GetMaintainables(SdmxStructureEnumType structureType)
        {
            var returnSet =
                new SortedSet<IMaintainableObject>(new MaintainableSortByIdentifiers<IMaintainableObject>());
            switch (structureType)
            {
                case SdmxStructureEnumType.AgencyScheme:
                    {
                        returnSet.AddAll(_agencySchemes);
                        break;
                    }

                case SdmxStructureEnumType.DataProviderScheme:
                    {
                        returnSet.AddAll(_dataProviderSchemes);
                        break;
                    }

                case SdmxStructureEnumType.DataConsumerScheme:
                    {
                        returnSet.AddAll(_dataConsumerSchemes);
                        break;
                    }

                case SdmxStructureEnumType.CategoryScheme:
                    {
                        returnSet.AddAll(_categorySchemes);
                        break;
                    }

                case SdmxStructureEnumType.CodeList:
                    {
                        returnSet.AddAll(_codelists);
                        returnSet.AddAll(_geoGridCodelists);
                        returnSet.AddAll(_geographicCodelists);
                        break;
                    }

                case SdmxStructureEnumType.GeoGridCodeList:
                    {
                        returnSet.AddAll(_geoGridCodelists);
                        break;
                    }

                case SdmxStructureEnumType.GeographicCodeList:
                    {
                        returnSet.AddAll(_geographicCodelists);
                        break;
                    }
                case SdmxStructureEnumType.ConceptScheme:
                    {
                        returnSet.AddAll(_conceptSchemes);
                        break;
                    }

                case SdmxStructureEnumType.Dataflow:
                    {
                        returnSet.AddAll(_dataflows);
                        break;
                    }

                case SdmxStructureEnumType.HierarchicalCodelist:
                    {
                        returnSet.AddAll(_hcls);
                        break;
                    }

                case SdmxStructureEnumType.Dsd:
                    {
                        returnSet.AddAll(_dataStructures);
                        break;
                    }

                case SdmxStructureEnumType.MetadataFlow:
                    {
                        returnSet.AddAll(_metadataflows);
                        break;
                    }

                case SdmxStructureEnumType.Msd:
                    {
                        returnSet.AddAll(_metadataStructures);
                        break;
                    }

                case SdmxStructureEnumType.OrganisationUnitScheme:
                    {
                        returnSet.AddAll(_organisationUnitSchemes);
                        break;
                    }

                case SdmxStructureEnumType.Process:
                    {
                        returnSet.AddAll(_processes);
                        break;
                    }

                case SdmxStructureEnumType.ProcessExt:
                    {
                        returnSet.AddAll(_processesExt);
                        break;
                    }

                case SdmxStructureEnumType.StructureSet:
                    {
                        returnSet.AddAll(_structureSet);
                        break;
                    }

                case SdmxStructureEnumType.ReportingTaxonomy:
                    {
                        returnSet.AddAll(_reportingTaxonomy);
                        break;
                    }

                case SdmxStructureEnumType.Categorisation:
                    {
                        returnSet.AddAll(_categorisation);
                        break;
                    }

                case SdmxStructureEnumType.ProvisionAgreement:
                    {
                        returnSet.AddAll(_provisionAgreement);
                        break;
                    }

                case SdmxStructureEnumType.AttachmentConstraint:
                    {
                        returnSet.AddAll(_attachmentConstraints);
                        break;
                    }

                case SdmxStructureEnumType.ContentConstraint:
                case SdmxStructureEnumType.ActualConstraint:
                case SdmxStructureEnumType.AllowedConstraint:
                    {
                        returnSet.AddAll(_contentConstraints);
                        break;
                    }

                case SdmxStructureEnumType.Registration:
                    {
                        returnSet.AddAll(_registrations);
                        break;
                    }

                case SdmxStructureEnumType.Subscription:
                    {
                        returnSet.AddAll(_subscriptions);
                        break;
                    }

                case SdmxStructureEnumType.HierarchyV30:
                    {
                        returnSet.AddAll(_hierarchies);
                        break;
                    }
                case SdmxStructureEnumType.HierarchyAssociation:
                    {
                        returnSet.AddAll(_hierarchyAssociations);
                        break;
                    }

                case SdmxStructureEnumType.MetadataProviderScheme:
                    {
                        returnSet.AddAll(_metadataProviderSchemes);
                        break;
                    }
                case SdmxStructureEnumType.MetadataProvisionAgreement:
                    {
                        returnSet.AddAll(_metadataProvisionAgreements);
                        break;
                    }
                case SdmxStructureEnumType.StructureMapV30:
                    {
                        returnSet.AddAll(_structureMaps);
                        break;
                    }

                case SdmxStructureEnumType.ValueList:
                    {
                        returnSet.AddAll(_valueLists);
                        break;
                    }
                case SdmxStructureEnumType.RepresentationMapV30:
                    {
                        returnSet.AddAll(_representationMaps);
                        break;
                    }

                case SdmxStructureEnumType.MetadataProvider:
                case SdmxStructureEnumType.ConceptSchemeMapV30:
                case SdmxStructureEnumType.CategorySchemeMapV30:
                case SdmxStructureEnumType.OrganisationSchemeMapV30:
                case SdmxStructureEnumType.ReportingTaxonomyMapV30:
                case SdmxStructureEnumType.DataConstraint:
                case SdmxStructureEnumType.MetadataConstraint:
                case SdmxStructureEnumType.MetadataSet:
                    {
                        //TODO: Add to returnSet when interfaces are created
                        break;
                    }

                default:
                    throw new SdmxNotImplementedException(
                        ExceptionCode.ReferenceErrorUnsupportedQueryForStructure,
                        structureType);
            }

            return returnSet;
        }

        /// <summary>
        ///     Gets the metadataflows.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IMetadataFlow> GetMetadataflows(string agencyId)
        {
            return AgencyFilter<IMetadataFlow>.FilterSet(agencyId, _metadataflows);
        }

        /// <summary>
        ///     Gets the metadataflows.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IMetadataFlow> GetMetadataflows(IMaintainableRefObject xref)
        {
            return Filter<IMetadataFlow>.FilterSet(_metadataflows, xref, SdmxStructureEnumType.MetadataFlow);
        }

        /// <summary>
        ///     Gets the metadata structures.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IMetadataStructureDefinitionObject> GetMetadataStructures(string agencyId)
        {
            return AgencyFilter<IMetadataStructureDefinitionObject>.FilterSet(agencyId, _metadataStructures);
        }

        /// <summary>
        ///     Gets the metadata structures.
        /// </summary>
        /// <param name="maintainableRefObject">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IMetadataStructureDefinitionObject> GetMetadataStructures(
            IMaintainableRefObject maintainableRefObject)
        {
            return
                Filter<IMetadataStructureDefinitionObject>.FilterSet(
                    _metadataStructures,
                    maintainableRefObject,
                    SdmxStructureEnumType.Msd);
        }

        /// <summary>
        ///     Gets the organisation unit schemes.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IOrganisationUnitSchemeObject> GetOrganisationUnitSchemes(string agencyId)
        {
            return AgencyFilter<IOrganisationUnitSchemeObject>.FilterSet(agencyId, _organisationUnitSchemes);
        }

        /// <summary>
        ///     Gets the organisation unit schemes.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IOrganisationUnitSchemeObject> GetOrganisationUnitSchemes(IMaintainableRefObject xref)
        {
            return
                Filter<IOrganisationUnitSchemeObject>.FilterSet(
                    _organisationUnitSchemes,
                    xref,
                    SdmxStructureEnumType.OrganisationUnitScheme);
        }

        /// <summary>
        ///     Gets the processes.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IProcessObject> GetProcesses(string agencyId)
        {
            return AgencyFilter<IProcessObject>.FilterSet(agencyId, _processes);
        }

        /// <summary>
        ///     Gets the processes extend.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IProcessExtObject> GetProcessesExt(string agencyId)
        {
            return AgencyFilter<IProcessExtObject>.FilterSet(agencyId, _processesExt);
        }

        /// <summary>
        ///     Gets the processes.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IProcessObject> GetProcesses(IMaintainableRefObject xref)
        {
            return Filter<IProcessObject>.FilterSet(_processes, xref, SdmxStructureEnumType.Process);
        }

        /// <summary>
        ///     Gets the processes extend.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IProcessExtObject> GetProcessesExt(IMaintainableRefObject xref)
        {
            return Filter<IProcessExtObject>.FilterSet(_processesExt, xref, SdmxStructureEnumType.ProcessExt);
        }

        /// <summary>
        ///     Gets the provision agreements.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IMetadataProviderScheme> GetMetadataProviderSchemes(string agencyId)
        {
            return AgencyFilter<IMetadataProviderScheme>.FilterSet(agencyId, _metadataProviderSchemes);
        }

        /// <summary>
        ///    Gets the provision agreements.
        /// </summary>
        /// <param name="xref"></param>
        /// <returns></returns>
        public ISet<IMetadataProviderScheme> GetMetadataProviderSchemes(IMaintainableRefObject xref)
        {
            return
                Filter<IMetadataProviderScheme>.FilterSet(
                    _metadataProviderSchemes,
                    xref,
                    SdmxStructureEnumType.MetadataProviderScheme);
        }

        /// <summary>
        ///     Gets the provision agreements.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IProvisionAgreementObject> GetProvisionAgreements(string agencyId)
        {
            return AgencyFilter<IProvisionAgreementObject>.FilterSet(agencyId, _provisionAgreement);
        }

        /// <summary>
        ///     Gets the provision agreements.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IProvisionAgreementObject> GetProvisionAgreements(IMaintainableRefObject xref)
        {
            return
                Filter<IProvisionAgreementObject>.FilterSet(
                    _provisionAgreement,
                    xref,
                    SdmxStructureEnumType.ProvisionAgreement);
        }

        /// <summary>
        ///     Gets the registrations.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IRegistrationObject> GetRegistrations(string agencyId)
        {
            return AgencyFilter<IRegistrationObject>.FilterSet(agencyId, _registrations);
        }

        /// <summary>
        ///     Gets the registrations.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IRegistrationObject> GetRegistrations(IMaintainableRefObject xref)
        {
            return Filter<IRegistrationObject>.FilterSet(
                _registrations,
                xref,
                SdmxStructureEnumType.Registration);
        }

        /// <summary>
        ///     Gets the reporting taxonomys.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IReportingTaxonomyObject> GetReportingTaxonomys(string agencyId)
        {
            return AgencyFilter<IReportingTaxonomyObject>.FilterSet(agencyId, _reportingTaxonomy);
        }

        /// <summary>
        ///     Gets the reporting taxonomys.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IReportingTaxonomyObject> GetReportingTaxonomys(IMaintainableRefObject xref)
        {
            return
                Filter<IReportingTaxonomyObject>.FilterSet(
                    _reportingTaxonomy,
                    xref,
                    SdmxStructureEnumType.ReportingTaxonomy);
        }

        /// <summary>
        ///     Gets the structure sets.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IStructureSetObject> GetStructureSets(string agencyId)
        {
            return AgencyFilter<IStructureSetObject>.FilterSet(agencyId, _structureSet);
        }

        /// <summary>
        ///     Gets the structure sets.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<IStructureSetObject> GetStructureSets(IMaintainableRefObject xref)
        {
            return Filter<IStructureSetObject>.FilterSet(
                _structureSet,
                xref,
                SdmxStructureEnumType.StructureSet);
        }

        /// <summary>
        ///     Gets the subscriptions.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<ISubscriptionObject> GetSubscriptions(string agencyId)
        {
            return AgencyFilter<ISubscriptionObject>.FilterSet(agencyId, _subscriptions);
        }

        /// <summary>
        ///     Gets the subscriptions.
        /// </summary>
        /// <param name="xref">
        ///     The <see cref="IMaintainableRefObject" />..
        /// </param>
        /// <returns>
        ///     A copy of the set of requested objects
        /// </returns>
        public ISet<ISubscriptionObject> GetSubscriptions(IMaintainableRefObject xref)
        {
            return Filter<ISubscriptionObject>.FilterSet(
                _subscriptions,
                xref,
                SdmxStructureEnumType.Subscription);
        }

        /// <summary>
        ///     The has registrations.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool HasRegistrations()
        {
            return _registrations.Count > 0;
        }

        /// <summary>
        ///     The has structures.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool HasStructures()
        {
            return
                GetAllMaintainables(SdmxStructureEnumType.Registration, SdmxStructureEnumType.Subscription).Count
                > 0;
        }

        /// <summary>
        ///     The has subscriptions.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public bool HasSubscriptions()
        {
            return _subscriptions.Count > 0;
        }

        /// <summary>
        ///     The merge.
        /// </summary>
        /// <param name="sdmxObjects">
        ///     The sdmx objects.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="sdmxObjects"/> is <see langword="null" />.</exception>
        public void Merge(ISdmxObjects sdmxObjects)
        {
            if (sdmxObjects == null)
            {
                throw new ArgumentNullException("sdmxObjects");
            }

            if (sdmxObjects.Header != null)
            {
                _header = sdmxObjects.Header;
            }

            if (sdmxObjects.Action != null)
            {
                _action = sdmxObjects.Action;
            }

            // ADD
            _agencySchemes.UnionWith(sdmxObjects.AgenciesSchemes);
            _attachmentConstraints.UnionWith(sdmxObjects.AttachmentConstraints);
            _contentConstraints.UnionWith(sdmxObjects.ContentConstraintObjects);
            _dataConsumerSchemes.UnionWith(sdmxObjects.DataConsumerSchemes);
            _dataProviderSchemes.UnionWith(sdmxObjects.DataProviderSchemes);
            _categorySchemes.UnionWith(sdmxObjects.CategorySchemes);
            _codelists.UnionWith(sdmxObjects.Codelists);
            _geographicCodelists.UnionWith(sdmxObjects.GeographicCodelists);
            _geoGridCodelists.UnionWith(sdmxObjects.GeoGridCodelists);
            _valueLists.UnionWith(sdmxObjects.ValueLists);
            _conceptSchemes.UnionWith(sdmxObjects.ConceptSchemes);
            _dataflows.UnionWith(sdmxObjects.Dataflows);
            _hcls.UnionWith(sdmxObjects.HierarchicalCodelists);
            _dataStructures.UnionWith(sdmxObjects.DataStructures);
            _metadataflows.UnionWith(sdmxObjects.Metadataflows);
            _metadataStructures.UnionWith(sdmxObjects.MetadataStructures);
            _organisationUnitSchemes.UnionWith(sdmxObjects.OrganisationUnitSchemes);
            _processes.UnionWith(sdmxObjects.Processes);
            _processesExt.UnionWith(sdmxObjects.ProcessesExt);
            _structureSet.UnionWith(sdmxObjects.StructureSets);
            _reportingTaxonomy.UnionWith(sdmxObjects.ReportingTaxonomys);
            _categorisation.UnionWith(sdmxObjects.Categorisations);
            _provisionAgreement.UnionWith(sdmxObjects.ProvisionAgreements);
            _registrations.UnionWith(sdmxObjects.Registrations);
            _subscriptions.UnionWith(sdmxObjects.Subscriptions);
            _hierarchyAssociations.UnionWith(sdmxObjects.HierarchyAssociations);
            _hierarchies.UnionWith(sdmxObjects.Hierarchies);
            _metadataProviderSchemes.UnionWith(sdmxObjects.MetadataProviderSchemes);
            _metadataProvisionAgreements.UnionWith(sdmxObjects.MetadataProvisionAgreements);
            _representationMaps.UnionWith(sdmxObjects.RepresentationMaps);
        }

        /// <summary>
        ///     The remove agency scheme.
        /// </summary>
        /// <param name="agencyScheme">
        ///     The agencyScheme.
        /// </param>
        public void RemoveAgencyScheme(IAgencyScheme agencyScheme)
        {
            _agencySchemes.Remove(agencyScheme);
        }

        /// <summary>
        ///     The remove attachment constraint contentConstraint.
        /// </summary>
        /// <param name="attachmentConstraint">
        ///     The agencyScheme.
        /// </param>
        public void RemoveAttachmentConstraintObject(IAttachmentConstraintObject attachmentConstraint)
        {
            _attachmentConstraints.Remove(attachmentConstraint);
        }

        /// <summary>
        ///     The remove categorisation.
        /// </summary>
        /// <param name="categorisation">
        ///     The agencyScheme.
        /// </param>
        public void RemoveCategorisation(ICategorisationObject categorisation)
        {
            _categorisation.Remove(categorisation);
        }

        /// <summary>
        ///     The remove category scheme.
        /// </summary>
        /// <param name="categoryScheme">
        ///     The agencyScheme.
        /// </param>
        public void RemoveCategoryScheme(ICategorySchemeObject categoryScheme)
        {
            _categorySchemes.Remove(categoryScheme);
        }

        /// <summary>
        ///     The remove codelist.
        /// </summary>
        /// <param name="codelistObject">
        ///     The agencyScheme.
        /// </param>
        public void RemoveCodelist(ICodelistObject codelistObject)
        {
            _codelists.Remove(codelistObject);
        }

        /// <summary>
        ///     The remove geographiccodelist.
        /// </summary>
        /// <param name="geographicCodelists">
        ///     The agencyScheme.
        /// </param>
        public void RemoveGeographicCodelist(IGeographicCodelistObject geographicCodelists)
        {
            _geographicCodelists.Remove(geographicCodelists);
        }

        /// <summary>
        ///     The remove geogridCodelists.
        /// </summary>
        /// <param name="geogridCodelists">
        ///     The agencyScheme.
        /// </param>
        public void RemoveGeoGridCodelist(IGeoGridCodelistObject geogridCodelists)
        {
            _geoGridCodelists.Remove(geogridCodelists);
        }

        /// <summary>
        ///     The remove concept scheme.
        /// </summary>
        /// <param name="conceptScheme">
        ///     The agencyScheme.
        /// </param>
        public void RemoveConceptScheme(IConceptSchemeObject conceptScheme)
        {
            _conceptSchemes.Remove(conceptScheme);
        }

        /// <summary>
        ///     The remove content constraint contentConstraint.
        /// </summary>
        /// <param name="contentConstraint">
        ///     The agencyScheme.
        /// </param>
        public void RemoveContentConstraintObject(IContentConstraintObject contentConstraint)
        {
            _contentConstraints.Remove(contentConstraint);
        }

        /// <summary>
        ///     The remove data consumer scheme.
        /// </summary>
        /// <param name="dataConsumerScheme">
        ///     The agencyScheme.
        /// </param>
        public void RemoveDataConsumerScheme(IDataConsumerScheme dataConsumerScheme)
        {
            _dataConsumerSchemes.Remove(dataConsumerScheme);
        }

        /// <summary>
        ///     The remove dataflow.
        /// </summary>
        /// <param name="dataflowObject">
        ///     The agencyScheme.
        /// </param>
        public void RemoveDataflow(IDataflowObject dataflowObject)
        {
            _dataflows.Remove(dataflowObject);
        }

        /// <summary>
        ///     The remove data provider scheme.
        /// </summary>
        /// <param name="dataProviderScheme">
        ///     The agencyScheme.
        /// </param>
        public void RemoveDataProviderScheme(IDataProviderScheme dataProviderScheme)
        {
            _dataProviderSchemes.Remove(dataProviderScheme);
        }

        /// <summary>
        ///     The remove data structure.
        /// </summary>
        /// <param name="dataStructureObject">
        ///     The agencyScheme.
        /// </param>
        public void RemoveDataStructure(IDataStructureObject dataStructureObject)
        {
            _dataStructures.Remove(dataStructureObject);
        }

        /// <summary>
        ///     The remove hierarchical codelist.
        /// </summary>
        /// <param name="hierarchicalCodelistObject">
        ///     The agencyScheme.
        /// </param>
        public void RemoveHierarchicalCodelist(IHierarchicalCodelistObject hierarchicalCodelistObject)
        {
            _hcls.Remove(hierarchicalCodelistObject);
        }

        /// <summary>
        ///     The remove hierarchy.
        /// </summary>
        /// <param name="hierarchy"></param>
        public void RemoveHierarchy(IHierarchyV30 hierarchy)
        {
            _hierarchies.Remove(hierarchy);
        }

        /// <summary>
        ///     The remove representation map
        /// </summary>
        /// <param name="representationMap"></param>
        public void RemoveRepresentationMap(IRepresentationMapObject representationMap)
        {
            _representationMaps.Remove(representationMap);
        }

        /// <summary>
        ///   The remove metadata provider scheme
        /// </summary>
        /// <param name="metadataProviderScheme"></param>
        public void RemoveMetadataProviderScheme(IMetadataProviderScheme metadataProviderScheme)
        {
            _metadataProviderSchemes.Remove(metadataProviderScheme);
        }

        /// <summary>
        ///     The remove maintainable.
        /// </summary>
        /// <param name="maintainableObject">
        ///     The agencyScheme.
        /// </param>
        public void RemoveMaintainable(IMaintainableObject maintainableObject)
        {
            var agencyScheme = maintainableObject as IAgencyScheme;
            if (agencyScheme != null)
            {
                RemoveAgencyScheme(agencyScheme);
                return;
            }

            var attachmentConstraintObject = maintainableObject as IAttachmentConstraintObject;
            if (attachmentConstraintObject != null)
            {
                RemoveAttachmentConstraintObject(attachmentConstraintObject);
                return;
            }

            var contentConstraintObject = maintainableObject as IContentConstraintObject;
            if (contentConstraintObject != null)
            {
                RemoveContentConstraintObject(contentConstraintObject);
                return;
            }

            var dataConsumerScheme = maintainableObject as IDataConsumerScheme;
            if (dataConsumerScheme != null)
            {
                RemoveDataConsumerScheme(dataConsumerScheme);
                return;
            }

            var dataProviderScheme = maintainableObject as IDataProviderScheme;
            if (dataProviderScheme != null)
            {
                RemoveDataProviderScheme(dataProviderScheme);
                return;
            }

            var categorySchemeObject = maintainableObject as ICategorySchemeObject;
            if (categorySchemeObject != null)
            {
                RemoveCategoryScheme(categorySchemeObject);
                return;
            }

            var codelistObject = maintainableObject as ICodelistObject;
            if (codelistObject != null)
            {
                RemoveCodelist(codelistObject);
                return;
            }

            var conceptSchemeObject = maintainableObject as IConceptSchemeObject;
            if (conceptSchemeObject != null)
            {
                RemoveConceptScheme(conceptSchemeObject);
                return;
            }

            var dataflowObject = maintainableObject as IDataflowObject;
            if (dataflowObject != null)
            {
                RemoveDataflow(dataflowObject);
                return;
            }

            var hierarchicalCodelistObject = maintainableObject as IHierarchicalCodelistObject;
            if (hierarchicalCodelistObject != null)
            {
                RemoveHierarchicalCodelist(hierarchicalCodelistObject);
                return;
            }

            var hierarchy = maintainableObject as IHierarchyV30;
            if (hierarchy != null)
            {
                RemoveHierarchy(hierarchy);
            }

            var dataStructureObject = maintainableObject as IDataStructureObject;
            if (dataStructureObject != null)
            {
                RemoveDataStructure(dataStructureObject);
                return;
            }

            var metadataFlow = maintainableObject as IMetadataFlow;
            if (metadataFlow != null)
            {
                RemoveMetadataFlow(metadataFlow);
                return;
            }

            var metadataStructureDefinitionObject = maintainableObject as IMetadataStructureDefinitionObject;
            if (metadataStructureDefinitionObject != null)
            {
                RemoveMetadataStructure(metadataStructureDefinitionObject);
                return;
            }

            var metadataProvisionAgreementObject = maintainableObject as IMetadataProvisionAgreement;
            if (metadataProvisionAgreementObject != null)
            {
                RemoveMetadataProvisionAgreement(metadataProvisionAgreementObject);
                return;
            }

            var organisationUnitSchemeObject = maintainableObject as IOrganisationUnitSchemeObject;
            if (organisationUnitSchemeObject != null)
            {
                RemoveOrganisationUnitScheme(organisationUnitSchemeObject);
                return;
            }

            var structureSetObject = maintainableObject as IStructureSetObject;
            if (structureSetObject != null)
            {
                RemoveStructureSet(structureSetObject);
                return;
            }

            var processObject = maintainableObject as IProcessObject;
            if (processObject != null)
            {
                RemoveProcess(processObject);
                return;
            }

            var reportingTaxonomyObject = maintainableObject as IReportingTaxonomyObject;
            if (reportingTaxonomyObject != null)
            {
                RemoveReportingTaxonomy(reportingTaxonomyObject);
                return;
            }

            var categorisationObject = maintainableObject as ICategorisationObject;
            if (categorisationObject != null)
            {
                RemoveCategorisation(categorisationObject);
                return;
            }

            var provisionAgreementObject = maintainableObject as IProvisionAgreementObject;
            if (provisionAgreementObject != null)
            {
                RemoveProvisionAgreement(provisionAgreementObject);
                return;
            }

            var registrationObject = maintainableObject as IRegistrationObject;
            if (registrationObject != null)
            {
                RemoveRegistration(registrationObject);
                return;
            }

            var subscriptionObject = maintainableObject as ISubscriptionObject;
            if (subscriptionObject != null)
            {
                RemoveSubscription(subscriptionObject);
            }

            var representationMap = maintainableObject as IRepresentationMapObject;
            if (representationMap != null)
            {
                RemoveRepresentationMap(representationMap);
            }
        }

        /// <summary>
        ///     The remove metadata flow.
        /// </summary>
        /// <param name="metadataFlow">
        ///     The agencyScheme.
        /// </param>
        public void RemoveMetadataFlow(IMetadataFlow metadataFlow)
        {
            _metadataflows.Remove(metadataFlow);
        }

        /// <summary>
        ///     The remove metadata structure.
        /// </summary>
        /// <param name="metadataStructureDefinition">
        ///     The agencyScheme.
        /// </param>
        public void RemoveMetadataStructure(IMetadataStructureDefinitionObject metadataStructureDefinition)
        {
            _metadataStructures.Remove(metadataStructureDefinition);
        }

        /// <summary>
        ///    The remove metadata provision agreement
        /// </summary>
        /// <param name="metadataProvisionAgreement"></param>
        public void RemoveMetadataProvisionAgreement(IMetadataProvisionAgreement metadataProvisionAgreement)
        {
            _metadataProvisionAgreements.Remove(metadataProvisionAgreement);
        }

        /// <summary>
        ///     The remove organisation unit scheme.
        /// </summary>
        /// <param name="organisationUnitScheme">
        ///     The agencyScheme.
        /// </param>
        public void RemoveOrganisationUnitScheme(IOrganisationUnitSchemeObject organisationUnitScheme)
        {
            _organisationUnitSchemes.Remove(organisationUnitScheme);
        }

        /// <summary>
        ///     The remove process.
        /// </summary>
        /// <param name="process">
        ///     The agencyScheme.
        /// </param>
        public void RemoveProcess(IProcessObject process)
        {
            _processes.Remove(process);
        }

        /// <summary>
        ///     The remove process extend.
        /// </summary>
        /// <param name="process">
        ///     The agencyScheme.
        /// </param>
        public void RemoveProcessExt(IProcessExtObject process)
        {
            _processesExt.Remove(process);
        }

        /// <summary>
        ///     The remove provision agreement.
        /// </summary>
        /// <param name="provisionAgreement">
        ///     The agencyScheme.
        /// </param>
        public void RemoveProvisionAgreement(IProvisionAgreementObject provisionAgreement)
        {
            _provisionAgreement.Remove(provisionAgreement);
        }

        /// <summary>
        ///     The remove registration.
        /// </summary>
        /// <param name="registration">
        ///     The registration.
        /// </param>
        public void RemoveRegistration(IRegistrationObject registration)
        {
            _registrations.Remove(registration);
        }

        /// <summary>
        ///     The remove reporting taxonomy.
        /// </summary>
        /// <param name="reportingTaxonomy">
        ///     The agencyScheme.
        /// </param>
        public void RemoveReportingTaxonomy(IReportingTaxonomyObject reportingTaxonomy)
        {
            _reportingTaxonomy.Remove(reportingTaxonomy);
        }

        /// <summary>
        ///     The remove structure set.
        /// </summary>
        /// <param name="structureSet">
        ///     The agencyScheme.
        /// </param>
        public void RemoveStructureSet(IStructureSetObject structureSet)
        {
            _structureSet.Remove(structureSet);
        }

        /// <summary>
        ///     The remove subscription.
        /// </summary>
        /// <param name="subscription">
        ///     The subscription.
        /// </param>
        public void RemoveSubscription(ISubscriptionObject subscription)
        {
            _subscriptions.Remove(subscription);
        }

        /// <summary>
        /// remove hierarchy association
        /// </summary>
        /// <param name="hierarchyAssociation"></param>
        public void RemoveHierarchyAssociation(IHierarchyAssociation hierarchyAssociation)
        {
            _hierarchyAssociations.Remove(hierarchyAssociation);
        }
        /// <summary>
        ///     The add agency maintained structures to set.
        /// </summary>
        /// <param name="toAdd">
        ///     The to add.
        /// </param>
        /// <param name="agency">
        ///     The agency.
        /// </param>
        /// <param name="walkSet">
        ///     The walk set.
        /// </param>
        /// <typeparam name="T">
        ///     Generic type param
        /// </typeparam>
        private static void AddAgencyMaintainedStructuresToSet<T>(
            SortedSet<IMaintainableObject> toAdd,
            IAgency agency,
            IEnumerable<T> walkSet) where T : IMaintainableObject
        {
            foreach (T currentMaint in walkSet)
            {
                if (currentMaint.Id.Equals(agency.Id))
                {
                    toAdd.Add(currentMaint);
                }
            }
        }

        /// <summary>
        ///     The agency filter.
        /// </summary>
        /// <typeparam name="T">
        ///     Generic type param
        /// </typeparam>
        private static class AgencyFilter<T>
            where T : IMaintainableObject
        {
            /// <summary>
            ///     The filter set.
            /// </summary>
            /// <param name="agencyId">
            ///     The agency id.
            /// </param>
            /// <param name="walkSet">
            ///     The walk set.
            /// </param>
            /// <returns>
            ///     A copy of the set of requested objects
            /// </returns>
            public static SortedSet<T> FilterSet(string agencyId, IEnumerable<T> walkSet)
            {
                var returnSet = new SortedSet<T>(new MaintainableSortByIdentifiers<T>());

                foreach (T currentMaint in walkSet)
                {
                    if (currentMaint.AgencyId.Equals(agencyId))
                    {
                        returnSet.Add(currentMaint);
                    }
                }

                return returnSet;
            }
        }

        /// <summary>
        ///     The filter.
        /// </summary>
        /// <typeparam name="T">
        ///     Generic type param
        /// </typeparam>
        private static class Filter<T>
            where T : IMaintainableObject
        {
            /// <summary>
            ///     The filter set.
            /// </summary>
            /// <param name="input">
            ///     The input.
            /// </param>
            /// <param name="maintainableRefObject">
            ///     The <see cref="IMaintainableRefObject" />..
            /// </param>
            /// <param name="structureType">The <see cref="SdmxSchemaEnumType"/>.</param>
            /// <returns>
            ///     A copy of the set of requested objects
            /// </returns>
            public static SortedSet<T> FilterSet(IEnumerable<T> input, IMaintainableRefObject maintainableRefObject, SdmxStructureEnumType structureType)
            {
                var returnSet = new SortedSet<T>(new MaintainableSortByIdentifiers<T>());
                if (maintainableRefObject == null)
                {
                    returnSet.AddAll(input);
                    return returnSet;
                }

                var structureReference = new StructureReferenceImpl(
                    maintainableRefObject,
                    structureType);

                foreach (T currentInput in input)
                {
                    if (structureReference.IsMatch(currentInput))
                    {
                        returnSet.Add(currentInput);
                    }
                }

                return returnSet;
            }
        }

        /// <summary>
        ///     The retrun set creator.
        /// </summary>
        /// <typeparam name="T">
        ///     Generic type param
        /// </typeparam>
        private static class RetrunSetCreator<T>
            where T : IMaintainableObject
        {
            /// <summary>
            ///     The create return set.
            /// </summary>
            /// <param name="immutableSet">
            ///     The immutable set.
            /// </param>
            /// <returns>
            ///     A copy of the set of requested objects
            /// </returns>
            public static SortedSet<T> CreateReturnSet(IEnumerable<T> immutableSet)
            {
                var returnSet = new SortedSet<T>(new MaintainableSortByIdentifiers<T>());
                returnSet.AddAll(immutableSet);
                return returnSet;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public List<IStructureReference> UnresolvedCrossReferences
        {
            get
            {
                //get all cross references needed
                var crossReferences = new List<IStructureReference>();
                var unresolvedCrossReferences = new List<IStructureReference>();
                foreach (var sdmxObject in GetAllMaintainables())
                {
                    foreach (var crossReference in sdmxObject.CrossReferences)
                    {
                        var crossRef = new StructureReferenceImpl(crossReference.MaintainableReference, crossReference.MaintainableStructureEnumType);
                        if (!crossReferences.Contains(crossRef))
                        {
                            crossReferences.Add(crossRef);
                        }
                    }
                }

                if (crossReferences.Count > 0)
                {
                    foreach (var crossReference in crossReferences)
                    {
                        var found = false;
                        foreach (var maintanable in GetMaintainables(crossReference.MaintainableStructureEnumType))
                        {
                            if (maintanable.AsReference.Equals(crossReference))
                            {
                                found = true;
                                break;
                            }
                        }
                        if (!found)
                        {
                            unresolvedCrossReferences.Add(crossReference);
                        }
                    }
                }

                return unresolvedCrossReferences;
            }
        }

        /// <summary>
        /// Returns a list of Parents with missing cross references
        /// </summary>
        public List<IStructureReference> ParentsWithUnresolvedCrossReferences
        {
            get
            {
                //get all cross references needed
                var parents = new List<IStructureReference>();
                foreach (var sdmxObject in GetAllMaintainables())
                {
                    foreach (var crossReference in sdmxObject.CrossReferences)
                    {
                        var crossRef = new StructureReferenceImpl(crossReference.MaintainableReference, crossReference.MaintainableStructureEnumType);
                        if (!parents.Contains(sdmxObject.AsReference) && !GetAllMaintainables().Any(x => x.AsReference.Equals(crossRef)))
                        {
                            parents.Add(sdmxObject.AsReference);
                        }
                    }
                }

                return parents;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="sdmxStandard"></param>
        /// <returns></returns>
        public ISdmxObjects UpdateSdmxStandard(SdmxStandard sdmxStandard)
        {
            var maintainables = GetAllMaintainables();
            if (maintainables.Any())
            {
                foreach (var structure in maintainables)
                {
                    structure.SdmxVersion = sdmxStandard;
                }
            }
            return this;
        }
       
    }
}