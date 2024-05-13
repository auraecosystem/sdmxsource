// -----------------------------------------------------------------------
// <copyright file="MappedRelationshipMutableCore.cs" company="EUROSTAT">
//   Date Created : 2024-05-09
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
        private string _validFrom;
        private string _validTo;
        private IList<IMappedValueMutableObject> _sourceValue = new List<IMappedValueMutableObject>();
        private IList<string> _targetValue;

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
                    this._validFrom = sdmxObject.ValidityPeriod.GetStartPeriod().DateInSdmxFormat;
                }
                if (sdmxObject.ValidityPeriod.HasStartPeriod())
                {
                    this._validTo = sdmxObject.ValidityPeriod.GetEndPeriod().DateInSdmxFormat;
                }
            }
            foreach (IMappedValueObject mappedValue in sdmxObject.SourceValue)
            {
                this._sourceValue.Add(new MappedValueMutableCore(mappedValue));
            }
            this._targetValue = new List<string>(sdmxObject.TargetValue);
        }
     
        public void ReverseMapping(ISet<string> validSources)
        {
            IList<IMappedValueMutableObject> sourceValueCopy = _sourceValue;

            this._sourceValue = new List<IMappedValueMutableObject>();
            foreach (string targetValue in _targetValue)
            {
                var mappedValueMutable = new MappedValueMutableCore
                {
                    Value = targetValue
                };
                this._sourceValue.Add(mappedValueMutable);
            }

            this._targetValue = new List<string>();
            foreach (IMappedValueMutableObject sourceValue in sourceValueCopy)
            {
                string value = sourceValue.Value;
                if (sourceValue.StartIndex > 0 || sourceValue.EndIndex > 0)
                {
                    //TODO 
                }
                this._targetValue.Add(value);
            }
        }
       
        public string ValidFrom
        {
            get => _validFrom;
            set => _validFrom = value;
        }
                  
        public string ValidTo 
        {
            get => _validTo;
            set => _validTo = value;
        }     
           
        public IList<IMappedValueMutableObject> SourceValue
        {
            get => _sourceValue;
            set => _sourceValue = value;
        }
                
        public IMappedValueMutableObject AddSourceValue()
        {
            IMappedValueMutableObject newRelationship = new MappedValueMutableCore();
            if (this._sourceValue == null)
            {
                this._sourceValue = new List<IMappedValueMutableObject>();
            }
            this._sourceValue.Add(newRelationship);
            return newRelationship;
        }

        public IList<string> TargetValue
        {
            get => _targetValue;
            set => _targetValue = value;
        }
            
        public IMappedRelationshipMutableObject AddTargetValue(string value)
        {
            if (this._targetValue == null)
            {
                this._targetValue = new List<string>();
            }
            this._targetValue.Add(value);
            return this;
        }
    }

}