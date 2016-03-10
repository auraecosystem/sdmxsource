// -----------------------------------------------------------------------
// <copyright file="ComponentMapMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The component map mutable core.
    /// </summary>
    [Serializable]
    public class ComponentMapMutableCore : AnnotableMutableCore, IComponentMapMutableObject
    {
        /// <summary>
        ///     The map concept ref.
        /// </summary>
        private string mapConceptRef;

        /// <summary>
        ///     The map target concept ref.
        /// </summary>
        private string mapTargetConceptRef;

        /// <summary>
        ///     The rep map ref.
        /// </summary>
        private IRepresentationMapRefMutableObject repMapRef;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComponentMapMutableCore" /> class.
        /// </summary>
        public ComponentMapMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ComponentMap))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComponentMapMutableCore" /> class.
        /// </summary>
        /// <param name="compMap">
        ///     The comp map.
        /// </param>
        public ComponentMapMutableCore(IComponentMapObject compMap)
            : base(compMap)
        {
            if (compMap.MapConceptRef != null)
            {
                this.mapConceptRef = compMap.MapConceptRef;
            }

            if (compMap.MapTargetConceptRef != null)
            {
                this.mapTargetConceptRef = compMap.MapTargetConceptRef;
            }

            if (compMap.RepMapRef != null)
            {
                this.repMapRef = new RepresentationMapRefMutableCore(compMap.RepMapRef);
            }
        }

        /// <summary>
        ///     Gets or sets the map concept ref.
        /// </summary>
        public virtual string MapConceptRef
        {
            get
            {
                return this.mapConceptRef;
            }

            set
            {
                this.mapConceptRef = value;
            }
        }

        /// <summary>
        ///     Gets or sets the map target concept ref.
        /// </summary>
        public virtual string MapTargetConceptRef
        {
            get
            {
                return this.mapTargetConceptRef;
            }

            set
            {
                this.mapTargetConceptRef = value;
            }
        }

        /// <summary>
        ///     Gets or sets the rep map ref.
        /// </summary>
        public virtual IRepresentationMapRefMutableObject RepMapRef
        {
            get
            {
                return this.repMapRef;
            }

            set
            {
                this.repMapRef = value;
            }
        }
    }
}