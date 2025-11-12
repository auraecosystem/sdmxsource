// -----------------------------------------------------------------------
// <copyright file="ConceptCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Linq;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Model.Diff;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Util.Extensions;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.ConceptScheme
{
    /// <summary>
    ///     The concept core.
    /// </summary>
    [Serializable]
    public class ConceptCore : ItemCore, IConceptObject
    {
        /// <summary>
        ///     The core representation.
        /// </summary>
        private readonly IRepresentation _coreRepresentation;

        /// <summary>
        ///     The iso concept reference.
        /// </summary>
        private readonly ICrossReference _isoConceptReference;

        /// <summary>
        ///     The parent agency.
        /// </summary>
        private readonly string _parentAgency;

        /// <summary>
        ///     The parent concept.
        /// </summary>
        private readonly string _parentConcept;
        [NonSerialized]
        private IReadOnlyList<IConceptObject> _childCodes;

        private readonly RepresentedObjectCore _representedObject;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptCore" /> class.
        /// </summary>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="itemMutableObject">
        ///     The sdmxObject.
        /// </param>
        public ConceptCore(IConceptSchemeObject parent, IConceptMutableObject itemMutableObject)
            : base(itemMutableObject, parent)
        {
            if (itemMutableObject.CoreRepresentation != null
                && (itemMutableObject.CoreRepresentation.TextFormat != null
                    || itemMutableObject.CoreRepresentation.Representation != null))
            {
                _coreRepresentation = new RepresentationCore(itemMutableObject.CoreRepresentation, this);
            }
            _representedObject = new RepresentedObjectCore(_coreRepresentation);//can accept null

            if (itemMutableObject.IsoConceptReference != null)
            {
                _isoConceptReference = new CrossReferenceImpl(this, itemMutableObject.IsoConceptReference);
            }

            _parentConcept = itemMutableObject.ParentConcept;
            _parentAgency = itemMutableObject.ParentAgency;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptCore" /> class.
        /// </summary>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="concept">
        ///     The sdmxObject.
        /// </param>
        public ConceptCore(IConceptSchemeObject parent, ConceptType concept)
            : base(concept, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Concept), parent)
        {
            if (concept.CoreRepresentation != null)
            {
                _coreRepresentation = new RepresentationCore(concept.CoreRepresentation, this);
            }
            _representedObject = new RepresentedObjectCore(_coreRepresentation);//can accept null

            if (concept.ISOConceptReference != null)
            {
                _isoConceptReference = new CrossReferenceImpl(
                    this, 
                    concept.ISOConceptReference.ConceptAgency, 
                    concept.ISOConceptReference.ConceptSchemeID, 
                    null, 
                    SdmxStructureEnumType.Concept, 
                    concept.ISOConceptReference.ConceptID);
            }

            var localItemReferenceType = concept.GetTypedParent<LocalConceptReferenceType>();
            if (localItemReferenceType != null)
            {
                if (ObjectUtil.ValidCollection(localItemReferenceType.URN))
                {
                    StructureReferenceImpl structureReference = new StructureReferenceImpl(localItemReferenceType.URN[0]);
                    _parentConcept = structureReference.ChildReference.Id;
                    _parentAgency = structureReference.MaintainableReference.AgencyId;
                }
                else
                {
                    _parentConcept = localItemReferenceType.GetTypedRef<LocalConceptRefType>().id;
                    _parentAgency = MaintainableParent.AgencyId;
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptCore" /> class.
        /// </summary>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="concept">
        ///     The sdmxObject.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="parent"/> is <see langword="null" />.</exception>
        public ConceptCore(
            IConceptSchemeObject parent, 
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.ConceptType concept)
            : base(
                concept, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Concept), 
                concept.PassNoNull("concept").id, 
                concept.PassNoNull("concept").uri, 
                concept.PassNoNull("concept").Name, 
                concept.PassNoNull("concept").Description, 
                concept.PassNoNull("concept").Annotations, 
                parent)
        {
            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            if (!string.IsNullOrWhiteSpace(concept.coreRepresentation))
            {
                string representationAgency = concept.coreRepresentationAgency;
                if (representationAgency == null)
                {
                    representationAgency = parent.AgencyId;
                }

                string representationVersion = concept.CoreRepresentationVersionEstat
                                               ?? MaintainableObject.DefaultVersion;

                _coreRepresentation = new RepresentationCore(
                    concept.TextFormat, 
                    representationAgency, 
                    concept.coreRepresentation, 
                    representationVersion, 
                    this);
            }
            else if (concept.TextFormat != null)
            {
                _coreRepresentation = new RepresentationCore(concept.TextFormat, null, null, null, this);
            }
            _representedObject = new RepresentedObjectCore(_coreRepresentation);//can accept null

            _parentConcept = concept.parent;
            _parentAgency = concept.parentAgency;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V1.0 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptCore" /> class.
        /// </summary>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="concept">
        ///     The sdmxObject.
        /// </param>
        public ConceptCore(
            IConceptSchemeObject parent, 
            Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure.ConceptType concept)
            : base(
                concept, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Concept), 
                concept.PassNoNull("concept").id, 
                concept.PassNoNull("concept").uri, 
                concept.PassNoNull("concept").Name, 
                null, 
                concept.PassNoNull("concept").Annotations, 
                parent)
        {
        }

        /// <summary>
        ///     Gets the core representation.
        /// </summary>
        public virtual IRepresentation CoreRepresentation
        {
            get
            {
                return _coreRepresentation;
            }
        }

        /// <summary>
        ///     Gets the iso concept reference.
        /// </summary>
        public virtual ICrossReference IsoConceptReference
        {
            get
            {
                return _isoConceptReference;
            }
        }

        /// <summary>
        ///     Gets the parent agency.
        /// </summary>
        public virtual string ParentAgency
        {
            get
            {
                return _parentAgency;
            }
        }

        /// <summary>
        ///     Gets the parent concept.
        /// </summary>
        public virtual string ParentConcept
        {
            get
            {
                return _parentConcept;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether stand alone concept.
        /// </summary>
        public virtual bool StandAloneConcept
        {
            get
            {
                return false;
            }
        }

        IConceptSchemeObject IConceptObject.MaintainableParent => (IConceptSchemeObject)base.MaintainableParent;
            
        /// <inheritdoc/>

        public IList<IConceptObject> Items
        {
            get
            {
                if (_childCodes == null)
                {
                    _childCodes = ((IConceptSchemeObject)MaintainableParent).Items.Where(c => Id.Equals(c.ParentConcept)).ToArray();
                }

                // TODO use ReadOnly to avoid copying
                return _childCodes.ToArray();
            }
        }

        /// <inheritdoc/>
        public int RepresentationMinOccurs => _representedObject.RepresentationMinOccurs;

        /// <inheritdoc/>
        public IOccurenceObject RepresentationMaxOccurs => _representedObject.RepresentationMaxOccurs;

        /// <inheritdoc/>
        public bool IsMultilingual => _representedObject.IsMultilingual;

        /// <inheritdoc/>
        public ITextFormat TextFormat => _representedObject.TextFormat;

        /// <inheritdoc/>
        public Api.Constants.TextType TextType => _representedObject.TextType;

        /// <inheritdoc/>
        public IRepresentation Representation => _representedObject.Representation;

        /// <inheritdoc/>
        public ICrossReference EnumeratedRepresentation => _representedObject.EnumeratedRepresentation;

        /// <inheritdoc/>
        public bool HasCodedRepresentation()
        {
            return _representedObject.HasCodedRepresentation();
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <param name="diff"></param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties,IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == StructureType)
            {
                var that = (IConceptObject)sdmxObject;
                bool returnVal = true;
                if (!base.Equivalent(_parentConcept, that.ParentConcept, "Parent Concept", diff))
                {
                    returnVal = false;
                }
                

                if (!base.Equivalent(_parentAgency, that.ParentAgency, "Parent Agency", diff))
                {
                    returnVal = false;
                }

                if (!base.Equivalent(_isoConceptReference, that.IsoConceptReference, "ISO Concept Reference", diff))
                {
                    returnVal = false;
                }

                if (!base.Equivalent(_coreRepresentation, that.Representation, includeFinalProperties,diff))
                {
                    returnVal = false;
                }

                return DeepEqualsNameable(that, includeFinalProperties) && returnVal;
            }

            return false;
        }

        /// <summary>
        ///     The validate id.
        /// </summary>
        /// <param name="startWithIntAllowed">
        ///     The start with int allowed.
        /// </param>
        protected internal override void ValidateId(bool startWithIntAllowed)
        {
            // Not allowed to start with an integer
            base.ValidateId(false);
        }

        /// <summary>
        ///     The get composites internal.
        /// </summary>
        /// <returns>
        ///     The composites
        /// </returns>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            AddToCompositeSet(_coreRepresentation, composites);
            return composites;
        }

        public bool IsHierarchyExplicit()
        {
            return false;
        }

        public bool HasChildren()
        {
            return Items.Any();
        }
    }
}