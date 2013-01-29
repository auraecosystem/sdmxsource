// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RelatedStructuresBeanImpl.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The related object structures core.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Mapping
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.structure;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    using CategorySchemeRefType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.structure.CategorySchemeRefType;
    using ConceptSchemeRefType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.structure.ConceptSchemeRefType;
    using HierarchicalCodelistRefType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.structure.HierarchicalCodelistRefType;
    using MetadataStructureRefType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.structure.MetadataStructureRefType;
    using OrganisationSchemeRefType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.structure.OrganisationSchemeRefType;

    /// <summary>
    ///   The related object structures core.
    /// </summary>
    [Serializable]
    public class RelatedObjectStructuresCore : SdmxObjectStructureCore, IRelatedStructures
    {
        #region Fields

        /// <summary>
        ///   The category scheme ref.
        /// </summary>
        private readonly IList<ICrossReference> categorySchemeRef;

        /// <summary>
        ///   The concept scheme ref.
        /// </summary>
        private readonly IList<ICrossReference> conceptSchemeRef;

        /// <summary>
        ///   The hier codelist ref.
        /// </summary>
        private readonly IList<ICrossReference> hierCodelistRef;

        /// <summary>
        ///   The key family ref.
        /// </summary>
        private readonly IList<ICrossReference> keyFamilyRef;

        /// <summary>
        ///   The metadata structure ref.
        /// </summary>
        private readonly IList<ICrossReference> metadataStructureRef;

        /// <summary>
        ///   The org scheme ref.
        /// </summary>
        private readonly IList<ICrossReference> orgSchemeRef;

        #endregion

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RelatedObjectStructuresCore"/> class.
        /// </summary>
        /// <param name="relatedStructuresMutableObject">
        /// The sdmxObject. 
        /// </param>
        /// <param name="parent">
        /// The parent. 
        /// </param>
        public RelatedObjectStructuresCore(IRelatedStructuresMutableObject relatedStructuresMutableObject, ISdmxStructure parent)
            : base(relatedStructuresMutableObject, parent)
        {
            this.keyFamilyRef = new List<ICrossReference>();
            this.metadataStructureRef = new List<ICrossReference>();
            this.conceptSchemeRef = new List<ICrossReference>();
            this.categorySchemeRef = new List<ICrossReference>();
            this.orgSchemeRef = new List<ICrossReference>();
            this.hierCodelistRef = new List<ICrossReference>();
            this.keyFamilyRef = this.CreateCrossReferenceList(relatedStructuresMutableObject.DataStructureRef);
            this.metadataStructureRef = this.CreateCrossReferenceList(relatedStructuresMutableObject.MetadataStructureRef);
            this.conceptSchemeRef = this.CreateCrossReferenceList(relatedStructuresMutableObject.ConceptSchemeRef);
            this.categorySchemeRef = this.CreateCrossReferenceList(relatedStructuresMutableObject.CategorySchemeRef);
            this.orgSchemeRef = this.CreateCrossReferenceList(relatedStructuresMutableObject.OrgSchemeRef);
            this.hierCodelistRef = this.CreateCrossReferenceList(relatedStructuresMutableObject.HierCodelistRef);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Initializes a new instance of the <see cref="RelatedObjectStructuresCore"/> class.
        /// </summary>
        /// <param name="relStrucTypeList">
        /// The rel struc type list. 
        /// </param>
        /// <param name="parent">
        /// The parent. 
        /// </param>
        /// <exception cref="ValidationException">
        /// Throws Validate exception.
        /// </exception>
        public RelatedObjectStructuresCore(IList<StructureOrUsageReferenceType> relStrucTypeList, ISdmxStructure parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.RelatedStructures), parent)
        {
            this.keyFamilyRef = new List<ICrossReference>();
            this.metadataStructureRef = new List<ICrossReference>();
            this.conceptSchemeRef = new List<ICrossReference>();
            this.categorySchemeRef = new List<ICrossReference>();
            this.orgSchemeRef = new List<ICrossReference>();
            this.hierCodelistRef = new List<ICrossReference>();

            foreach (StructureOrUsageReferenceType relStrucType in relStrucTypeList)
            {
                ICrossReference structureReference = RefUtil.CreateReference(this, relStrucType);
                switch (structureReference.TargetReference.EnumType)
                {
                    case SdmxStructureEnumType.Dsd:
                        this.keyFamilyRef.Add(structureReference);
                        break;
                    case SdmxStructureEnumType.Msd:
                        this.metadataStructureRef.Add(structureReference);
                        break;
                    case SdmxStructureEnumType.ConceptScheme:
                        this.conceptSchemeRef.Add(structureReference);
                        break;
                    case SdmxStructureEnumType.CategoryScheme:
                        this.categorySchemeRef.Add(structureReference);
                        break;
                    case SdmxStructureEnumType.OrganisationUnitScheme:
                        this.orgSchemeRef.Add(structureReference);
                        break;
                    case SdmxStructureEnumType.HierarchicalCodelist:
                        this.hierCodelistRef.Add(structureReference);
                        break;
                    default:
                        throw new ValidationException(
                            "IRelatedStructures can not reference : " + structureReference.TargetReference.GetType());
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Initializes a new instance of the <see cref="RelatedObjectStructuresCore"/> class.
        /// </summary>
        /// <param name="relStrucType">
        /// The rel struc type. 
        /// </param>
        /// <param name="parent">
        /// The parent. 
        /// </param>
        public RelatedObjectStructuresCore(RelatedStructuresType relStrucType, ISdmxStructure parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.RelatedStructures), parent)
        {
            this.keyFamilyRef = new List<ICrossReference>();
            this.metadataStructureRef = new List<ICrossReference>();
            this.conceptSchemeRef = new List<ICrossReference>();
            this.categorySchemeRef = new List<ICrossReference>();
            this.orgSchemeRef = new List<ICrossReference>();
            this.hierCodelistRef = new List<ICrossReference>();

            // get list of key family ref
            if (relStrucType.KeyFamilyRef != null)
            {
                foreach (KeyFamilyRefType keyFam in relStrucType.KeyFamilyRef)
                {
                    if (keyFam.URN != null)
                    {
                        this.keyFamilyRef.Add(new CrossReferenceImpl(this, keyFam.URN));
                    }
                    else
                    {
                        this.keyFamilyRef.Add(
                            new CrossReferenceImpl(
                                this, 
                                keyFam.KeyFamilyAgencyID, 
                                keyFam.KeyFamilyID, 
                                keyFam.Version, 
                                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dsd)));
                    }
                }
            }

            // get list of metadata structure ref
            if (relStrucType.MetadataStructureRef != null)
            {
                foreach (MetadataStructureRefType metStruc in relStrucType.MetadataStructureRef)
                {
                    if (metStruc.URN != null)
                    {
                        this.metadataStructureRef.Add(new CrossReferenceImpl(this, metStruc.URN));
                    }
                    else
                    {
                        this.metadataStructureRef.Add(
                            new CrossReferenceImpl(
                                this, 
                                metStruc.MetadataStructureAgencyID, 
                                metStruc.MetadataStructureID, 
                                metStruc.Version, 
                                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Msd)));
                    }
                }
            }

            // get list of concept scheme ref
            if (relStrucType.ConceptSchemeRef != null)
            {
                foreach (ConceptSchemeRefType conStruc in relStrucType.ConceptSchemeRef)
                {
                    if (conStruc.URN != null)
                    {
                        this.conceptSchemeRef.Add(new CrossReferenceImpl(this, conStruc.URN));
                    }
                    else
                    {
                        this.conceptSchemeRef.Add(
                            new CrossReferenceImpl(
                                this, 
                                conStruc.AgencyID, 
                                conStruc.ConceptSchemeID, 
                                conStruc.Version, 
                                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ConceptScheme)));
                    }
                }
            }

            // get list of category scheme ref
            if (relStrucType.CategorySchemeRef != null)
            {
                foreach (CategorySchemeRefType catStruc in relStrucType.CategorySchemeRef)
                {
                    if (catStruc.URN != null)
                    {
                        this.categorySchemeRef.Add(new CrossReferenceImpl(this, catStruc.URN));
                    }
                    else
                    {
                        this.categorySchemeRef.Add(
                            new CrossReferenceImpl(
                                this, 
                                catStruc.AgencyID, 
                                catStruc.CategorySchemeID, 
                                catStruc.Version, 
                                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CategoryScheme)));
                    }
                }
            }

            // get list of organisation scheme ref
            if (relStrucType.OrganisationSchemeRef != null)
            {
                foreach (OrganisationSchemeRefType orgScheme in relStrucType.OrganisationSchemeRef)
                {
                    if (orgScheme.URN != null)
                    {
                        this.orgSchemeRef.Add(new CrossReferenceImpl(this, orgScheme.URN));
                    }
                    else
                    {
                        this.orgSchemeRef.Add(
                            new CrossReferenceImpl(
                                this, 
                                orgScheme.AgencyID, 
                                orgScheme.OrganisationSchemeID, 
                                orgScheme.Version, 
                                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.OrganisationUnitScheme)));
                    }
                }
            }

            // get list of hierarchical codelist ref
            if (relStrucType.HierarchicalCodelistRef != null)
            {
                foreach (HierarchicalCodelistRefType hierCode in relStrucType.HierarchicalCodelistRef)
                {
                    if (hierCode.URN != null)
                    {
                        this.hierCodelistRef.Add(new CrossReferenceImpl(this, hierCode.URN));
                    }
                    else
                    {
                        this.hierCodelistRef.Add(
                            new CrossReferenceImpl(
                                this, 
                                hierCode.AgencyID, 
                                hierCode.HierarchicalCodelistID, 
                                hierCode.Version, 
                                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCodelist)));
                    }
                }
            }
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets the category scheme ref.
        /// </summary>
        public virtual IList<ICrossReference> CategorySchemeRef
        {
            get
            {
                return new List<ICrossReference>(this.categorySchemeRef);
            }
        }

        /// <summary>
        ///   Gets the concept scheme ref.
        /// </summary>
        public virtual IList<ICrossReference> ConceptSchemeRef
        {
            get
            {
                return new List<ICrossReference>(this.conceptSchemeRef);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///   Gets the data structure ref.
        /// </summary>
        public virtual IList<ICrossReference> DataStructureRef
        {
            get
            {
                return new List<ICrossReference>(this.keyFamilyRef);
            }
        }

        /// <summary>
        ///   Gets the hier codelist ref.
        /// </summary>
        public virtual IList<ICrossReference> HierCodelistRef
        {
            get
            {
                return new List<ICrossReference>(this.hierCodelistRef);
            }
        }

        /// <summary>
        ///   Gets the metadata structure ref.
        /// </summary>
        public virtual IList<ICrossReference> MetadataStructureRef
        {
            get
            {
                return new List<ICrossReference>(this.metadataStructureRef);
            }
        }

        /// <summary>
        ///   Gets the org scheme ref.
        /// </summary>
        public virtual IList<ICrossReference> OrgSchemeRef
        {
            get
            {
                return new List<ICrossReference>(this.orgSchemeRef);
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        /// The sdmxObject. 
        /// </param>
        /// <returns>
        /// The <see cref="bool"/> . 
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject)
        {
            if (sdmxObject.StructureType == this.StructureType)
            {
                var that = (IRelatedStructures)sdmxObject;
                if (!ObjectUtil.EquivalentCollection(this.keyFamilyRef, that.DataStructureRef))
                {
                    return false;
                }

                if (!ObjectUtil.EquivalentCollection(this.metadataStructureRef, that.MetadataStructureRef))
                {
                    return false;
                }

                if (!ObjectUtil.EquivalentCollection(this.conceptSchemeRef, that.ConceptSchemeRef))
                {
                    return false;
                }

                if (!ObjectUtil.EquivalentCollection(this.categorySchemeRef, that.CategorySchemeRef))
                {
                    return false;
                }

                if (!ObjectUtil.EquivalentCollection(this.orgSchemeRef, that.OrgSchemeRef))
                {
                    return false;
                }

                if (!ObjectUtil.EquivalentCollection(this.hierCodelistRef, that.HierCodelistRef))
                {
                    return false;
                }

                return true;
            }

            return false;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The create cross reference list.
        /// </summary>
        /// <param name="structureReferences">
        /// The structure references. 
        /// </param>
        /// <returns>
        /// The <see cref="IList"/> . 
        /// </returns>
        private IList<ICrossReference> CreateCrossReferenceList(IList<IStructureReference> structureReferences)
        {
            IList<ICrossReference> retrurnList = new List<ICrossReference>();
            if (structureReferences != null)
            {
                foreach (IStructureReference currentStructureReference in structureReferences)
                {
                    retrurnList.Add(new CrossReferenceImpl(this, currentStructureReference));
                }
            }

            return retrurnList;
        }

        #endregion
    }
}