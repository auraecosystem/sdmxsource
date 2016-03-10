// -----------------------------------------------------------------------
// <copyright file="MutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects;

    /// <summary>
    ///     The mutable core.
    /// </summary>
    [Serializable]
    public abstract class MutableCore : IMutableObject
    {
        /// <summary>
        ///     The structure type.
        /// </summary>
        private SdmxStructureType structureType;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MutableCore" /> class.
        /// </summary>
        /// <param name="structureType0">
        ///     The structure type 0.
        /// </param>
        protected internal MutableCore(SdmxStructureType structureType0)
        {
            this.structureType = structureType0;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MutableCore" /> class.
        /// </summary>
        /// <param name="createdFrom">
        ///     The created from.
        /// </param>
        protected internal MutableCore(ISdmxObject createdFrom)
        {
            this.structureType = createdFrom.StructureType;
        }

        /// <summary>
        ///     Gets or sets the structure type.
        /// </summary>
        public virtual SdmxStructureType StructureType
        {
            get
            {
                return this.structureType;
            }

            set
            {
                this.structureType = value;
            }
        }

        /// <summary>
        ///     The create tertiary.
        /// </summary>
        /// <param name="isSet">
        ///     The is set.
        /// </param>
        /// <param name="valueren">
        ///     The valueren.
        /// </param>
        /// <returns>
        ///     The <see cref="TertiaryBool" /> .
        /// </returns>
        protected internal static TertiaryBool CreateTertiary(bool isSet, bool valueren)
        {
            return SdmxObjectUtil.CreateTertiary(isSet, valueren);
        }
    }
}