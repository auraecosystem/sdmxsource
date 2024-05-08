using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3
{
    /// <summary> 
    ///  Defines either a reference to a Codelist or Value IList - or a Data Type  
    /// </summary> 
    public interface IRepresentationMapRefObject : ISdmxObject
    {

        /// <summary> 
        /// </summary>
        /// <returns>
        ///  reference to a Codelist or Valuelist - can be null
        /// </returns> 
        ICrossReference EnumerationRef { get; }

        bool HasEnumerationRef { get; } // default EnumerationRef != null;

        /// <summary>   /// </summary>
        /// <returns>
        /// if there is no enumeration ref, there will be a text type to define what is being mapped   /// </returns> 
        TextType TextType { get; }
    }

}