// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MetadataSetBeanImpl.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The metadata set object core.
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
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///   The metadata set object core.
    /// </summary>
    [Serializable]
    public class MetadataSetObjectCore : SdmxObjectCore, IMetadataSet
    {
        #region Fields

        /// <summary>
        ///   The data provider reference.
        /// </summary>
        private readonly ICrossReference dataProviderReference;

        /// <summary>
        ///   The publication period.
        /// </summary>
        private readonly object publicationPeriod;

        /// <summary>
        ///   The publication year.
        /// </summary>
        private readonly ISdmxDate publicationYear;

        /// <summary>
        ///   The reporting begin date.
        /// </summary>
        private readonly ISdmxDate reportingBeginDate;

        /// <summary>
        ///   The reporting end date.
        /// </summary>
        private readonly ISdmxDate reportingEndDate;

        /// <summary>
        ///   The reports.
        /// </summary>
        private readonly IList<IMetadataReport> reports;

        /// <summary>
        ///   The structure ref.
        /// </summary>
        private readonly ICrossReference structureRef;

        /// <summary>
        ///   The valid from date.
        /// </summary>
        private readonly ISdmxDate validFromDate;

        /// <summary>
        ///   The valid to date.
        /// </summary>
        private readonly ISdmxDate validToDate;

        #endregion

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataSetObjectCore"/> class.
        /// </summary>
        /// <param name="parent">
        /// The parent. 
        /// </param>
        /// <param name="createdFrom">
        /// The created from. 
        /// </param>
        /// ///
        /// <exception cref="ArgumentNullException">
        /// Throws ArgumentNullException.
        /// </exception>
        public MetadataSetObjectCore(IMetadata parent, MetadataSetType createdFrom)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataSet), parent)
        {
            if (createdFrom == null)
            {
                throw new ArgumentNullException("createdFrom");
            }

            this.reports = new List<IMetadataReport>();

            foreach (IDatasetStructureReference structurereference in parent.Header.Structures)
            {
                if (structurereference.Id.Equals(createdFrom.structureRef))
                {
                    this.structureRef = new CrossReferenceImpl(this, structurereference.StructureReference);
                    break;
                }
            }

            var reportingDate = createdFrom.reportingBeginDate as DateTime?;

            if (reportingDate != null)
            {
                this.reportingBeginDate = new SdmxDateCore(reportingDate, TimeFormatEnumType.DateTime);
            }

            reportingDate = createdFrom.reportingEndDate as DateTime?;

            if (reportingDate != null)
            {
                this.reportingEndDate = new SdmxDateCore(reportingDate, TimeFormatEnumType.DateTime);
            }

            if (createdFrom.publicationYear != null)
            {
                this.publicationYear = new SdmxDateCore(createdFrom.publicationYear, TimeFormatEnumType.DateTime);
            }

            if (createdFrom.validFromDate != null)
            {
                this.validFromDate = new SdmxDateCore(createdFrom.validFromDate, TimeFormatEnumType.DateTime);
            }

            if (createdFrom.validToDate != null)
            {
                this.validToDate = new SdmxDateCore(createdFrom.validToDate, TimeFormatEnumType.DateTime);
            }

            // FUNC Publication Period
            this.publicationPeriod = createdFrom.publicationPeriod;

            if (createdFrom.DataProvider != null)
            {
                if (createdFrom.DataProvider.URN != null && createdFrom.DataProvider.URN.Count > 0)
                {
                    this.dataProviderReference = new CrossReferenceImpl(this, createdFrom.DataProvider.URN[0]);
                }
                else
                {
                    RefBaseType baseType = createdFrom.DataProvider.Ref;
                    this.dataProviderReference = new CrossReferenceImpl(
                        this, 
                        baseType.agencyID, 
                        baseType.id, 
                        baseType.version, 
                        SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataProvider));
                }
            }

            if (ObjectUtil.ValidCollection(createdFrom.Report))
            {
                foreach (ReportType currentReport in createdFrom.Report)
                {
                    this.reports.Add(new MetadataReportObjectCore(this, currentReport));
                }
            }

            this.Validate();
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets the data provider reference.
        /// </summary>
        public virtual ICrossReference DataProviderReference
        {
            get
            {
                return this.dataProviderReference;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///   Gets the msd reference.
        /// </summary>
        public virtual ICrossReference MsdReference
        {
            get
            {
                return this.structureRef;
            }
        }

        /// <summary>
        ///   Gets the publication period.
        /// </summary>
        public virtual object PublicationPeriod
        {
            get
            {
                return this.publicationPeriod;
            }
        }

        /// <summary>
        ///   Gets the publication year.
        /// </summary>
        public virtual ISdmxDate PublicationYear
        {
            get
            {
                return this.publicationYear;
            }
        }

        /// <summary>
        ///   Gets the reporting begin date.
        /// </summary>
        public virtual ISdmxDate ReportingBeginDate
        {
            get
            {
                return this.reportingBeginDate;
            }
        }

        /// <summary>
        ///   Gets the reporting end date.
        /// </summary>
        public virtual ISdmxDate ReportingEndDate
        {
            get
            {
                return this.reportingEndDate;
            }
        }

        /// <summary>
        ///   Gets the reports.
        /// </summary>
        public virtual IList<IMetadataReport> Reports
        {
            get
            {
                return new List<IMetadataReport>(this.reports);
            }
        }

        /// <summary>
        ///   Gets the valid from date.
        /// </summary>
        public virtual ISdmxDate ValidFromDate
        {
            get
            {
                return this.validFromDate;
            }
        }

        /// <summary>
        ///   Gets the valid to date.
        /// </summary>
        public virtual ISdmxDate ValidToDate
        {
            get
            {
                return this.validToDate;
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
            if (!ObjectUtil.ValidCollection(this.reports))
            {
                throw new ValidationException("Metadata Set requires at least one Report");
            }

            if (this.structureRef == null)
            {
                throw new ValidationException("Metadata Set requires a reference to an MSD");
            }

            if (this.structureRef.TargetReference != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Msd))
            {
                throw new ValidationException("Metadata Set reference must be a reference to an MSD");
            }
        }

        #endregion
    }
}