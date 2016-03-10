// -----------------------------------------------------------------------
// <copyright file="MetadataStructureDefinitionMutableCore.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.MetadataStructure;

    /// <summary>
    ///     The metadata structure definition mutable core.
    /// </summary>
    [Serializable]
    public class MetadataStructureDefinitionMutableCore : MaintainableMutableCore<IMetadataStructureDefinitionObject>, 
                                                          IMetadataStructureDefinitionMutableObject
    {
        /// <summary>
        ///     The metadata targets.
        /// </summary>
        private readonly IList<IMetadataTargetMutableObject> _metadataTargets;

        /// <summary>
        ///     The report structures.
        /// </summary>
        private readonly IList<IReportStructureMutableObject> reportStructures;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataStructureDefinitionMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public MetadataStructureDefinitionMutableCore(IMetadataStructureDefinitionObject objTarget)
            : base(objTarget)
        {
            this._metadataTargets = new List<IMetadataTargetMutableObject>();
            this.reportStructures = new List<IReportStructureMutableObject>();
            if (objTarget.MetadataTargets != null)
            {
                foreach (IMetadataTarget currentMt in objTarget.MetadataTargets)
                {
                    this._metadataTargets.Add(new MetadataTargetMutableCore(currentMt));
                }
            }

            if (objTarget.ReportStructures != null)
            {
                foreach (IReportStructure currentReportStructure in objTarget.ReportStructures)
                {
                    this.reportStructures.Add(new ReportStructureMutableCore(currentReportStructure));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataStructureDefinitionMutableCore" /> class.
        /// </summary>
        public MetadataStructureDefinitionMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Msd))
        {
            this._metadataTargets = new List<IMetadataTargetMutableObject>();
            this.reportStructures = new List<IReportStructureMutableObject>();
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IMetadataStructureDefinitionObject ImmutableInstance
        {
            get
            {
                return new MetadataStructureDefinitionObjectCore(this);
            }
        }

        /// <summary>
        ///     Gets the metadata targets.
        /// </summary>
        public virtual IList<IMetadataTargetMutableObject> MetadataTargets
        {
            get
            {
                return this._metadataTargets;
            }
        }

        /// <summary>
        ///     Gets the report structures.
        /// </summary>
        public virtual IList<IReportStructureMutableObject> ReportStructures
        {
            get
            {
                return this.reportStructures;
            }
        }
    }
}