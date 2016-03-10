// -----------------------------------------------------------------------
// <copyright file="MetadataflowMutableCore.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.MetadataStructure;

    /// <summary>
    ///     The metadataflow mutable core.
    /// </summary>
    [Serializable]
    public class MetadataflowMutableCore : MaintainableMutableCore<IMetadataFlow>, IMetadataFlowMutableObject
    {
        /// <summary>
        ///     The metadata structure ref.
        /// </summary>
        private IStructureReference metadataStructureRef;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataflowMutableCore" /> class.
        /// </summary>
        public MetadataflowMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataFlow))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataflowMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public MetadataflowMutableCore(IMetadataFlow objTarget)
            : base(objTarget)
        {
            if (objTarget.MetadataStructureRef != null)
            {
                this.metadataStructureRef = objTarget.MetadataStructureRef.CreateMutableInstance();
            }
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IMetadataFlow ImmutableInstance
        {
            get
            {
                return new MetadataflowObjectCore(this);
            }
        }

        /// <summary>
        ///     Gets or sets the metadata structure ref.
        /// </summary>
        public virtual IStructureReference MetadataStructureRef
        {
            get
            {
                return this.metadataStructureRef;
            }

            set
            {
                this.metadataStructureRef = value;
            }
        }
    }
}