// -----------------------------------------------------------------------
// <copyright file="CodelistRefMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Reference
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The codelist ref mutable core.
    /// </summary>
    [Serializable]
    public class CodelistRefMutableCore : MutableCore, ICodelistRefMutableObject
    {
        /// <summary>
        ///     The alias.
        /// </summary>
        private string alias;

        /// <summary>
        ///     The structure reference.
        /// </summary>
        private IStructureReference structureReference;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistRefMutableCore" /> class.
        /// </summary>
        public CodelistRefMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeListRef))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistRefMutableCore" /> class.
        /// </summary>
        /// <param name="codelistRef">
        ///     The codelistRef.
        /// </param>
        public CodelistRefMutableCore(ICodelistRef codelistRef)
            : base(codelistRef)
        {
            this.alias = codelistRef.Alias;
            this.structureReference = codelistRef.CodelistReference.CreateMutableInstance();
        }

        /// <summary>
        ///     Gets or sets the alias.
        /// </summary>
        public virtual string Alias
        {
            get
            {
                return this.alias;
            }

            set
            {
                this.alias = value;
            }
        }

        /// <summary>
        ///     Gets or sets the codelist reference.
        /// </summary>
        public virtual IStructureReference CodelistReference
        {
            get
            {
                return this.structureReference;
            }

            set
            {
                this.structureReference = value;
            }
        }
    }
}