// -----------------------------------------------------------------------
// <copyright file="MappedRelationshipMutableCore.cs" company="EUROSTAT">
//   Date Created : 2013-05-09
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

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary> 
    ///  Defines a relationship between one or more source values (in combination) which are the equivalent to one or more
    ///  target values (in combination)
    /// </summary> 
    public class MappedRelationshipMutableCore : AnnotableMutableCore, IMappedRelationshipMutableObject
    {
        private static readonly long serialVersionUID = 1l;
        private string validFrom;
        private string validTo;
        private IList<IMappedValueMutableObject> sourceValue = new List<IMappedValueMutableObject>();
        private IList<string> targetValue;

        public MappedRelationshipMutableCore() 
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.RelationshipMap))
        {
        }

        public MappedRelationshipMutableCore(IMappedRelationshipObject sdmxObject, IRepresentationMapMutableObject parent)
                : base(sdmxObject)
        {
            if (sdmxObject.ValidityPeriod != null)
            {
                if (sdmxObject.ValidityPeriod.HasStartPeriod())
                {
                    this.validFrom = sdmxObject.ValidityPeriod.GetStartPeriod().DateInSdmxFormat;
                }
                if (sdmxObject.ValidityPeriod.HasStartPeriod())
                {
                    this.validTo = sdmxObject.ValidityPeriod.GetEndPeriod().DateInSdmxFormat;
                }
            }
            foreach (IMappedValueObject mappedValue in sdmxObject.SourceValue)
            {
                this.sourceValue.Add(new MappedValueMutableCore(mappedValue));
            }
            this.targetValue = new List<string>(sdmxObject.TargetValue);
        }
     
        public void ReverseMapping(ISet<string> validSources)
        {
            IList<IMappedValueMutableObject> sourceValueCopy = sourceValue;

            this.sourceValue = new List<IMappedValueMutableObject>();
            foreach (string targetValue in targetValue)
            {
                this.sourceValue.Add(new MappedValueMutableCore().SetValue(targetValue));
            }

            this.targetValue = new List<string>();
            foreach (IMappedValueMutableObject sourceValue in sourceValueCopy)
            {
                string value = sourceValue.Value;
                if (sourceValue.StartIndex > 0 || sourceValue.EndIndex > 0)
                {
                    //TODO 
                }
                this.targetValue.Add(value);
            }
        }
       
        public string ValidFrom => validFrom;
              
        public IMappedRelationshipMutableObject SetValidFrom(string period)
        {
            this.validFrom = period;
            return this;
        }

        public string ValidTo => validTo;      
       
        public IMappedRelationshipMutableObject SetValidTo(string period)
        {
            this.validTo = period;
            return this;
        }

        public IList<IMappedValueMutableObject> SourceValue => sourceValue;
       
        public IMappedRelationshipMutableObject SetSourceValue(IList<IMappedValueMutableObject> sourceValue)
        {
            this.sourceValue = sourceValue;
            return this;
        }
       
        public IMappedValueMutableObject AddSourceValue()
        {
            IMappedValueMutableObject newRelationship = new MappedValueMutableCore();
            if (this.sourceValue == null)
            {
                this.sourceValue = new List<IMappedValueMutableObject>();
            }
            this.sourceValue.Add(newRelationship);
            return newRelationship;
        }

        public IList<string> TargetValue => targetValue;
       
        public IMappedRelationshipMutableObject SetTargetValue(IList<string> targetValue)
        {
            this.targetValue = targetValue;
            return this;
        }
       
        public IMappedRelationshipMutableObject AddTargetValue(string value)
        {
            if (this.targetValue == null)
            {
                this.targetValue = new List<string>();
            }
            this.targetValue.Add(value);
            return this;
        }
    }

}