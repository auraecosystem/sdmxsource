// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ConstraintBeanImpl.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The constraint object core.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry
{
    using System;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util;

    /// <summary>
    /// The constraint object core.
    /// </summary>
    /// <typeparam name="T">Generic type param of type IMaintainableObject
    /// </typeparam>
    /// <typeparam name="K">Generic type param of type IMaintainableMutableObject
    /// </typeparam>
    [Serializable]
    public abstract class ConstraintObjectCore<T, K> : MaintainableObjectCore<T, K>, IConstraintObject
        where T : IMaintainableObject 
        where K : IMaintainableMutableObject
    {
        #region Fields

        /// <summary>
        ///   The _constraint attachment.
        /// </summary>
        private readonly IConstraintAttachment _constraintAttachment;

        /// <summary>
        ///   The _excluded series keys.
        /// </summary>
        private readonly IConstraintDataKeySet _excludedSeriesKeys;

        /// <summary>
        ///   The _included series keys.
        /// </summary>
        private readonly IConstraintDataKeySet _includedSeriesKeys;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintObjectCore{T,K}"/> class.
        /// </summary>
        /// <param name="agencyScheme">
        /// The agencySchemeMutable. 
        /// </param>
        /// <param name="actualLocation">
        /// The actual location. 
        /// </param>
        /// <param name="isServiceUrl">
        /// The is service url. 
        /// </param>
        public ConstraintObjectCore(IMaintainableObject agencyScheme, Uri actualLocation, bool isServiceUrl)
            : base(agencyScheme, actualLocation, isServiceUrl)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintObjectCore{T,K}"/> class.
        /// </summary>
        /// <param name="agencyMutableObject">
        /// The agencySchemeMutable. 
        /// </param>
        public ConstraintObjectCore(IConstraintMutableObject agencyMutableObject)
            : base(agencyMutableObject)
        {
            if (agencyMutableObject.IncludedSeriesKeys != null && agencyMutableObject.IncludedSeriesKeys.ConstrainedDataKeys != null
                && agencyMutableObject.IncludedSeriesKeys.ConstrainedDataKeys.Count > 0)
            {
                this._includedSeriesKeys = new ConstraintDataKeySetCore(agencyMutableObject.IncludedSeriesKeys, this);
            }

            if (agencyMutableObject.ExcludedSeriesKeys != null && agencyMutableObject.ExcludedSeriesKeys.ConstrainedDataKeys != null
                && agencyMutableObject.ExcludedSeriesKeys.ConstrainedDataKeys.Count > 0)
            {
                this._excludedSeriesKeys = new ConstraintDataKeySetCore(agencyMutableObject.ExcludedSeriesKeys, this);
            }

            if (agencyMutableObject.ConstraintAttachment != null)
            {
                this._constraintAttachment = new ConstraintAttachmentCore(agencyMutableObject.ConstraintAttachment, this);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConstraintObjectCore{T,K}"/> class.
        /// </summary>
        /// <param name="createdFrom">
        /// The created from. 
        /// </param>
        /// <param name="structureType">
        /// The structure type. 
        /// </param>
        /// ///
        /// <exception cref="UnsupportedException">
        /// Throws UnsupportedException.
        /// </exception>
        public ConstraintObjectCore(ConstraintType createdFrom, SdmxStructureType structureType)
            : base(createdFrom, structureType)
        {
            if (ObjectUtil.ValidCollection(createdFrom.DataKeySet))
            {
                var includedKeySet = new DataKeySetType();
                var excludedKeySet = new DataKeySetType();

                foreach (DataKeySetType currentDataKeySet in createdFrom.DataKeySet)
                {
                    if (currentDataKeySet.isIncluded)
                    {
                        foreach (DistinctKeyType currentKey in currentDataKeySet.Key)
                        {
                            if (currentKey.include && currentKey.include != true)
                            {
                                excludedKeySet.Key.Add(currentKey);
                            }
                            else
                            {
                                includedKeySet.Key.Add(currentKey);
                            }
                        }
                    }
                    else
                    {
                        foreach (DistinctKeyType currentKey0 in currentDataKeySet.Key)
                        {
                            if (currentKey0.include && currentKey0.include != true)
                            {
                                excludedKeySet.Key.Add(currentKey0);
                            }
                            else
                            {
                                includedKeySet.Key.Add(currentKey0);
                            }
                        }
                    }
                }

                if (includedKeySet.Key.Count > 0)
                {
                    this._includedSeriesKeys = new ConstraintDataKeySetCore(includedKeySet, this);
                }

                if (excludedKeySet.Key.Count > 0)
                {
                    this._excludedSeriesKeys = new ConstraintDataKeySetCore(excludedKeySet, this);
                }
            }

            if (ObjectUtil.ValidCollection(createdFrom.MetadataKeySet))
            {
                // FUNC Unsupported 2.1 MetadataKeySet
                throw new UnsupportedException(ExceptionCode.Unsupported, "AttachmentConstraint - MetadataKeySet");
            }

            if (createdFrom.ConstraintAttachment != null)
            {
                this._constraintAttachment = new ConstraintAttachmentCore(createdFrom.ConstraintAttachment, this);
            }
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets the constraint attachment.
        /// </summary>
        public virtual IConstraintAttachment ConstraintAttachment
        {
            get
            {
                return this._constraintAttachment;
            }
        }

        /// <summary>
        ///   Gets the excluded series keys.
        /// </summary>
        public virtual IConstraintDataKeySet ExcludedSeriesKeys
        {
            get
            {
                return this._excludedSeriesKeys;
            }
        }

        /// <summary>
        ///   Gets the included series keys.
        /// </summary>
        public virtual IConstraintDataKeySet IncludedSeriesKeys
        {
            get
            {
                return this._includedSeriesKeys;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The deep equals internal.
        /// </summary>
        /// <param name="constraintObject">
        /// The agencySchemeMutable. 
        /// </param>
        /// <returns>
        /// The <see cref="bool"/> . 
        /// </returns>
        protected internal bool DeepEqualsInternal(IConstraintObject constraintObject)
        {
            if (constraintObject.StructureType == this.StructureType)
            {
                IConstraintObject that = constraintObject;
                if (!this.Equivalent(this._includedSeriesKeys, that.IncludedSeriesKeys))
                {
                    return false;
                }

                if (!this.Equivalent(this._excludedSeriesKeys, that.ExcludedSeriesKeys))
                {
                    return false;
                }

                if (!this.Equivalent(this._constraintAttachment, that.ConstraintAttachment))
                {
                    return false;
                }

                return DeepEqualsInternal(that);
            }

            return false;
        }

        #endregion
    }
}