// -----------------------------------------------------------------------
// <copyright file="CodelistMapMutableCore.cs" company="EUROSTAT">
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

    /// <summary>
    ///     The codelist map mutable core.
    /// </summary>
    [Serializable]
    public class CodelistMapMutableCore : ItemSchemeMapMutableCore, ICodelistMapMutableObject
    {
        /// <summary>
        ///     The src alias.
        /// </summary>
        private string srcAlias;

        /// <summary>
        ///     The target alias.
        /// </summary>
        private string targetAlias;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistMapMutableCore" /> class.
        /// </summary>
        public CodelistMapMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeListMap))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistMapMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public CodelistMapMutableCore(ICodelistMapObject objTarget)
            : base(objTarget)
        {
            this.SrcAlias = objTarget.SrcAlias;
            this.TargetAlias = objTarget.TargetAlias;
        }

        /// <summary>
        ///     Gets or sets the src alias.
        /// </summary>
        public string SrcAlias
        {
            get
            {
                return this.srcAlias;
            }

            set
            {
                this.srcAlias = value;
            }
        }

        /// <summary>
        ///     Gets or sets the target alias.
        /// </summary>
        public string TargetAlias
        {
            get
            {
                return this.targetAlias;
            }

            set
            {
                this.targetAlias = value;
            }
        }
    }
}