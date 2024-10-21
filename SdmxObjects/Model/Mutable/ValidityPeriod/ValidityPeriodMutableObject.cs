// -----------------------------------------------------------------------
// <copyright file="ValidityPeriodMutableCore.cs" company="EUROSTAT">
//   Date Created : 2024-07-18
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.ValidityPeriod
{
    using System;


    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ValidityPeriod;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Util.Attributes;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public abstract class ValidityPeriodMutableCore : NameableMutableCore, IValidityPeriodMutableObject
    {
        private static readonly long serialVersionUID = 13L;
        private DateTime? startDate;
        private DateTime? endDate;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="structureType"></param>
        public ValidityPeriodMutableCore(SdmxStructureType structureType) : base(structureType) { }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="bean"></param>
        /// <param name="validityPeriod"></param>
        public ValidityPeriodMutableCore(IItemObject bean, ISdmxPeriod validityPeriod) : base(bean)
        {
            if (validityPeriod != null)
            {
                if (validityPeriod.GetStartPeriod() != null)
                {
                    this.startDate = validityPeriod.GetStartPeriod().Date;
                }
                if (validityPeriod.GetEndPeriod() != null)
                {
                    this.endDate = validityPeriod.GetEndPeriod().Date;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="objTarget"></param>
        public ValidityPeriodMutableCore([ValidatedNotNull] INameableObject objTarget) : base(objTarget)
        {
        }

        private void ProcessValidityPeriodAnnotations(IAnnotationMutableObject bean)
        {
            if (!(this is IValidityPeriodMutableObject))
            {
                return;
            }

            if (this is ICode)
            {
                // Implementation specific to CodeBean if any
            }
            else
            {
                string title = bean.Title;
                if (!title.Contains('/'))
                {
                    throw new Exception("Validity formatting error, title expects '/' to separate from and to period");
                }
                string[] titleSplit = title.Split('/');
                string startDate = titleSplit[0];
                string endDate = titleSplit.Length == 1 ? null : titleSplit[1];

                if (ObjectUtil.ValidString(startDate))
                {
                    this.startDate = DateUtil.FormatDate(startDate, true);
                }

                if (ObjectUtil.ValidString(endDate))
                {
                    bool isStartOfPeriod = false;
                    if (endDate != null && endDate.Contains("T") && endDate[endDate.Length - 1] != 'T')
                    {
                        isStartOfPeriod = true;
                    }
                    this.endDate = DateUtil.FormatDate(endDate, isStartOfPeriod);
                }
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public IValidityPeriodMutableObject SetEndDate(DateTime? endDate)
        {
            this.endDate = endDate;
            return this;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="startDate"></param>
        /// <returns></returns>
        public IValidityPeriodMutableObject SetStartDate(DateTime? startDate)
        {
            this.startDate = startDate;
            return this;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public DateTime? EndDate => endDate;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public DateTime? StartDate=> startDate;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public bool HasValidityPeriod { get; set; }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public ISdmxPeriod GetSdmxPeriod()
        {
            ISdmxDate startDateObj = null;
            ISdmxDate endDateObj = null;
            ISdmxPeriod period = null;

            if (startDate.HasValue)
            {
                startDateObj = new SdmxDateCore(startDate.Value, TimeFormat.DateTime);
            }
            if (endDate.HasValue)
            {
                endDateObj = new SdmxDateCore(endDate.Value, TimeFormat.DateTime);
            }
            if (ObjectUtil.ValidObject(startDateObj, endDateObj))
            {
                period = new SdmxPeriodCore(startDateObj, endDateObj);
            }
            return period;
        }
        

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="title"></param>
        /// <param name="type"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public override IAnnotationMutableObject AddAnnotation(string title, string type, string url)
        {
            var addAnnotation = base.AddAnnotation(title, type, url);

            if (type.Equals("FR_VALIDITY_PERIOD"))
            {
                this.ProcessValidityPeriodAnnotations(addAnnotation);
            }
            return addAnnotation;
        }
    }

}
