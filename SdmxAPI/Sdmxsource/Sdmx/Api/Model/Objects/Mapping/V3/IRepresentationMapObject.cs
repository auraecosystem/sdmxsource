namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary> 
    ///  Properties as reported in the Diff
    /// </summary>
    public enum RepresentationMapProperties
    {
        [Description("Source References")]
        SourceReferences,

        [Description("Target References")]
        TargetReferences,

        [Description("Mapped Values")]
        MappedValues,
    }

    /// <summary> 
    ///  Represents a SDMX v3.0 representation map, where source and target can be one of the following:  
    /// <ul> 
    ///  <li>Codelist</li> 
    ///  <li>Valuelist</li>  
    ///  <li>Free Text</li>  
    /// </ul> 
    /// <p/> The source and target can be mixed types allowing for Codelists to map to free text for example.<p/>
    ///  SDMX v2.1 and lower only supports Codelist to Codelist mapping (via a structure called the CodelistMap)
    /// </summary> 
    /// 
    public interface IRepresentationMapObject : IMaintainableObject
    {       
        /// <summary>
        /// </summary>
        /// <returns>
        ///  a list of Cross References to either a Codelist or Valuelist, a null response indicates that the source is free text 
        /// </returns> 
        IList<IRepresentationMapRefObject> SourceRef { get; }

        /// <summary>
        /// </summary>
        /// <returns>
        ///  a list of Cross References to either a Codelist or Valuelist, a null response indicates that the target is free text
        /// </returns> 
        IList<IRepresentationMapRefObject> TargetRef { get; }

        /// <summary>
        /// </summary>
        /// <returns>
        ///  immutable list of mapped values, or an empty list if no mapped values exist 
        /// </returns> 
        IList<IMappedRelationshipObject> MappedValues { get; }

        /// <summary>
        ///  Returns a representation of itself in a sdmxObject which can be modified, modifications to the mutable sdmxObject
        ///  are not reflected in the instance of the IMaintainableObject.
        ///  </summary>
        /// <returns>
        /// </returns> 
        //IRepresentationMapMutableObject MutableInstance { get; }

    }

}
