// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MetadataTargetBeanImpl.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The metadata target core.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.MetadataStructure
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///   The metadata target core.
    /// </summary>
    [Serializable]
    public class MetadataTargetCore : IdentifiableCore, IMetadataTarget
    {
        #region Fields

        /// <summary>
        ///   The iconstraint content target.
        /// </summary>
        private readonly IConstraintContentTarget constraintContentTarget;

        /// <summary>
        ///   The idata set target.
        /// </summary>
        private readonly IDataSetTarget dataSetTarget;

        /// <summary>
        ///   The iidentifiable target.
        /// </summary>
        private readonly IList<IIdentifiableTarget> identifiableTarget;

        /// <summary>
        ///   The ikey descriptor values target.
        /// </summary>
        private readonly IKeyDescriptorValuesTarget keyDescriptorValuesTarget;

        /// <summary>
        ///   The ireport period target.
        /// </summary>
        private readonly IReportPeriodTarget reportPeriodTarget;

        #endregion

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECT                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataTargetCore"/> class.
        /// </summary>
        /// <param name="parent">
        /// The parent. 
        /// </param>
        /// <param name="itemMutableObject">
        /// The sdmxObject. 
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        /// Throws Validate exception.Throws Validate exception.
        /// </exception>
        public MetadataTargetCore(IIdentifiableObject parent, IMetadataTargetMutableObject itemMutableObject)
            : base(itemMutableObject, parent)
        {
            this.identifiableTarget = new List<IIdentifiableTarget>();
            if (itemMutableObject.ConstraintContentTarget != null)
            {
                this.constraintContentTarget = new ConstraintContentTargetCore(this, itemMutableObject.ConstraintContentTarget);
            }

            if (itemMutableObject.KeyDescriptorValuesTarget != null)
            {
                this.keyDescriptorValuesTarget = new KeyDescriptorValuesTargetCore(this, itemMutableObject.KeyDescriptorValuesTarget);
            }

            if (itemMutableObject.DataSetTarget != null)
            {
                this.dataSetTarget = new DataSetTargetCore(itemMutableObject.DataSetTarget, this);
            }

            if (itemMutableObject.ReportPeriodTarget != null)
            {
                this.reportPeriodTarget = new ReportPeriodTargetCore(this, itemMutableObject.ReportPeriodTarget);
            }

            if (itemMutableObject.IdentifiableTarget != null)
            {
                foreach (IIdentifiableTargetMutableObject identifiableTargetMutableObject in itemMutableObject.IdentifiableTarget)
                {
                    this.identifiableTarget.Add(new IdentifiableTargetCore(identifiableTargetMutableObject, this));
                }
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataTargetCore"/> class.
        /// </summary>
        /// <param name="metadataTarget">
        /// The sdmxObject. 
        /// </param>
        /// <param name="parent">
        /// The parent. 
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        /// Throws Validate exception.
        /// </exception>
        protected internal MetadataTargetCore(MetadataTargetType metadataTarget, IMetadataStructureDefinitionObject parent)
            : base(metadataTarget, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataTarget), parent)
        {
            this.identifiableTarget = new List<IIdentifiableTarget>();
            if (ObjectUtil.ValidCollection(metadataTarget.KeyDescriptorValuesTarget))
            {
                if (metadataTarget.KeyDescriptorValuesTarget.Count > 1)
                {
                    throw new SdmxSemmanticException(
                        "Metadata Target can not have more then one KeyDescriptorValuesTarget");
                }

                this.keyDescriptorValuesTarget =
                    new KeyDescriptorValuesTargetCore(metadataTarget.KeyDescriptorValuesTarget[0].Content, this);
            }

            if (ObjectUtil.ValidCollection(metadataTarget.DataSetTarget))
            {
                if (metadataTarget.DataSetTarget.Count > 1)
                {
                    throw new SdmxSemmanticException("Metadata Target can not have more then one DataSetTarget");
                }

                this.dataSetTarget = new DataSetTargetCore(metadataTarget.DataSetTarget[0].Content, this);
            }

            if (ObjectUtil.ValidCollection(metadataTarget.ReportPeriodTarget))
            {
                if (metadataTarget.ReportPeriodTarget.Count > 1)
                {
                    throw new SdmxSemmanticException("Metadata Target can not have more then one ReportPeriodTarget");
                }

                this.reportPeriodTarget = new ReportPeriodTargetCore(metadataTarget.ReportPeriodTarget[0].Content, this);
            }

            if (ObjectUtil.ValidCollection(metadataTarget.ConstraintContentTarget))
            {
                if (metadataTarget.DataSetTarget.Count > 1)
                {
                    throw new SdmxSemmanticException("Metadata Target can not have more then one ConstraintContentTarget");
                }

                this.constraintContentTarget = new ConstraintContentTargetCore(
                    metadataTarget.ConstraintContentTarget[0].Content, this);
            }

            if (metadataTarget.IdentifiableObjectTarget != null)
            {
                foreach (IdentifiableObjectTarget currentTarget in metadataTarget.IdentifiableObjectTarget)
                {
                    this.identifiableTarget.Add(new IdentifiableTargetCore(currentTarget.Content, this));
                }
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        #endregion

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        #region Public Properties

        /// <summary>
        ///   Gets the constraint content target.
        /// </summary>
        public virtual IConstraintContentTarget ConstraintContentTarget
        {
            get
            {
                return this.constraintContentTarget;
            }
        }

        /// <summary>
        ///   Gets the data set target.
        /// </summary>
        public virtual IDataSetTarget DataSetTarget
        {
            get
            {
                return this.dataSetTarget;
            }
        }

        /// <summary>
        ///   Gets the identifiable target.
        /// </summary>
        public virtual IList<IIdentifiableTarget> IdentifiableTarget
        {
            get
            {
                return new List<IIdentifiableTarget>(this.identifiableTarget);
            }
        }

        /// <summary>
        ///   Gets the key descriptor values target.
        /// </summary>
        public virtual IKeyDescriptorValuesTarget KeyDescriptorValuesTarget
        {
            get
            {
                return this.keyDescriptorValuesTarget;
            }
        }

        /// <summary>
        ///   Gets the report period target.
        /// </summary>
        public virtual IReportPeriodTarget ReportPeriodTarget
        {
            get
            {
                return this.reportPeriodTarget;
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
            if (sdmxObject.StructureType == this.StructureType)
            {
                var that = (IMetadataTarget)sdmxObject;
                if (!this.Equivalent(this.constraintContentTarget, that.ConstraintContentTarget, includeFinalProperties))
                {
                    return false;
                }

                if (!this.Equivalent(this.dataSetTarget, that.DataSetTarget, includeFinalProperties))
                {
                    return false;
                }

                if (!this.Equivalent(this.keyDescriptorValuesTarget, that.KeyDescriptorValuesTarget, includeFinalProperties))
                {
                    return false;
                }

                if (!this.Equivalent(this.reportPeriodTarget, that.ReportPeriodTarget, includeFinalProperties))
                {
                    return false;
                }

                if (!this.Equivalent(this.identifiableTarget, that.IdentifiableTarget, includeFinalProperties))
                {
                    return false;
                }

                return this.DeepEqualsInternal(that, includeFinalProperties);
            }

            return false;
        }

        #endregion

        #region Methods

        /// <summary>
        ///   The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (this.keyDescriptorValuesTarget == null && this.dataSetTarget == null && this.reportPeriodTarget == null
                && this.constraintContentTarget == null && !ObjectUtil.ValidCollection(this.identifiableTarget))
            {
                throw new SdmxSemmanticException(
                    "Metadata Target must provide at least one target (key descriptor values, dataset, constraint content, report period, or identifiable object)");
            }

            foreach (IIdentifiableTarget currentTarget in this.identifiableTarget)
            {
                string currentTargetId = currentTarget.Id;
                if (this.constraintContentTarget != null)
                {
                    if (currentTargetId.Equals(this.constraintContentTarget.Id))
                    {
                        throw new SdmxSemmanticException(
                            "IdentifiableTarget Id can not be the same as the ConstraintContentTarget Id: "
                            + this.constraintContentTarget.Id);
                    }
                }

                if (this.dataSetTarget != null)
                {
                    if (currentTargetId.Equals(this.dataSetTarget.Id))
                    {
                        throw new SdmxSemmanticException(
                            "IdentifiableTarget Id can not be the same as the DataSetTarget Id: "
                            + this.dataSetTarget.Id);
                    }
                }

                if (this.keyDescriptorValuesTarget != null)
                {
                    if (currentTargetId.Equals(this.keyDescriptorValuesTarget.Id))
                    {
                        throw new SdmxSemmanticException(
                            "IdentifiableTarget Id can not be the same as the KeyDescriptorValuesTarget Id: "
                            + this.keyDescriptorValuesTarget.Id);
                    }
                }

                if (this.reportPeriodTarget != null)
                {
                    if (currentTargetId.Equals(this.reportPeriodTarget.Id))
                    {
                        throw new SdmxSemmanticException(
                            "IdentifiableTarget Id can not be the same as the ReportPeriodTarget Id: "
                            + this.reportPeriodTarget.Id);
                    }
                }
            }
        }

      ///////////////////////////////////////////////////////////////////////////////////////////////////
      ////////////COMPOSITES		                     //////////////////////////////////////////////////
     ///////////////////////////////////////////////////////////////////////////////////////////////////
     
      /// <summary>
      ///   Get composites internal.
      /// </summary>
      protected override ISet<ISdmxObject> GetCompositesInternal()
      {
    	  ISet<ISdmxObject> composites = base.GetCompositesInternal();
          base.AddToCompositeSet(this.constraintContentTarget, composites);
          base.AddToCompositeSet(this.dataSetTarget, composites);
          base.AddToCompositeSet(this.keyDescriptorValuesTarget, composites);
          base.AddToCompositeSet(this.reportPeriodTarget, composites);
          base.AddToCompositeSet(this.identifiableTarget, composites);
          return composites;
      }

        #endregion
    }
}