// -----------------------------------------------------------------------
// <copyright file="ItemMapMutableCore.cs" company="EUROSTAT">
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
    ///     The item map mutable core.
    /// </summary>
    [Serializable]
    public class ItemMapMutableCore : MutableCore, IItemMapMutableObject
    {
        /// <summary>
        ///     The source id.
        /// </summary>
        private string sourceId;

        /// <summary>
        ///     The target id.
        /// </summary>
        private string targetId;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ItemMapMutableCore" /> class.
        /// </summary>
        public ItemMapMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ItemMap))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ItemMapMutableCore" /> class.
        /// </summary>
        /// <param name="itemMap">
        ///     The itemMap.
        /// </param>
        public ItemMapMutableCore(IItemMap itemMap)
            : base(itemMap)
        {
            this.SourceId = itemMap.SourceId;
            this.TargetId = itemMap.TargetId;
        }

        /// <summary>
        ///     Gets or sets the source id.
        /// </summary>
        public string SourceId
        {
            get
            {
                return this.sourceId;
            }

            set
            {
                this.sourceId = value;
            }
        }

        /// <summary>
        ///     Gets or sets the target id.
        /// </summary>
        public string TargetId
        {
            get
            {
                return this.targetId;
            }

            set
            {
                this.targetId = value;
            }
        }
    }
}