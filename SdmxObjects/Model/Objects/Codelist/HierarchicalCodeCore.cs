// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HierarchicalCodeBeanImpl.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   ICodeRef represents a Codelist item in a IHierarchicalCodelistObject, named from the 2.0 SDMX Schema (in 2.1 it is called a HierarchicalCode).
//   It can have child CodeRefObjects.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Codelist
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text.RegularExpressions;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.structure;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///   ICodeRef represents a Codelist item in a IHierarchicalCodelistObject, named from the 2.0 SDMX Schema (in 2.1 it is called a HierarchicalCode).
    ///   It can have child CodeRefObjects.
    /// </summary>
    [Serializable]
    public class HierarchicalCodeCore : IdentifiableCore, IHierarchicalCode
    {
        #region Fields

        /// <summary>
        ///   The code refs.
        /// </summary>
        private readonly IList<IHierarchicalCode> codeRefs;

        /// <summary>
        ///   The codelist alias ref.
        /// </summary>
        private readonly string codelistAliasRef;

        /// <summary>
        ///   The level ref.
        /// </summary>
        private readonly string levelRef;

        /// <summary>
        ///   The valid from.
        /// </summary>
        private readonly ISdmxDate validFrom;

        /// <summary>
        ///   The valid to.
        /// </summary>
        private readonly ISdmxDate validTo;

        /// <summary>
        ///   The code id.
        /// </summary>
        private string codeId;

        /// <summary>
        ///   The code reference.
        /// </summary>
        private ICrossReference codeReference;

        /// <summary>
        ///   The level.
        /// </summary>
        private ILevelObject level;

        #endregion

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECT                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="HierarchicalCodeCore"/> class.
        /// </summary>
        /// <param name="codeRefMutableObject">
        /// The sdmxObject. 
        /// </param>
        /// <param name="parent">
        /// The parent. 
        /// </param>
        /// <exception cref="ValidationException">
        /// Throws Validate exception.
        /// </exception>
        public HierarchicalCodeCore(ICodeRefMutableObject codeRefMutableObject, ISdmxStructure parent)
            : base(GenerateId(codeRefMutableObject, parent), parent)
        {
            this.codeRefs = new List<IHierarchicalCode>();
            try
            {
                if (codeRefMutableObject.CodeReference != null)
                {
                    this.codeReference = new CrossReferenceImpl(this, codeRefMutableObject.CodeReference);
                }

                this.codelistAliasRef = codeRefMutableObject.CodelistAliasRef;
                this.codeId = codeRefMutableObject.CodeId;

                if (codeRefMutableObject.CodeRefs != null)
                {
                    foreach (ICodeRefMutableObject currentCodeRef in codeRefMutableObject.CodeRefs)
                    {
                        this.codeRefs.Add(new HierarchicalCodeCore(currentCodeRef, this));
                    }
                }
            }
            catch (Exception th)
            {
                throw new ValidationException(th, "IsError creating structure: " + this);
            }

            try
            {
                this.Validate();
            }
            catch (ValidationException e)
            {
                throw new ValidationException(e, ExceptionCode.FailValidation, this);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Initializes a new instance of the <see cref="HierarchicalCodeCore"/> class.
        /// </summary>
        /// <param name="codeRef">
        /// The code ref. 
        /// </param>
        /// <param name="parent">
        /// The parent. 
        /// </param>
        /// <exception cref="ValidationException">
        /// Throws Validate exception.
        /// </exception>
        public HierarchicalCodeCore(HierarchicalCodeType codeRef, ISdmxStructure parent)
            : base(codeRef, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCode), parent)
        {
            this.codeRefs = new List<IHierarchicalCode>();

            // Either a Code ref is local or not
            if (codeRef.CodeID != null && codeRef.CodeID.Ref != null && codeRef.CodelistAliasRef != null)
            {
                // Local - has CodelistAliasRef and CodeID
                this.codeId = codeRef.CodeID.Ref.id;
                this.codelistAliasRef = codeRef.CodelistAliasRef;
            }

            if (codeRef.Level != null)
            {
                this.levelRef = RefUtil.CreateLocalIdReference(codeRef.Level);
            }

            if (codeRef.Code != null)
            {
                this.codeReference = RefUtil.CreateReference(this, codeRef.Code);
            }

            if (codeRef.validFrom != null)
            {
                this.validFrom = new SdmxDateCore(codeRef.validFrom.Value, TimeFormatEnumType.DateTime);
            }

            if (codeRef.validTo != null)
            {
                this.validTo = new SdmxDateCore(codeRef.validTo.Value, TimeFormatEnumType.DateTime);
            }

            // Children
            if (codeRef.HierarchicalCode != null)
            {
                foreach (HierarchicalCodeType currentCodeRef in codeRef.HierarchicalCode)
                {
                    this.codeRefs.Add(new HierarchicalCodeCore(currentCodeRef, this));
                }
            }

            try
            {
                this.Validate();
            }
            catch (ValidationException e)
            {
                throw new ValidationException(e, ExceptionCode.FailValidation, this);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Initializes a new instance of the <see cref="HierarchicalCodeCore"/> class.
        /// </summary>
        /// <param name="codeRef">
        /// The code ref. 
        /// </param>
        /// <param name="parent">
        /// The parent. 
        /// </param>
        /// <exception cref="ValidationException">
        /// Throws Validate exception.
        /// </exception>
        public HierarchicalCodeCore(CodeRefType codeRef, ISdmxStructure parent)
            : base(
                GenerateId(codeRef, parent), 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchicalCode), 
                parent)
        {
            this.codeRefs = new List<IHierarchicalCode>();
            if (codeRef.URN != null)
            {
                this.codeReference = new CrossReferenceImpl(this, codeRef.URN);
            }

            this.codeId = codeRef.CodeID;
            this.codelistAliasRef = codeRef.CodelistAliasRef;
            if (codeRef.CodeRef != null)
            {
                foreach (CodeRefType currentCodeRef in codeRef.CodeRef)
                {
                    this.codeRefs.Add(new HierarchicalCodeCore(currentCodeRef, this));
                }
            }

            if (codeRef.ValidFrom != null)
            {
                this.validFrom = new SdmxDateCore(codeRef.ValidFrom.ToString());
            }

            if (codeRef.ValidTo != null)
            {
                this.validTo = new SdmxDateCore(codeRef.ValidTo.ToString());
            }

            if (codeRef.LevelRef != null)
            {
                var hierarchy = this.GetParent<IHierarchy>(false);
			    ILevelObject lvl = hierarchy.Level;
			    levelRef = "";
                while (!lvl.Id.Equals(codeRef.LevelRef))
                {
                    levelRef += lvl.Id + ".";
                    level = lvl.ChildLevel;
			}
                levelRef += lvl.Id;
            }

            try
            {
                this.Validate();
            }
            catch (ValidationException e)
            {
                throw new ValidationException(e, ExceptionCode.FailValidation, this);
            }
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the Urn
        /// </summary>
        public sealed override Uri Urn
        {
            get
            {
                return base.Urn;
            }
        }

        /// <summary>
        ///   Gets the code id.
        /// </summary>
        public virtual string CodeId
        {
            get
            {
                return this.codeId;
            }
        }

        /// <summary>
        ///   Gets the code reference.
        /// </summary>
        public virtual ICrossReference CodeReference
        {
            get
            {
                if (this.codeReference == null)
                {
                    this.codeReference = this.GenerateCodelistReference();
                }

                return this.codeReference;
            }
        }

        /// <summary>
        ///   Gets the code refs.
        /// </summary>
        public virtual IList<IHierarchicalCode> CodeRefs
        {
            get
            {
                return new List<IHierarchicalCode>(this.codeRefs);
            }
        }

        /// <summary>
        ///   Gets the codelist alias ref.
        /// </summary>
        public virtual string CodelistAliasRef
        {
            get
            {
                return this.codelistAliasRef;
            }
        }

        /// <summary>
        ///   Gets the level in hierarchy.
        /// </summary>
        public virtual int LevelInHierarchy
        {
            get
            {
                return Regex.Split(this.GetFullIdPath(false), "\\.").Length - 1;
            }
        }

        /// <summary>
        ///   Gets the valid from.
        /// </summary>
        public virtual ISdmxDate ValidFrom
        {
            get
            {
                return this.validFrom;
            }
        }

        /// <summary>
        ///   Gets the valid to.
        /// </summary>
        public virtual ISdmxDate ValidTo
        {
            get
            {
                return this.validTo;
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
        /// <param name="includeFinalProperties"> </param>
        /// <returns>
        /// The <see cref="bool"/> . 
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null) return false;

            if (sdmxObject.StructureType == this.StructureType)
            {
                var that = (IHierarchicalCode)sdmxObject;
                if (!this.Equivalent(this.codeRefs, that.CodeRefs, includeFinalProperties))
                {
                    return false;
                }

                if (!this.Equivalent(this.codeReference, that.CodeReference))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(this.codeId, that.CodeId))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(this.validFrom, that.ValidFrom))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(this.validTo, that.ValidTo))
                {
                    return false;
                }

                var levelObject = this.GetLevel(true);

                var thatLevelObject = that.GetLevel(true);
                if (!ObjectUtil.Equivalent(levelObject, thatLevelObject))
                {
                    return false;
                }

                if (this.LevelInHierarchy != that.LevelInHierarchy)
                {
                    return false;
                }

                return this.DeepEqualsInternal(that, includeFinalProperties);
            }

            return false;
        }

        /// <summary>
        /// The get level.
        /// </summary>
        /// <param name="acceptDefault">
        /// The accept default. 
        /// </param>
        /// <returns>
        /// The <see cref="ILevelObject"/> . 
        /// </returns>
        public virtual ILevelObject GetLevel(bool acceptDefault)
        {
            if (string.IsNullOrWhiteSpace(this.levelRef))
            {
                if (!acceptDefault)
                {
                    return null;
                }

                if (this.level == null)
                {
                    var hb = this.GetParent<IHierarchy>(false);
                    this.level = hb.GetLevelAtPosition(this.LevelInHierarchy);
                }
            }

            return this.level;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generate a code id, this is either the code alias (2.0 attribute not in 2.1) if this is not present then will use the 
        ///   code id of the referenced code - if this id is the same as another id in the hierarchical level, then will postfix with an underscore
        ///   followed by an integer, starting at 2 (working it's way up until a unique id is found).
        /// </summary>
        /// <param name="codeRef">Coderef object
        /// </param>
        /// <param name="parent">Sdmx object
        /// </param>
        /// <returns>
        /// The <see cref="string"/> . 
        /// </returns>
        private static string GenerateId(CodeRefType codeRef, ISdmxObject parent)
        {
            if (!string.IsNullOrWhiteSpace(codeRef.NodeAliasID))
            {
                return codeRef.NodeAliasID;
            }

            IList<IHierarchicalCode> currentChildren = null;
            if (parent.StructureType == SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Hierarchy))
            {
                currentChildren = ((IHierarchy)parent).HierarchicalCodeObjects;
            }
            else
            {
                // ((IHierarchicalCode)parent).CodeRefs; //### EROARE ce draq face cu un apel de prop (getter)?
            }

            string codeId0 = null;
            if (!string.IsNullOrWhiteSpace(codeRef.CodeID))
            {
                codeId0 = codeRef.CodeID;
            }
            else
            {
                IStructureReference localXsRef;
                if (codeRef.URN != null)
                {
                    localXsRef = new StructureReferenceImpl(codeRef.URN);
                }
                else
                {
                    throw new ValidationException(
                        "Could not generate Hierarchical Code Id - no NodeAlias Id, Code ID, or Code URN found");
                }

                if (localXsRef.TargetReference.EnumType != SdmxStructureEnumType.Code)
                {
                    throw new ValidationException(
                        ExceptionCode.ReferenceErrorUnexpectedStructure, 
                        SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Code).Type, 
                        localXsRef.TargetReference.GetType());
                }

                codeId0 = localXsRef.ChildReference.Id;
            }

            // Check CodeId is unique 
            string inputId = codeId0;
            int i = 2;
            while (!IsCodeIdUnique(currentChildren, codeId0))
            {
                codeId0 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", inputId, string.Empty, i);
                i++;
            }

            return codeId0;
        }

        /// <summary>
        /// Generate a code id, this is either the code alias (2.0 attribute not in 2.1) if this is not present then will use the 
        ///   code id of the referenced code - if this id is the same as another id in the hierarchical level, then will postfix with an underscore
        ///   followed by an integer, starting at 2 (working it's way up until a unique id is found).
        /// </summary>
        /// <param name="codeRef">Coderef object
        /// </param>
        /// <param name="parent">Sdmx object
        /// </param>
        /// <returns>
        /// The <see cref="string"/> . 
        /// </returns>
        private static ICodeRefMutableObject GenerateId(ICodeRefMutableObject codeRef, ISdmxObject parent)
        {
            if (!string.IsNullOrWhiteSpace(codeRef.Id))
            {
                return codeRef;
            }

            IList<IHierarchicalCode> currentChildren = null;
            if (parent.StructureType == SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Hierarchy))
            {
                currentChildren = ((IHierarchy)parent).HierarchicalCodeObjects;
            }
            else
            {
                // ((IHierarchicalCode)parent).CodeRefs; //### EROARE ce draq face cu un apel de prop (getter)?
            }

            string codeId0 = null;
            if (!string.IsNullOrWhiteSpace(codeRef.CodeId))
            {
                codeId0 = codeRef.CodeId;
            }
            else
            {
                IStructureReference localXsRef;
                if (codeRef.Urn != null)
                {
                    localXsRef = new StructureReferenceImpl(codeRef.Urn);
                }
                else
                {
                    throw new ValidationException(
                        "Could not generate Hierarchical Code Id - no NodeAlias Id, Code ID, or Code URN found");
                }

                if (localXsRef.TargetReference.EnumType != SdmxStructureEnumType.Code)
                {
                    throw new ValidationException(
                        ExceptionCode.ReferenceErrorUnexpectedStructure,
                        SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Code).Type,
                        localXsRef.TargetReference.GetType());
                }

                codeId0 = localXsRef.ChildReference.Id;
            }

            // Check CodeId is unique 
            string inputId = codeId0;
            int i = 2;
            while (!IsCodeIdUnique(currentChildren, codeId0))
            {
                codeId0 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", inputId, string.Empty, i);
                i++;
            }

            codeRef.Id = codeId0;

            return codeRef;
        }

        /// <summary>
        /// The is code id unique.
        /// </summary>
        /// <param name="currentChildren">
        /// The current children. 
        /// </param>
        /// <param name="codeId0">
        /// The code id 0. 
        /// </param>
        /// <returns>
        /// The <see cref="bool"/> . 
        /// </returns>
        private static bool IsCodeIdUnique(IList<IHierarchicalCode> currentChildren, string codeId0)
        {
            if (currentChildren != null)
            {
                foreach (IHierarchicalCode currentChild in currentChildren)
                {
                    if (currentChild.Id.Equals(codeId0))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        ///   The generate codelist reference.
        /// </summary>
        /// <returns> The <see cref="ICrossReference" /> . </returns>
        private ICrossReference GenerateCodelistReference()
        {
            var hcl = (IHierarchicalCodelistObject)this.MaintainableParent;
            if (hcl.CodelistRef != null)
            {
                foreach (ICodelistRef currentCodelistRef in hcl.CodelistRef)
                {
                    if (currentCodelistRef.Alias.Equals(this.CodelistAliasRef))
                    {
                        IMaintainableRefObject codelistRef = currentCodelistRef.CodelistReference.MaintainableReference;
                        return new CrossReferenceImpl(
                            this, 
                            codelistRef.AgencyId, 
                            codelistRef.MaintainableId, 
                            codelistRef.Version, 
                            SdmxStructureEnumType.Code, 
                            this.codeId);
                    }
                }
            }

            return null;
        }

        /// <summary>
        ///   The validate.
        /// </summary>
        /// <exception cref="ValidationException">Throws Validate exception.</exception>
        private void Validate()
        {
            // Each hierarchy's coderef must have an AliasRef with CodeId, OR a URN alone.
            if (!string.IsNullOrWhiteSpace(this.codelistAliasRef))
            {
                if (string.IsNullOrWhiteSpace(this.codeId))
                {
                    throw new ValidationException(ExceptionCode.CodeRefMissingCodeId, this.ToString());
                }

                if (this.codeReference != null)
                {
                    ICrossReference generatedReference = this.GenerateCodelistReference();
                    if (!generatedReference.TargetUrn.Equals(this.codeReference.TargetUrn))
                    {
                        throw new ValidationException(
                            "Code reference was supplied both by a codelist alias ('" + this.codelistAliasRef
                            + "') and code Id ('" + this.codeId + "'), and by a code URN ('"
                            + this.codeReference.TargetUrn + "') - " + "the two references contradict each other");
                    }
                }
                else
                {
                    this.codeReference = this.CodeReference;
                    if (this.codeReference == null)
                    {
                        throw new ValidationException(
                            "Could not resolve reference to codelist with alias : " + this.codelistAliasRef);
                    }
                }
            }
            else if (this.codeReference != null)
            {
                if (!string.IsNullOrWhiteSpace(this.codeId))
                {
                    if (!this.codeReference.ChildReference.Id.Equals(this.codeId))
                    {
                        throw new ValidationException(
                            "Code id was supplied both by a code Id ('" + this.codeId + "'), and by a code URN ('"
                            + this.codeReference.TargetUrn + "') - " + "the two references contradict each other");
                    }
                }

                if (this.codeReference.TargetReference.EnumType != SdmxStructureEnumType.Code)
                {
                    throw new ValidationException(
                        ExceptionCode.ReferenceErrorUnexpectedStructure, 
                        SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Code).Type, 
                        this.codeReference.TargetReference.GetType());
                }

                this.codeId = this.codeReference.ChildReference.Id;
            }
            else
            {
                throw new ValidationException(ExceptionCode.CodeRefMissingCodeReference, this.ToString());
            }

            if (this.validFrom != null && this.validTo != null)
            {
                if (this.validFrom.IsLater(this.validTo))
                {
                    throw new ValidationException("Hierarchical Code IsError - Valid from can not be after valid to");
                }
            }

            if (!string.IsNullOrWhiteSpace(this.levelRef))
            {
                var heirarchy = this.GetParent<IHierarchy>(false);

                string[] levelSplit = this.levelRef.Split('.');
                this.level = heirarchy.GetLevelAtPosition(levelSplit.Length);
                if (this.level == null)
                {
                    throw new ValidationException(
                        "Hierarchical Code IsError - Could not find level with id '" + this.levelRef
                        +
                        "', ensure the Level Reference is dot '.' seperated e.g. L1.L2.L3 (where L1 is the Id of the first level, L2 is the Id of the second level and L3 is the id of the third level) ");
                }

                string levelFullId = this.level.GetFullIdPath(false);
                if (!levelFullId.Equals(this.levelRef))
                {
                    throw new ValidationException(
                        "Hierarchical Code IsError - Could not find level with id '" + this.levelRef
                        + "', Level id at depth '" + levelSplit.Length + "' is '" + levelFullId
                        +
                        "', ensure the Level Reference is dot '.' seperated e.g. L1.L2.L3 (where L1 is the Id of the first level, L2 is the Id of the second level and L3 is the id of the third level) ");
                }
            }
            else
            {
                var heirarchy0 = this.GetParent<IHierarchy>(false);
                if (heirarchy0.HasFormalLevels())
                {
                    int depthOfHierarchy = this.LevelInHierarchy;
                    this.level = heirarchy0.GetLevelAtPosition(depthOfHierarchy);
                    if (this.level == null)
                    {
                        throw new ValidationException(
                            "Hierarchical Code IsError - Hierarchy states that there are formal levels, but there is no level defined for a hierarchy of depth '"
                            + depthOfHierarchy + 1 + "'");
                    }
                }
            }
        }

        #endregion
    }
}