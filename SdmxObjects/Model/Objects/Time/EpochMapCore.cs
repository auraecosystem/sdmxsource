// -----------------------------------------------------------------------
// <copyright file="EpochMapCore.cs" company="EUROSTAT">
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
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Diff;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Time;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Time
{
    /// <summary>
    /// <inheritdoc/>
    /// </summary>

    public class EpochMapCore : TimeComponentMapCore, IEpochMapObject
    {
        private ISdmxDate basePeriod;
        private EPOCH epochInterval;

        public EpochMapCore(IEpochMapMutableObject bean, IStructureMapV3Object parent) : base(bean, parent)
        {
            if (bean.BasePeriod != null)
            {
                basePeriod = new SdmxDateCore(bean.BasePeriod);
            }
            epochInterval = bean.EpochInterval;
            Validate();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                               /////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            if (basePeriod == null)
            {
                throw new SdmxSemmanticException("Epoch Map missing base period");
            }
            if (epochInterval == null)
            {
                throw new SdmxSemmanticException("Epoch Map missing epoch interval");
            }
            if (!ObjectUtil.ValidOneString(OutputFrequencyDimId, OutputFrequencyId))
            {
                throw new SdmxSemmanticException("Output Frequency Id or Output Frequency Dimension is required");
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                              /////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        public override bool DeepEquals(ISdmxObject bean, bool includeFinalProperties, IDiffReport diff)
        {
            if (bean == null)
            {
                return false;
            }
            if (bean.StructureType == this.StructureType)
            {
                IEpochMapObject that = (IEpochMapObject)bean;
                bool returnVal = true;
                if (!Equivalent(basePeriod, that.BasePeriod, "Base Period", diff))
                {
                    returnVal = false;
                }
                if (!Equivalent(epochInterval, that.EpochInterval, "Epoch Interval", diff))
                {
                    returnVal = false;
                }
                return base.DeepEqualsInternal(that, includeFinalProperties, diff) && returnVal;
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS                                 /////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        
        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public ISdmxDate BasePeriod => basePeriod;

        public string Key => null;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public EPOCH EpochInterval => epochInterval;
    }

}
