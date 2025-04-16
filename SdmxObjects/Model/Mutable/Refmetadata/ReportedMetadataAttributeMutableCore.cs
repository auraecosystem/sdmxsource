// -----------------------------------------------------------------------
// <copyright file="IReportedMetadataAttributeMutableObject.cs" company="EUROSTAT">
//   Date Created : 2025-04-04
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
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Refmetadata
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Refmetadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Refmetadata;
    using Org.Sdmxsource.Sdmx.Sdmxobjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    public class ReportedMetadataAttributeMutableCore : IdentifiableMutableCore, IReportedMetadataAttributeMutableObject
    {

        private string value;
        private ITextTypeMutableObject structuredValues;
        private IList<IReportedMetadataAttributeMutableObject> attributes;

        public ReportedMetadataAttributeMutableCore()
                : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ReportedMetadataAttribute))
        {
        }

        //NOTE SDMXSOURCE_SDMXCORE CHANGE: parent not used
        public ReportedMetadataAttributeMutableCore(IReportedMetadataAttributeObject sdmxObject, IReportedMetadataSetMutableObject parent) : base(sdmxObject)
        {

            this.value = sdmxObject.Value;
            if (sdmxObject.StructuredValue != null)
            {
                this.structuredValues = new TextTypeMutableCore(sdmxObject.StructuredValue, this);
            }
        }

        public string Value => this.value;

        public IReportedMetadataAttributeMutableObject SetValue(string value)
        {
            this.value = value;
            return this;
        }

        public ITextTypeMutableObject StructuredValues => this.structuredValues;

        public IReportedMetadataAttributeMutableObject SetStructuredValues(ITextTypeMutableObject values)
        {
            this.structuredValues = values;
            return this;
        }
    
        public IList<IReportedMetadataAttributeMutableObject> Attributes => this.attributes;
             
        public IReportedMetadataAttributeMutableObject SetAttributes(IList<IReportedMetadataAttributeMutableObject> attributes)
        {
            this.attributes = attributes;
            return this;
        }
      
        public IReportedMetadataAttributeMutableObject AddAttribute(IReportedMetadataAttributeMutableObject attribute)
        {
            if (this.attributes == null)
            {
                this.attributes = new List<IReportedMetadataAttributeMutableObject>();
            }
            this.attributes.Add(attribute);
            return this;
        }
      
        public IReportedMetadataAttributeMutableObject AddStructuredValue(string locale, string text)
        {
            if (this.structuredValues == null)
            {
                this.structuredValues = new TextTypeMutableCore();
            }
            this.structuredValues.AddText(new TextTypeWrapperMutableCore(locale, text));
            return this;
        }

    }
}