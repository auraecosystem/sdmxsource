// -----------------------------------------------------------------------
// <copyright file="SdmxStructureCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///     The sdmx object structure core.
    /// </summary>
    [Serializable]
    public abstract class SdmxStructureCore : SdmxObjectCore, ISdmxStructure
    {
        /// <summary>
        ///     The _parent.
        /// </summary>
        private readonly ISdmxStructure _parent;

        /// <summary>
        ///     The identifiable composites.
        /// </summary>
        private ISet<IIdentifiableObject> _identifiableComposites;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxStructureCore" /> class.
        /// </summary>
        /// <param name="structureType">
        ///     The structure type.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        protected internal SdmxStructureCore(SdmxStructureType structureType, ISdmxStructure parent)
            : base(structureType, parent)
        {
            this.StructureType = structureType;
            this._parent = parent;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxStructureCore" /> class.
        /// </summary>
        /// <param name="agencyScheme">
        ///     The agencyScheme.
        /// </param>
        protected internal SdmxStructureCore(ISdmxStructure agencyScheme)
            : base(agencyScheme)
        {
            this.StructureType = agencyScheme.StructureType;
            this._parent = agencyScheme.Parent;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECT                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxStructureCore" /> class.
        /// </summary>
        /// <param name="mutableObject">
        ///     The mutable object.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        protected SdmxStructureCore(IMutableObject mutableObject, ISdmxStructure parent)
            : base(mutableObject, parent)
        {
            this._parent = parent;
        }

        /// <summary>
        ///     Gets the identifiable composites.
        /// </summary>
        public ISet<IIdentifiableObject> IdentifiableComposites
        {
            get
            {
                if (this._identifiableComposites == null)
                {
                    this._identifiableComposites = new HashSet<IIdentifiableObject>();

                    foreach (ISdmxObject currentComposite in this.Composites)
                    {
                        if (currentComposite.StructureType.IsIdentifiable
                            && !currentComposite.StructureType.IsMaintainable)
                        {
                            this._identifiableComposites.Add((IIdentifiableObject)currentComposite);
                        }
                    }
                }

                return new HashSet<IIdentifiableObject>(this._identifiableComposites);
            }
        }

        /// <summary>
        ///     Gets the identifiable parent.
        /// </summary>
        public virtual IIdentifiableObject IdentifiableParent
        {
            get
            {
                ISdmxObject currentParent = this.Parent;
                while (currentParent != null)
                {
                    if (currentParent.StructureType.IsIdentifiable)
                    {
                        return (IIdentifiableObject)currentParent;
                    }

                    currentParent = currentParent.Parent;
                }

                return null;
            }
        }

        /// <summary>
        ///     Gets the maintainable parent.
        /// </summary>
        public IMaintainableObject MaintainableParent
        {
            get
            {
                var maintainableObject = this as IMaintainableObject;
                if (maintainableObject != null)
                {
                    return maintainableObject;
                }

                var obj = this._parent as IMaintainableObject;
                if (obj != null)
                {
                    return obj;
                }

                return this._parent.MaintainableParent;
            }
        }

        /// <summary>
        ///     Gets the parent.
        /// </summary>
        public new ISdmxStructure Parent
        {
            get
            {
                return this._parent;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////COMPOSITES								 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////	

        /// <summary>
        ///     The get composites internal.
        /// </summary>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            return new HashSet<ISdmxObject>();
        }

        ////////////BUILD FROM ITSELF, CREATES STUB OBJECT //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////        return this.StructureType;
        ////  get {

        ////public override SdmxStructureType StructureType {
        ///////////////////////////////////////////////////////////////////////////////////////////////////    
        ////    }
        ////}

        // $$$ ovveride _
    }
}