// -----------------------------------------------------------------------
// <copyright file="CategorisationMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.CategoryScheme
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.CategoryScheme;

    /// <summary>
    ///     The categorisation mutable core.
    /// </summary>
    [Serializable]
    public class CategorisationMutableCore : MaintainableMutableCore<ICategorisationObject>, 
                                             ICategorisationMutableObject
    {
        /// <summary>
        ///     The icategory ref.
        /// </summary>
        private IStructureReference categoryRef;

        /// <summary>
        ///     The structure reference.
        /// </summary>
        private IStructureReference structureReference;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorisationMutableCore" /> class.
        /// </summary>
        public CategorisationMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Categorisation))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CategorisationMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public CategorisationMutableCore(ICategorisationObject objTarget)
            : base(objTarget)
        {
            if (objTarget.CategoryReference != null)
            {
                this.categoryRef = objTarget.CategoryReference.CreateMutableInstance();
            }

            if (objTarget.StructureReference != null)
            {
                this.structureReference = objTarget.StructureReference.CreateMutableInstance();
            }
        }

        /// <summary>
        ///     Gets or sets the category reference.
        /// </summary>
        public virtual IStructureReference CategoryReference
        {
            get
            {
                return this.categoryRef;
            }

            set
            {
                this.categoryRef = value;
            }
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override ICategorisationObject ImmutableInstance
        {
            get
            {
                return new CategorisationObjectCore(this);
            }
        }

        /// <summary>
        ///     Gets or sets the structure reference.
        /// </summary>
        public virtual IStructureReference StructureReference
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