// -----------------------------------------------------------------------
// <copyright file="MappedValueCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Mapping.V3
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

    /// <summary>
    ///   Defines the rule for a mapping from a single source value for example
    ///   to map a value GBP, the value should simply be GBP.  However complex rules such as value must
    ///   start with GBP can be applied using value as GBP and an end index of 2 (0 indexed) which is interpreted as
    ///   the first three letters should be GBP.  The value may also be a regular expression used to _pattern match.
    ///  </summary> 
    ///  
    [Serializable]
    public class MappedValueCore : SdmxObjectCore, IMappedValueObject
    {
        private static readonly long serialVersionUID = 1L;
        private string _value;
        private bool _isRegEx;
        private int _startIndex;
        private int _endIndex;
        [NonSerialized]
        private Regex _pattern;

        public MappedValueCore(IMappedValueMutableObject createdFrom, IMappedRelationshipObject parent) : base(createdFrom, parent)
        {
            this._value = createdFrom.Value;
            this._isRegEx = createdFrom.IsRegEx();
            if (createdFrom.StartIndex > 0)
            {
                this._startIndex = createdFrom.StartIndex;
            }
            if (createdFrom.EndIndex > 0)
            {
                this._endIndex = createdFrom.EndIndex;
            }

        }
   
        public Regex Pattern
        {
            get
            {
                if (_isRegEx && _pattern == null)
                {
                    _pattern = new Regex(_value);
                }
                return _pattern;
            }        
        }

        public string Value => _value;
        public int StartIndex => _startIndex;

        public int EndIndex => _endIndex;       
       
        public bool IsRegEx()
        {
            return _isRegEx;
        }

        public string GetKey()
        {
            return ToString();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS							 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        //@Override
        public bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties, IDiffReport diffReport)
        {
            if (sdmxObject == null)
            {
                if (diffReport != null)
                {
                    diffReport.AddDiff(this, "MappedValue", this.ToString(), null);
                }
                return false;
            }
            return this.Equals(sdmxObject, diffReport);
        }


        //@Override
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            return (ISet<ISdmxObject>)Enumerable.Empty<ISdmxObject>();
        }

        //@Override
        public bool Equals(object obj)
        {
            if (obj == this)
            {
                return true;
            }
            return Equals(this, null);
        }

        private bool Equals(object obj, IDiffReport diffReport)
        {
            bool returnVal = true;
            if (obj is IMappedValueObject)
            {
                IMappedValueObject mappedValue = (IMappedValueObject)obj;
                if (!base.Equivalent(IsRegEx(), mappedValue.IsRegEx(), Properties.IsRegEx.ToString(), diffReport))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(StartIndex, mappedValue.StartIndex, Properties.SubstringStartIndex.ToString(), diffReport))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(EndIndex, mappedValue.EndIndex, Properties.SubstringEndIndex.ToString(), diffReport))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(Value, mappedValue.Value, Properties.MappedValue.ToString(), diffReport))
                {
                    returnVal = false;
                }
                return returnVal;
            }
            return false;
        }
       
        public int HashCode()
        {
            return ToString().GetHashCode();
        }
  
        public string ToString()
        {
            return this.Value + "+" + this.StartIndex + "+" + this.EndIndex + "+" + this._isRegEx;
        }
    }

}