// -----------------------------------------------------------------------
// <copyright file="ReportPeriodTargetMutableCore.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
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
        private DateTime? _endTime;

        /// <summary>
        ///     The start time.
        /// </summary>
        private DateTime? _startTime;

        /// <summary>
        ///     The text type.
        /// </summary>
        private TextType _textType;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportPeriodTargetMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The agencySchemeMutable target.
        /// </param>
        public ReportPeriodTargetMutableCore(IReportPeriodTarget objTarget)
            : base(objTarget)
        {
            this._textType = objTarget.TextType;
            if (objTarget.StartTime != null)
            {
                this._startTime = objTarget.StartTime.Date;
            }

            if (objTarget.EndTime != null)
            {
                this._startTime = objTarget.EndTime.Date;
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
                return this._endTime;
            }

            set
            {
                this._endTime = value;
            }
        }

        /// <summary>
        ///     Gets or sets the start time.
        /// </summary>
        public virtual DateTime? StartTime
        {
            get
            {
                return this._startTime;
            }

            set
            {
                this._startTime = value;
            }
        }

        /// <summary>
        ///     Gets or sets the text type.
        /// </summary>
        public virtual TextType TextType
        {
            get
            {
                return this._textType;
            }

            set
            {
                this._textType = value;
            }
        }
    }
}