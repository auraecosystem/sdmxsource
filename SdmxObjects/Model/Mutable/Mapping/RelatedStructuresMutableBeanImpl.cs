// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RelatedStructuresMutableBeanImpl.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The related structures mutable core.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///   The related structures mutable core.
    /// </summary>
    [Serializable]
    public class RelatedStructuresMutableCore : MutableCore, IRelatedStructuresMutableObject
    {
        #region Fields

        /// <summary>
        ///   The category scheme ref.
        /// </summary>
        private IList<IStructureReference> categorySchemeRef;

        /// <summary>
        ///   The concept scheme ref.
        /// </summary>
        private IList<IStructureReference> conceptSchemeRef;

        /// <summary>
        ///   The hier codelist ref.
        /// </summary>
        private IList<IStructureReference> hierCodelistRef;

        /// <summary>
        ///   The key family ref.
        /// </summary>
        private IList<IStructureReference> keyFamilyRef;

        /// <summary>
        ///   The metadata structure ref.
        /// </summary>
        private IList<IStructureReference> metadataStructureRef;

        /// <summary>
        ///   The org scheme ref.
        /// </summary>
        private IList<IStructureReference> orgSchemeRef;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        ///   Initializes a new instance of the <see cref="RelatedStructuresMutableCore" /> class.
        /// </summary>
        public RelatedStructuresMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.RelatedStructures))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RelatedStructuresMutableCore"/> class.
        /// </summary>
        /// <param name="relStrucType">
        /// The rel struc type. 
        /// </param>
        public RelatedStructuresMutableCore(IRelatedStructures relStrucType)
            : base(relStrucType)
        {
            this.keyFamilyRef = this.ConvertList(relStrucType.DataStructureRef);
            this.metadataStructureRef = this.ConvertList(relStrucType.MetadataStructureRef);
            this.conceptSchemeRef = this.ConvertList(relStrucType.ConceptSchemeRef);
            this.categorySchemeRef = this.ConvertList(relStrucType.CategorySchemeRef);
            this.orgSchemeRef = this.ConvertList(relStrucType.OrgSchemeRef);
            this.hierCodelistRef = this.ConvertList(relStrucType.HierCodelistRef);
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets the category scheme ref.
        /// </summary>
        public virtual IList<IStructureReference> CategorySchemeRef
        {
            get
            {
                return this.categorySchemeRef;
            }
        }

        /// <summary>
        ///   Gets the concept scheme ref.
        /// </summary>
        public virtual IList<IStructureReference> ConceptSchemeRef
        {
            get
            {
                return this.conceptSchemeRef;
            }
        }

        /// <summary>
        ///   Gets the data structure ref.
        /// </summary>
        public virtual IList<IStructureReference> DataStructureRef
        {
            get
            {
                return this.keyFamilyRef;
            }
        }

        /// <summary>
        ///   Gets the hier codelist ref.
        /// </summary>
        public virtual IList<IStructureReference> HierCodelistRef
        {
            get
            {
                return new ReadOnlyCollection<IStructureReference>(this.hierCodelistRef);
            }
        }

        /// <summary>
        ///   Gets the metadata structure ref.
        /// </summary>
        public virtual IList<IStructureReference> MetadataStructureRef
        {
            get
            {
                return new ReadOnlyCollection<IStructureReference>(this.metadataStructureRef);
            }
        }

        /// <summary>
        ///   Gets the org scheme ref.
        /// </summary>
        public virtual IList<IStructureReference> OrgSchemeRef
        {
            get
            {
                return new ReadOnlyCollection<IStructureReference>(this.orgSchemeRef);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The convert list.
        /// </summary>
        /// <param name="inputList">
        /// The input list. 
        /// </param>
        /// <returns>
        /// The <see cref="IList"/> . 
        /// </returns>
        private IList<IStructureReference> ConvertList(IList<ICrossReference> inputList)
        {
            IList<IStructureReference> returnList = new List<IStructureReference>();
            if (inputList != null)
            {
                foreach (ICrossReference currentCrossReference in inputList)
                {
                    returnList.Add(currentCrossReference.CreateMutableInstance());
                }
            }

            return returnList;
        }

        #endregion
    }
}