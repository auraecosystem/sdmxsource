// -----------------------------------------------------------------------
// <copyright file="TimeComponentMapCore.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-25
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Diff;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Time;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Util.Objects;
using Org.Sdmxsource.Util.Object;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Time
{
    public abstract class TimeComponentMapCore : AnnotableCore, ITimeComponentMapObject
    {
        private string sourceComponent;
        private string targetComponent;
        private string outputFrequencyId;
        private string outputFrequencyDimId;
        private PERIOD_POSITION? periodResolution;

        protected TimeComponentMapCore(ITimeComponentMapMutableObject bean, IStructureMapV3Object parent) : base(bean, parent)
        {
            sourceComponent = bean.SourceComponent;
            targetComponent = bean.TargetComponent;
            outputFrequencyId = bean.OutputFrequencyId;
            outputFrequencyDimId = bean.OutputFrequencyDimId;
            periodResolution = bean.PeriodResolution;
            Validate();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                               /////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            if (sourceComponent == null)
            {
                throw new SdmxSemmanticException("Missing Source Component from mapping");
            }
            if (targetComponent == null)
            {
                throw new SdmxSemmanticException("Missing Target Component from mapping");
            }
            sourceComponent = StringUtil.ManualIntern(ValidationUtil.CleanAndValidateId(sourceComponent, false));
            targetComponent = StringUtil.ManualIntern(ValidationUtil.CleanAndValidateId(targetComponent, false));
            if (!string.IsNullOrEmpty(outputFrequencyId) && !string.IsNullOrEmpty(outputFrequencyDimId))
            {
                throw new SdmxSemmanticException("Output Frequency Id is mutually exclusive with Output Frequency Dimension");
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                              /////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        protected bool DeepEqualsInternal(ITimeComponentMapObject bean, bool includeFinalProperties, IDiffReport diffReport)
        {
            bool returnVal = true;
            if (!Equivalent(sourceComponent, bean.SourceComponent, "Source Component", diffReport))
            {
                returnVal = false;
            }
            if (!Equivalent(targetComponent, bean.TargetComponent, "Target Component", diffReport))
            {
                returnVal = false;
            }
            if (!Equivalent(outputFrequencyId, bean.OutputFrequencyId, "Output Frequency Id", diffReport))
            {
                returnVal = false;
            }
            if (!Equivalent(outputFrequencyDimId, bean.OutputFrequencyDimId, "Output Frequency Dim Id", diffReport))
            {
                returnVal = false;
            }
            if (!Equivalent(periodResolution, bean.PeriodResolution, "Period Resolution", diffReport))
            {
                returnVal = false;
            }
            return base.DeepEqualsInternal(bean, includeFinalProperties, diffReport) && returnVal;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS                                 /////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public string SourceComponent => sourceComponent;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public string TargetComponent => targetComponent;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public string OutputFrequencyId => outputFrequencyId;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public string OutputFrequencyDimId => outputFrequencyDimId;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public PERIOD_POSITION? PeriodResolution => periodResolution;
    }

}
