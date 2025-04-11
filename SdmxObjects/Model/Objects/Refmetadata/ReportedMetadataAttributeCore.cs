// -----------------------------------------------------------------------
// <copyright file="IReportedMetadataAttributeObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Refmetadata
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Refmetadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Refmetadata;
    using Org.Sdmxsource.Sdmx.Sdmxobjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util;

    public class ReportedMetadataAttributeCore
        : IdentifiableCore, IReportedMetadataAttributeObject
    {

        private string value;
        private ITextTypeObject structuredValue;
        private IList<IReportedMetadataAttributeObject> attributes;


        public ReportedMetadataAttributeCore(IReportedMetadataAttributeMutableObject sdmxObject, IReportedMetadataSetObject parent)
                : this(parent, sdmxObject)
        {
        }

        private ReportedMetadataAttributeCore(IIdentifiableObject parent, IReportedMetadataAttributeMutableObject sdmxObject) : base(sdmxObject, parent)
        {
            if (ObjectUtil.ValidString(sdmxObject.Value))
            {
                this.value = sdmxObject.Value;
            }
            if (sdmxObject.StructuredValues != null)
            {
                this.structuredValue = new TextTypeCore("structuredvalue", sdmxObject.StructuredValues, this);
            }
            if (ObjectUtil.ValidCollection(sdmxObject.Attributes))
            {
                this.attributes = new List<IReportedMetadataAttributeObject>(sdmxObject.Attributes.Count);
                foreach (IReportedMetadataAttributeMutableObject currentAttr in sdmxObject.Attributes)
                {
                    this.attributes.Add(new ReportedMetadataAttributeCore(this, currentAttr));
                }
            }
            try
            {
                Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            if (ObjectUtil.ValidString(value))
            {
                if (structuredValue != null)
                {
                    throw new SdmxSemmanticException("Metadata Attribute can not contain both structured text and simple values");
                }
            }
            else
            {
                value = null;
            }
            if (attributes == null)
            {
                this.attributes = new List<IReportedMetadataAttributeObject>();
            }
            else
            {
                this.attributes = new List<IReportedMetadataAttributeObject>(attributes);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        //@Override
        public bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }
            if (sdmxObject.StructureType == this.StructureType)
            {
                IReportedMetadataAttributeObject that = (IReportedMetadataAttributeObject)sdmxObject;
                bool returnVal = true;
                if (!base.Equivalent(this.StructuredValue, that.StructuredValue, includeFinalProperties, diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(this.Value, that.Value, "value", diff))
                {
                    returnVal = false;
                }
                return base.DeepEqualsInternal(that, includeFinalProperties, diff) && returnVal;
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS								 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
       
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            base.AddToCompositeSet(this.Attributes, composites);
            return composites;
        }

        public bool IsPresentational()
        {
            // default
            return Value == null && StructuredValue == null;
        }

        public IList<ITextTypeWrapper> AllTextTypes
        {
            get
            {
                if (structuredValue != null)
                {
                    return structuredValue.Text;
                }
                return base.AllTextTypes;
            }            
        }
       
        public string Value => this.value;
            
        public ITextTypeObject StructuredValue => structuredValue;
          
        public IList<IReportedMetadataAttributeObject> Attributes => this.Attributes;
        
    }

}