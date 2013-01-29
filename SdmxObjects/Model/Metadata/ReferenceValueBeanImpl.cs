// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReferenceValueBeanImpl.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The reference value object core.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Metadata
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.MetaData.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///   The reference value object core.
    /// </summary>
    [Serializable]
    public class ReferenceValueObjectCore : SdmxObjectCore, IReferenceValue
    {
        #region Fields

        /// <summary>
        ///   The constraint reference.
        /// </summary>
        private readonly ICrossReference constraintReference;

        /// <summary>
        ///   The data keys.
        /// </summary>
        private readonly IList<IDataKey> dataKeys;

        /// <summary>
        ///   The dataset id.
        /// </summary>
        private readonly string datasetId;

        /// <summary>
        ///   The id.
        /// </summary>
        private readonly string id;

        /// <summary>
        ///   The identifiable reference.
        /// </summary>
        private readonly ICrossReference identifiableReference;

        #endregion

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceValueObjectCore"/> class.
        /// </summary>
        /// <param name="parent">
        /// The parent. 
        /// </param>
        /// <param name="type">
        /// The type. 
        /// </param>
        public ReferenceValueObjectCore(ITarget parent, ReferenceValueType type)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataReferenceValue), parent)
        {
            this.dataKeys = new List<IDataKey>();
            this.id = type.id;
            if (type.ConstraintContentReference != null)
            {
                this.constraintReference = RefUtil.CreateReference(this, type.ConstraintContentReference);
            }

            if (type.ObjectReference != null)
            {
                this.identifiableReference = RefUtil.CreateReference(this, type.ObjectReference);
            }

            if (type.DataSetReference != null)
            {
                this.datasetId = type.DataSetReference.ID;
                this.identifiableReference = RefUtil.CreateReference(this, type.DataSetReference.DataProvider);
            }

            if (type.DataKey != null)
            {
                foreach (ComponentValueSetType cvst in type.DataKey.KeyValue)
                {
                    this.dataKeys.Add(new DataKeyObjectCore(this, cvst));
                }
            }

            this.Validate();
        }

        #endregion

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATE                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        #region Public Properties

        /// <summary>
        ///   Gets the content constraint reference.
        /// </summary>
        public ICrossReference ContentConstraintReference
        {
            get
            {
                return this.constraintReference;
            }
        }

        /// <summary>
        ///   Gets a value indicating whether content constriant reference.
        /// </summary>
        public bool ContentConstriantReference
        {
            get
            {
                return this.constraintReference != null;
            }
        }

        /// <summary>
        ///   Gets the data keys.
        /// </summary>
        public IList<IDataKey> DataKeys
        {
            get
            {
                return new List<IDataKey>(this.dataKeys);
            }
        }

        /// <summary>
        ///   Gets a value indicating whether datakey reference.
        /// </summary>
        public bool DatakeyReference
        {
            get
            {
                return this.dataKeys.Count > 0;
            }
        }

        /// <summary>
        ///   Gets the dataset id.
        /// </summary>
        public string DatasetId
        {
            get
            {
                return this.datasetId;
            }
        }

        /// <summary>
        ///   Gets a value indicating whether dataset reference.
        /// </summary>
        public bool DatasetReference
        {
            get
            {
                return !string.IsNullOrWhiteSpace(this.datasetId);
            }
        }

        /// <summary>
        ///   Gets the id.
        /// </summary>
        public string Id
        {
            get
            {
                return this.id;
            }
        }

        /// <summary>
        ///   Gets the identifiable reference.
        /// </summary>
        public ICrossReference IdentifiableReference
        {
            get
            {
                return this.identifiableReference;
            }
        }

        /// <summary>
        ///   Gets a value indicating whether is identifiable reference.
        /// </summary>
        public bool IsIdentifiableReference
        {
            get
            {
                return !this.DatasetReference && this.identifiableReference != null;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        ///   The validate.
        /// </summary>
        /// <exception cref="ValidationException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(this.id))
            {
                throw new ValidationException("Metadata Report must have an Id");
            }

            if (!string.IsNullOrWhiteSpace(this.datasetId))
            {
                if (this.identifiableReference == null)
                {
                    throw new ValidationException("A dataset id was provided without reference to a data provider");
                }

                if (this.dataKeys.Count > 0)
                {
                    throw new ValidationException(
                        "Metadata Refernce Value can not reference both a data key and a dataset");
                }
            }
            else if (this.dataKeys.Count > 0)
            {
                if (this.identifiableReference != null)
                {
                    throw new ValidationException(
                        "Metadata Refernce Value can not reference both a data key and an identifiable reference");
                }
            }
            else if (this.identifiableReference == null)
            {
                // FUNC NOT strictly true, can also reference a report period
                throw new ValidationException(
                    "Metadata Refernce Value must refernece either a datakey, dataset or an identifiable");
            }
        }

        #endregion
    }
}