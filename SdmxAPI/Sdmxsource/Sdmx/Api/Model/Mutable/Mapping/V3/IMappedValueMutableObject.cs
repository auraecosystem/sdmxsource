namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3
{
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    /// <summary>
    ///  Defines the rule for a mapping from a single source value for example  
    ///  to map a value GBP, the value should simply be GBP.  However complex rules such as value must 
    ///  start with GBP can be applied using value as GBP and an end index of 2 (0 indexed) which is interpreted as 
    ///  the first three letters should be GBP.  The value may also be a regular expression used to pattern match. 
    /// </summary> 
    public interface IMappedValueMutableObject : IMutableObject
    {
        /// <summary>  
        /// </summary>
        /// <returns>
        ///  the value to match 
        /// </returns> 
        string Value { get; }

        IMappedValueMutableObject SetValue(string value);

        /// <summary>  
        /// </summary>
        /// <returns>
        ///  true if the value should be processed as a regular expression
        /// </returns> 
        bool IsRegEx();
        IMappedValueMutableObject SetRegEx(bool isRegEx);

        /// <summary> 
        /// </summary>
        /// <returns>
        ///  the start index of the string to match, zero indexed, -1 to indicate N/A
        /// </returns> 
        int StartIndex { get; }
        IMappedValueMutableObject SetStartIndex(int startIndex);

        /// <summary>  
        /// </summary>
        /// <returns>
        ///  the end index of the string to match, zero indexed, -1 to indicate N/A
        /// </returns> 
        int EndIndex { get; }
        IMappedValueMutableObject SetEndIndex(int endIndex);

    }

}