// -----------------------------------------------------------------------
// <copyright file="TimeComponentMapMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Time
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Time;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    // Defines the rules for mapping a Component whose value defines a point in time, 
    // but where the syntax of time does not match the SDMX specification.
    // The exact rules for how the source value is formatted are defined in sub interfaces,
    // which include EpochMapMutableBean and TimePatternMapMutableBean.
    public abstract class TimeComponentMapMutableCore : AnnotableMutableCore, ITimeComponentMapMutableObject
    {
        private string sourceComponent; // The source component defining the time
        private string targetComponent; // The target component defining the time
        private string outputFrequencyId; // The output frequency ID
        private string outputFrequencyDimId; // The output frequency dimension ID
        private PERIOD_POSITION? periodResolution; // The period resolution

        public TimeComponentMapMutableCore() : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.TimeComponentMap))
        {
        }

        public TimeComponentMapMutableCore(ITimeComponentMapObject bean, IStructureMapV3Mutable parent):base(bean)
        {
            // Initialize properties from the provided bean
            this.sourceComponent = bean.SourceComponent;
            this.targetComponent = bean.SourceComponent;
            this.outputFrequencyId = bean.OutputFrequencyId;
            this.outputFrequencyDimId = bean.OutputFrequencyDimId;
            this.periodResolution = bean.PeriodResolution;
        }

        // Gets/sets the source component defining the time
        public string SourceComponent { get { return sourceComponent; } set {  sourceComponent = value; } }

        // Gets/sets the target component defining the time
        public string TargetComponent { get { return targetComponent; } set { targetComponent = value; } }

        // Gets the output frequency ID
        public string OutputFrequencyId {  get { return outputFrequencyId; } set {  outputFrequencyId = value; } }

        // Gets the output frequency dimension ID
        public string OutputFrequencyDimId { get { return outputFrequencyDimId;  } set { outputFrequencyDimId = value; } }

        // Gets the period resolution
        public PERIOD_POSITION? PeriodResolution { get { return periodResolution; } set { periodResolution = value; } }

    }

}
