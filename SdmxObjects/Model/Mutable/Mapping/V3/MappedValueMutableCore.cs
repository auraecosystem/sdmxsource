namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///  Defines the rule for a mapping from a single source value for example
    ///  to map a value GBP, the value should simply be GBP.  However complex rules such as value must
    ///  start with GBP can be applied using value as GBP and an end index of 2 (0 indexed) which is interpreted as
    ///  the first three letters should be GBP.  The value may also be a regular expression used to pattern match.
    /// </summary> 
    public class MappedValueMutableCore : MutableCore, IMappedValueMutableObject
    {
        private static readonly long serialVersionUID = 1l;
        private string value;
        private bool isRegEx;
        private int startIndex = 0;
        private int endIndex = 0;

        public MappedValueMutableCore()
                : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MappedValue))
        {
        }

        public MappedValueMutableCore(IMappedValueObject createdFrom)
                : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MappedValue))
        {
            this.value = createdFrom.Value;
            this.isRegEx = createdFrom.IsRegEx();
            this.startIndex = createdFrom.StartIndex;
            this.endIndex = createdFrom.EndIndex;
        }

        public string Value => value;
       
        public IMappedValueMutableObject SetValue(string value)
        {
            this.value = value;
            return this;
        }

        public bool IsRegEx()
        {
            return isRegEx;
        }

        public IMappedValueMutableObject SetRegEx(bool isRegEx)
        {
            this.isRegEx = isRegEx;
            return this;
        }

        public int StartIndex => startIndex;
        
        public IMappedValueMutableObject SetStartIndex(int startIndex)
        {
            this.startIndex = startIndex;
            return this;
        }

        public int EndIndex => endIndex;
       
        public IMappedValueMutableObject SetEndIndex(int endIndex)
        {
            this.endIndex = endIndex;
            return this;
        }
    }

}