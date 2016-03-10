// -----------------------------------------------------------------------
// <copyright file="ReportPeriodTargetMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The report period target mutable core.
    /// </summary>
    [Serializable]
    public class ReportPeriodTargetMutableCore : IdentifiableMutableCore, IReportPeriodTargetMutableObject
    {
        /// <summary>
        ///     The end time.
        /// </summary>
        private DateTime? endTime;

        /// <summary>
        ///     The start time.
        /// </summary>
        private DateTime? startTime;

        /// <summary>
        ///     The text type.
        /// </summary>
        private TextType textType;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportPeriodTargetMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The agencySchemeMutable target.
        /// </param>
        public ReportPeriodTargetMutableCore(IReportPeriodTarget objTarget)
            : base(objTarget)
        {
            this.textType = objTarget.TextType;
            if (objTarget.StartTime != null)
            {
                this.startTime = objTarget.StartTime.Date;
            }

            if (objTarget.EndTime != null)
            {
                this.startTime = objTarget.EndTime.Date;
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportPeriodTargetMutableCore" /> class.
        /// </summary>
        public ReportPeriodTargetMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ReportPeriodTarget))
        {
        }

        /// <summary>
        ///     Gets or sets the end time.
        /// </summary>
        public virtual DateTime? EndTime
        {
            get
            {
                return this.endTime;
            }

            set
            {
                this.endTime = value;
            }
        }

        /// <summary>
        ///     Gets or sets the start time.
        /// </summary>
        public virtual DateTime? StartTime
        {
            get
            {
                return this.startTime;
            }

            set
            {
                this.startTime = value;
            }
        }

        /// <summary>
        ///     Gets or sets the text type.
        /// </summary>
        public virtual TextType TextType
        {
            get
            {
                return this.textType;
            }

            set
            {
                this.textType = value;
            }
        }
    }
}