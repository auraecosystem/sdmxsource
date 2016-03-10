// -----------------------------------------------------------------------
// <copyright file="CategoryMapMutableCore.cs" company="EUROSTAT">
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
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The category map mutable core.
    /// </summary>
    [Serializable]
    public class CategoryMapMutableCore : MutableCore, ICategoryMapMutableObject
    {
        /// <summary>
        ///     The source id.
        /// </summary>
        private readonly IList<string> _sourceId;

        /// <summary>
        ///     The target id.
        /// </summary>
        private readonly IList<string> _targetId;

        /// <summary>
        ///     The alias.
        /// </summary>
        private string _alias;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategoryMapMutableCore" /> class.
        /// </summary>
        public CategoryMapMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CategoryMap))
        {
            this._sourceId = new List<string>();
            this._targetId = new List<string>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategoryMapMutableCore" /> class.
        /// </summary>
        /// <param name="catType">
        ///     The cat type.
        /// </param>
        public CategoryMapMutableCore(ICategoryMap catType)
            : base(catType)
        {
            this._sourceId = new List<string>();
            this._targetId = new List<string>();
            this._alias = catType.Alias;
            if (catType.SourceId != null)
            {
                this._sourceId = catType.SourceId;
            }

            if (catType.TargetId != null)
            {
                this._targetId = catType.TargetId;
            }
        }

        /// <summary>
        ///     Gets or sets the alias.
        /// </summary>
        public virtual string Alias
        {
            get
            {
                return this._alias;
            }

            set
            {
                this._alias = value;
            }
        }

        /// <summary>
        ///     Gets the source id.
        /// </summary>
        public virtual IList<string> SourceId
        {
            get
            {
                return this._sourceId;
            }
        }

        /// <summary>
        ///     Gets the target id.
        /// </summary>
        public virtual IList<string> TargetId
        {
            get
            {
                return this._targetId;
            }
        }
    }
}