// -----------------------------------------------------------------------
// <copyright file="MetadataObjectCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Metadata
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     The metadata object core.
    /// </summary>
    [Serializable]
    public class MetadataObjectCore : SdmxObjectCore, IMetadata
    {
        /// <summary>
        ///     The iheader.
        /// </summary>
        private readonly IHeader header;

        /// <summary>
        ///     The metadata sets.
        /// </summary>
        private readonly IList<IMetadataSet> metadataSets;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataObjectCore" /> class.
        /// </summary>
        /// <param name="metadata">
        ///     The metadata.
        /// </param>
        public MetadataObjectCore(GenericMetadata metadata)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataDocument), null)
        {
            this.metadataSets = new List<IMetadataSet>();

            this.header = new HeaderImpl(metadata.Content.Header);

            foreach (MetadataSetType metadataset in metadata.Content.DataSet)
            {
                this.metadataSets.Add(new MetadataSetObjectCore(this, metadataset));
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataObjectCore" /> class.
        /// </summary>
        /// <param name="metadataSets">
        ///     The metadata.
        /// </param>
        public MetadataObjectCore(ICollection<IMetadataSet> metadataSets)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataDocument), null)
        {
            if (metadataSets != null)
            {
                this.metadataSets.AddAll(metadataSets);
            }
        }

        /// <summary>
        ///     Gets the header.
        /// </summary>
        public virtual IHeader Header
        {
            get
            {
                return this.header;
            }
        }

        /// <summary>
        ///     Gets the metadata set.
        /// </summary>
        public virtual IList<IMetadataSet> MetadataSet
        {
            get
            {
                return this.metadataSets;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                IMetadata that = (IMetadata)sdmxObject;
                if (!this.Equivalent(this.metadataSets, that.MetadataSet, includeFinalProperties))
                {
                    return false;
                }

                return this.DeepEqualsInternal(that, includeFinalProperties);
            }

            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////COMPOSITES		                     //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = new HashSet<ISdmxObject>();
            this.AddToCompositeSet(metadataSets, composites);
            return composites;
        }

        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}