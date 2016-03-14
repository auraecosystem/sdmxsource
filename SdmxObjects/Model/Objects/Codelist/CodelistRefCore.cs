// -----------------------------------------------------------------------
// <copyright file="CodelistRefCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Codelist
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The codelist ref core.
    /// </summary>
    [Serializable]
    public class CodelistRefCore : SdmxStructureCore, ICodelistRef
    {
        /// <summary>
        ///     The alias.
        /// </summary>
        private readonly string alias;

        /// <summary>
        ///     The codelist reference.
        /// </summary>
        private readonly ICrossReference codelistReference;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistRefCore" /> class.
        /// </summary>
        /// <param name="codelistRefMutableObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public CodelistRefCore(ICodelistRefMutableObject codelistRefMutableObject, ISdmxStructure parent)
            : base(codelistRefMutableObject, parent)
        {
            this.alias = codelistRefMutableObject.Alias;
            if (codelistRefMutableObject.CodelistReference != null)
            {
                this.codelistReference = new CrossReferenceImpl(this, codelistRefMutableObject.CodelistReference);
            }

            this.Validate();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistRefCore" /> class.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <param name="maintainableId">
        ///     The maintainable id.
        /// </param>
        /// <param name="version">
        ///     The version.
        /// </param>
        /// <param name="alias0">
        ///     The alias 0.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public CodelistRefCore(
            string agencyId, 
            string maintainableId, 
            string version, 
            string alias0, 
            ISdmxStructure parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeListRef), parent)
        {
            this.alias = alias0;
            this.codelistReference = new CrossReferenceImpl(
                this, 
                agencyId, 
                maintainableId, 
                version, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList));
            this.Validate();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistRefCore" /> class.
        /// </summary>
        /// <param name="urn">
        ///     The urn.
        /// </param>
        /// <param name="alias0">
        ///     The alias 0.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public CodelistRefCore(string urn, string alias0, ISdmxStructure parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeListRef), parent)
        {
            this.alias = alias0;
            this.codelistReference = new CrossReferenceImpl(this, urn);
            this.Validate();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodelistRefCore" /> class.
        /// </summary>
        /// <param name="urn">
        ///     The urn.
        /// </param>
        /// <param name="alias0">
        ///     The alias 0.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public CodelistRefCore(Uri urn, string alias0, ISdmxStructure parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeListRef), parent)
        {
            this.alias = alias0;
            this.codelistReference = new CrossReferenceImpl(this, urn);
            this.Validate();
        }

        /// <summary>
        ///     Gets the alias.
        /// </summary>
        public virtual string Alias
        {
            get
            {
                return this.alias;
            }
        }

        /// <summary>
        ///     Gets the codelist reference.
        /// </summary>
        public virtual ICrossReference CodelistReference
        {
            get
            {
                return this.codelistReference;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                var that = (ICodelistRef)sdmxObject;
                if (!ObjectUtil.Equivalent(this.alias, that.Alias))
                {
                    return false;
                }

                if (!this.Equivalent(this.codelistReference, that.CodelistReference))
                {
                    return false;
                }

                return true;
            }

            return false;
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (this.codelistReference == null)
            {
                throw new SdmxSemmanticException("HierarchicalCodelist, Codelist Reference Missing a Reference");
            }

            if (this.codelistReference.TargetReference.EnumType != SdmxStructureEnumType.CodeList)
            {
                throw new SdmxSemmanticException(
                    "Referenced structure should be "
                    + SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList).StructureType
                    + " but is declared as " + this.codelistReference.TargetReference.GetType());
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP VALIDATION                         //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}