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