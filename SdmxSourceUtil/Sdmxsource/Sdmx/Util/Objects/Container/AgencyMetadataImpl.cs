// -----------------------------------------------------------------------
// <copyright file="AgencyMetadataImpl.cs" company="EUROSTAT">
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
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Util.Extensions;

namespace Org.Sdmxsource.Sdmx.Util.Objects.Container
{
    /// <summary>
    ///     The agency metadata impl.
    /// </summary>
    [Serializable]
    public class AgencyMetadataImpl : IAgencyMetadata
    {
        /// <summary>
        ///     The _structure map.
        /// </summary>
        private readonly Dictionary<SdmxStructureEnumType, int> _structureMap;

        /// <summary>
        ///     The _agency id.
        /// </summary>
        private string _agencyId;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AgencyMetadataImpl" /> class.
        /// </summary>
        public AgencyMetadataImpl()
        {
            _structureMap = new Dictionary<SdmxStructureEnumType, int>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AgencyMetadataImpl" /> class.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <param name="objects">
        ///     The objects.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="objects"/> is <see langword="null" />.</exception>
        public AgencyMetadataImpl(string agencyId, ISdmxObjects objects)
        {
            if (objects == null)
            {
                throw new ArgumentNullException("objects");
            }

            _structureMap = new Dictionary<SdmxStructureEnumType, int>();
            _agencyId = agencyId;
            _structureMap.Add(
                SdmxStructureEnumType.AgencyScheme, 
                objects.GetAgenciesScheme(agencyId) == null ? 0 : 1);
            _structureMap.Add(
                SdmxStructureEnumType.AttachmentConstraint, 
                objects.GetAttachmentConstraints(agencyId).Count);
            _structureMap.Add(
                SdmxStructureEnumType.ContentConstraint, 
                objects.GetContentConstraintObjects(agencyId).Count);
            _structureMap.Add(
                SdmxStructureEnumType.DataProviderScheme, 
                objects.GetDataProviderScheme(agencyId) == null ? 0 : 1);
            _structureMap.Add(
                SdmxStructureEnumType.DataConsumerScheme, 
                objects.GetDataConsumerScheme(agencyId) == null ? 0 : 1);
            _structureMap.Add(
                SdmxStructureEnumType.OrganisationUnitScheme, 
                objects.GetOrganisationUnitSchemes(agencyId).Count);
            _structureMap.Add(SdmxStructureEnumType.Categorisation, objects.GetCategorisations(agencyId).Count);
            _structureMap.Add(SdmxStructureEnumType.Dataflow, objects.GetDataflows(agencyId).Count);
            _structureMap.Add(SdmxStructureEnumType.MetadataFlow, objects.GetMetadataflows(agencyId).Count);
            _structureMap.Add(SdmxStructureEnumType.CategoryScheme, objects.GetCategorySchemes(agencyId).Count);
            _structureMap.Add(SdmxStructureEnumType.ConceptScheme, objects.GetConceptSchemes(agencyId).Count);
            _structureMap.Add(SdmxStructureEnumType.CodeList, objects.GetCodelists(agencyId).Count);
            _structureMap.Add(
                SdmxStructureEnumType.HierarchicalCodelist, 
                objects.GetHierarchicalCodelists(agencyId).Count);
            _structureMap.Add(SdmxStructureEnumType.Msd, objects.GetMetadataStructures(agencyId).Count);
            _structureMap.Add(SdmxStructureEnumType.Dsd, objects.GetDataStructures(agencyId).Count);
            _structureMap.Add(SdmxStructureEnumType.Process, objects.GetProcesses(agencyId).Count);
            _structureMap.Add(SdmxStructureEnumType.ProcessExt, objects.GetProcessesExt(agencyId).Count);
            _structureMap.Add(
                SdmxStructureEnumType.ReportingTaxonomy, 
                objects.GetReportingTaxonomys(agencyId).Count);
            _structureMap.Add(SdmxStructureEnumType.StructureSet, objects.GetStructureSets(agencyId).Count);
            _structureMap.Add(
                SdmxStructureEnumType.ProvisionAgreement, 
                objects.GetProvisionAgreements(agencyId).Count);
            _structureMap.Add(SdmxStructureEnumType.MetadataProviderScheme, objects.MetadataProviderSchemes.Count);
            _structureMap.Add(SdmxStructureEnumType.MetadataProvisionAgreement, objects.MetadataProvisionAgreements.Count);
        }

        /// <summary>
        ///     Gets or sets the agency id.
        /// </summary>
        public string AgencyId
        {
            get
            {
                return _agencyId;
            }

            set
            {
                _agencyId = value;
            }
        }

        /// <summary>
        ///     Gets or sets the number agency schemes.
        /// </summary>
        public int NumberAgencySchemes
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.AgencyScheme);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.AgencyScheme, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number attachment constraint.
        /// </summary>
        public int NumberAttachmentConstraint
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.AttachmentConstraint);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.AttachmentConstraint, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number categorisations.
        /// </summary>
        public int NumberCategorisations
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.Categorisation);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.Categorisation, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number category schemes.
        /// </summary>
        public int NumberCategorySchemes
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.CategoryScheme);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.CategoryScheme, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number codelists.
        /// </summary>
        public int NumberCodelists
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.CodeList);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.CodeList, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number concept schemes.
        /// </summary>
        public int NumberConceptSchemes
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.ConceptScheme);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.ConceptScheme, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number content constraint bean.
        /// </summary>
        public int NumberContentConstraintObject
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.ContentConstraint);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.ContentConstraint, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number data consumer schemes.
        /// </summary>
        public int NumberDataConsumerSchemes
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.DataConsumerScheme);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.DataConsumerScheme, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number dataflows.
        /// </summary>
        public int NumberDataflows
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.Dataflow);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.Dataflow, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number data provider schemes.
        /// </summary>
        public int NumberDataProviderSchemes
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.DataProviderScheme);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.DataProviderScheme, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number data structures.
        /// </summary>
        public int NumberDataStructures
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.Dsd);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.Dsd, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number hierarchical codelists.
        /// </summary>
        public int NumberHierarchicalCodelists
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.HierarchicalCodelist);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.HierarchicalCodelist, value);
            }
        }

        /// <summary>
        ///     Gets the number maintainables.
        /// </summary>
        public int NumberMaintainables
        {
            get
            {
                int i = 0;
                foreach (SdmxStructureEnumType currentMaint in Enum.GetValues(typeof(SdmxStructureEnumType)))
                {
                    i += GetNumberOfMaintainables(currentMaint);
                }

                return i;
            }

            //// TODO in java this doesn't do anything. 
            ////set
            ////{
            ////    // DO NOTHING - this is here for passing to external applications
            ////}
        }

        /// <summary>
        ///     Gets or sets the number metadataflows.
        /// </summary>
        public int NumberMetadataflows
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.MetadataFlow);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.MetadataFlow, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number metadata structure definitions.
        /// </summary>
        public int NumberMetadataStructureDefinitions
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.Msd);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.Msd, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number organisation unit schemes.
        /// </summary>
        public int NumberOrganisationUnitSchemes
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.OrganisationUnitScheme);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.OrganisationUnitScheme, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number processes.
        /// </summary>
        public int NumberProcesses
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.Process);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.Process, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number processes.
        /// </summary>
        public int NumberProcessesExt
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.ProcessExt);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.ProcessExt, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number provisions.
        /// </summary>
        public int NumberProvisions
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.ProvisionAgreement);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.ProvisionAgreement, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number reporting taxonomies.
        /// </summary>
        public int NumberReportingTaxonomies
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.ReportingTaxonomy);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.ReportingTaxonomy, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number structure sets.
        /// </summary>
        public int NumberStructureSets
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.StructureSet);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.StructureSet, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number metadata provider schemes.
        /// </summary>
        public int NumberMetadataProviderSchemes
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.MetadataProviderScheme);
            }

            set
            {
                _structureMap.Add(SdmxStructureEnumType.MetadataProviderScheme, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number metadata provider schemes.
        /// </summary>
        public int NumberMetadataProvisionAgreements
        {
            get
            {
                return _structureMap.GetOrDefault(SdmxStructureEnumType.MetadataProvisionAgreement);
            }
            set
            {
                _structureMap.Add(SdmxStructureEnumType.MetadataProvisionAgreement, value);
            }
        }

        /// <summary>
        ///     The get number of maintainables.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <returns>
        ///     The <see cref="int" />.
        /// </returns>
        public int GetNumberOfMaintainables(SdmxStructureEnumType structureType)
        {
            if (_structureMap.ContainsKey(structureType))
            {
                return _structureMap.GetOrDefault(structureType);
            }

            return 0;
        }

        /// <summary>
        ///     Sets the structure.
        /// </summary>
        /// <param name="structureType">Type of the structure.</param>
        /// <param name="num">The number.</param>
        public void SetStructure(SdmxStructureEnumType structureType, int num)
        {
            _structureMap.Add(structureType, num);
        }
    }
}