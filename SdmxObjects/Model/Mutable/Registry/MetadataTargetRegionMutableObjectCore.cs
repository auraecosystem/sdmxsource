// -----------------------------------------------------------------------
// <copyright file="MetadataTargetRegionMutableObjectCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public class MetadataTargetRegionMutableObjectCore : MutableCore, IMetadataTargetRegionMutableObject
    {
        private readonly IList<IKeyValuesMutable> attributes = new List<IKeyValuesMutable>();

        private readonly bool include;

        private readonly IList<IMetadataTargetKeyValuesMutable> key = new List<IMetadataTargetKeyValuesMutable>();

        private readonly string metadataTarget;

        private readonly string report;

        public MetadataTargetRegionMutableObjectCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataTargetRegion))
        {
        }

        public MetadataTargetRegionMutableObjectCore(IMetadataTargetRegion createdFrom)
            : base(createdFrom)
        {
            this.include = createdFrom.IsInclude;
            this.report = createdFrom.Report;
            this.metadataTarget = createdFrom.MetadataTarget;
            foreach (IMetadataTargetKeyValues currentKv in createdFrom.Key)
            {
                key.Add(new MetadataTargetKeyValuesMutableObjectCore(currentKv));
            }

            foreach (IKeyValues currentKv in createdFrom.Attributes)
            {
                attributes.Add(new KeyValuesMutableImpl(currentKv));
            }
        }

        public IList<IKeyValuesMutable> Attributes
        {
            get
            {
                return attributes;
            }
        }

        public bool IsInclude
        {
            get
            {
                return include;
            }
        }

        public IList<IMetadataTargetKeyValuesMutable> Key
        {
            get
            {
                return key;
            }
        }

        public string MetadataTarget
        {
            get
            {
                return metadataTarget;
            }
        }

        public string Report
        {
            get
            {
                return report;
            }
        }

        public void AddAttribute(IKeyValuesMutable attribute)
        {
            this.attributes.Add(attribute);
        }

        public void AddKey(IMetadataTargetKeyValuesMutable key)
        {
            this.key.Add(key);
        }
    }
}