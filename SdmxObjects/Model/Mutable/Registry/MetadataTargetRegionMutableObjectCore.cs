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
    /// The MetadataTargetRegionMutableObjectCore class
    /// </summary>
    public class MetadataTargetRegionMutableObjectCore : MutableCore, IMetadataTargetRegionMutableObject
    {
        /// <summary>
        /// The attributes
        /// </summary>
        private readonly IList<IKeyValuesMutable> attributes = new List<IKeyValuesMutable>();

        /// <summary>
        /// The include
        /// </summary>
        private readonly bool include;

        /// <summary>
        /// The key
        /// </summary>
        private readonly IList<IMetadataTargetKeyValuesMutable> key = new List<IMetadataTargetKeyValuesMutable>();

        /// <summary>
        /// The metadata target
        /// </summary>
        private readonly string metadataTarget;

        /// <summary>
        /// The report
        /// </summary>
        private readonly string report;

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataTargetRegionMutableObjectCore"/> class.
        /// </summary>
        public MetadataTargetRegionMutableObjectCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataTargetRegion))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataTargetRegionMutableObjectCore"/> class.
        /// </summary>
        /// <param name="createdFrom">The created from.</param>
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

        /// <summary>
        /// Gets the attributes restrictions for the metadata target region
        /// </summary>
        public IList<IKeyValuesMutable> Attributes
        {
            get
            {
                return attributes;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the information reported is to be included or excluded
        /// </summary>
        public bool IsInclude
        {
            get
            {
                return include;
            }
        }

        /// <summary>
        /// Gets the key values restrictions for the metadata target region
        /// </summary>
        public IList<IMetadataTargetKeyValuesMutable> Key
        {
            get
            {
                return key;
            }
        }

        /// <summary>
        /// Gets the metadata target.
        /// </summary>
        /// <value>
        /// The metadata target.
        /// </value>
        public string MetadataTarget
        {
            get
            {
                return metadataTarget;
            }
        }

        /// <summary>
        /// Gets the report.
        /// </summary>
        /// <value>
        /// The report.
        /// </value>
        public string Report
        {
            get
            {
                return report;
            }
        }

        /// <summary>
        /// Adds the attribute.
        /// </summary>
        /// <param name="attribute">The attribute.</param>
        public void AddAttribute(IKeyValuesMutable attribute)
        {
            this.attributes.Add(attribute);
        }

        /// <summary>
        /// Adds the key.
        /// </summary>
        /// <param name="key">The key.</param>
        public void AddKey(IMetadataTargetKeyValuesMutable key)
        {
            this.key.Add(key);
        }
    }
}