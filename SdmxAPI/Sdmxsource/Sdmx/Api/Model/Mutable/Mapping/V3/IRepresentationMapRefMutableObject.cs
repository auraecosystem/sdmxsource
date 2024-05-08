
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3
{
    /// <summary>  
    ///  Defines either a reference to a Codelist or Value IList - or a Data Type
    /// </summary> 
    public interface IRepresentationMapRefMutableObject : IMutableObject
    {

        /// <summary> 
        ///   reference to a Codelist or Valuelist - can be null 
        /// </summary>        
        IStructureReference EnumerationRef { get; set; }

        /// <summary>
        /// </summary>
        TextType TextType { get; set; }
        
    }

}