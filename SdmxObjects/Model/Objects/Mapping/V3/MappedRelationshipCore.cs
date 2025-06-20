// -----------------------------------------------------------------------
// <copyright file="MappedRelationshipCore.cs" company="EUROSTAT">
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

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Mapping.V3
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Text;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Diff;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///  Defines a relationship between one or more source values (in combination) which are the equivalent to one or more
    ///  target values (in combination)
    /// </summary> 
    public class MappedRelationshipCore : AnnotableCore, IMappedRelationshipObject
    {        
        private ISdmxPeriod validityPeriod = SdmxPeriodCore.ALL_PERIODS;
        private IList<IMappedValueObject> sourceValue = new List<IMappedValueObject>();
        private IList<string> targetValue = new List<string>();
        private int position;

        public MappedRelationshipCore(IMappedRelationshipMutableObject sdmxObject, int position, IRepresentationMapObject parent) 
            : base(sdmxObject, parent)
        {
            this.position = position;
            this.StructureType = sdmxObject.StructureType ?? SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any);
            if (ObjectUtil.ValidString(sdmxObject.ValidFrom) || ObjectUtil.ValidString(sdmxObject.ValidTo))
            {
                validityPeriod = new SdmxPeriodCore(sdmxObject.ValidFrom, sdmxObject.ValidTo);
            }
            if (sdmxObject.SourceValue != null)
            {
                foreach (IMappedValueMutableObject mappedValue in sdmxObject.SourceValue)
                {
                    if (mappedValue != null)
                    {
                        this.sourceValue.Add(new MappedValueCore(mappedValue, this));
                    }
                }
            }
            if (sdmxObject.TargetValue != null)
            {
                this.targetValue = new List<string>(sdmxObject.TargetValue);
            }
            Validate();
        }
        
        public string GetKey()
        {
            return this.ToString();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        private void Validate()
        {
            if (!ObjectUtil.ValidCollection(sourceValue))
            {
                throw new SdmxSemmanticException("Mapped relationship missing source Value(s)");
            }
            //Target can be empty
            this.sourceValue = new ReadOnlyCollection<IMappedValueObject>(this.sourceValue);
            this.targetValue = new ReadOnlyCollection<string>(this.targetValue); 
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diff)
        {
            if (sdmxObject == null)
            {
                return false;
            }
            if (sdmxObject.StructureType == this.StructureType)
            {
                IMappedRelationshipObject that = (IMappedRelationshipObject)sdmxObject;
                bool returnVal = true;
                if (!base.Equivalent(validityPeriod.ToString(), that.ValidityPeriod.ToString(), MappedRelationshipProperties.ValidityPeriod.ToString(), diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(sourceValue, that.SourceValue, includeFinalProperties, MappedRelationshipProperties.SourceValue.ToString(), diff))
                {
                    returnVal = false;
                }
                if (!Equivalent(targetValue, that.TargetValue, MappedRelationshipProperties.TargetValue.ToString(), diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(position, that.Position, "Position", diff))
                {
                    returnVal = false;
                }
                return base.DeepEqualsInternal(that, includeFinalProperties, diff) && returnVal;
            }
            return false;
        }

        private bool Equivalent(IList<string> sv1, IList<string> sv2, string property, IDiffReport diffReport)
        {
            if(!Enumerable.SequenceEqual(sv1, sv2))
            {
                if (diffReport != null)
                {
                    diffReport.AddDiff(this, property, sv1, sv2);
                }
                return false;
            }
            return true;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS								 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
       
        public ISdmxPeriod ValidityPeriod => validityPeriod;       
        public IList<IMappedValueObject> SourceValue => sourceValue;        
        public IList<string> TargetValue => targetValue;      
        public int Position => position;
        public bool HasValidityPeriod => validityPeriod != null;

        public string ToString()
        {
            StringBuilder sb = new StringBuilder();
            string concat = "";
            foreach (IMappedValueObject source in sourceValue)
            {
                sb.Append(concat + source.ToString());
                concat = ":";
            }
            concat = "=";
            foreach (string target in targetValue)
            {
                sb.Append(concat + target);
                concat = ":";
            }
            return sb.ToString();
        }
    }

}