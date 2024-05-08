using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3
{
    /// <summary> 
    ///  Represents a SDMX v3.0 representation map, where source and target can be one of the following:
    ///  <ul>  
    ///   <li>Codelist</li> 
    ///   <li>Valuelist</li> 
    ///   <li>Free Text</li>
    ///  </ul>
    ///  <p/> 
    ///   The source and target can be mixed types allowing for Csodelists to map to free text for example.<p/>
    ///   SDMX v2.1 and lower only supports Codelist to Codelist mapping (via a structure called the CodelistMap)
    ///  </summary> 
    public interface IRepresentationMapMutableObject : IMaintainableMutableObject
    {

        /// <summary>
        ///  Reverses the source and target references and mapped codes<br/> 
        ///  <p>A set of valid targets should be provided if the representation map contains regular expressions, or substring matches as the only way to know what the
        ///  matched targets are when reversing the rule, is to know what all the possible targets can be.  </p><br/>
        ///  <p><b>For Example:</b> </p>  
        ///  A rule that states that the source code starts with 'UK' maps to GB can not be reversed, as GB does not map to UK.
        ///  Knowing that valid inputs are UK1, UK2 and UK3 allows the rule to be re-written as 3 distinct rules, GB=>UK1, GB=>UK2, GB-UK3.</summary>
        /// <param name=" validSources"> - optional and only required for mappings whose source code defines a substring or regular expression match.</param>
        /// <returns>
        /// </returns>  
        IRepresentationMapMutableObject ReverseMapping(ISet<string> validSources);

        /// <summary>
        ///  Returns a representation of itself in a sdmxObject which can not be modified, modifications to the mutable sdmxObject
        ///  after this point will not be reflected in the returned instance of the IMaintainableObject. 
        ///  </summary>
        /// <returns>
        /// </returns> 
        new IRepresentationMapObject ImmutableInstance { get; }

        /// <summary>
        /// </summary>
        /// <returns>
        ///  a Cross Reference to either a Codelist or Valuelist, a null response indicates that the source is free text
        /// </returns> 
        IList<IRepresentationMapRefMutableObject> SourceRef { get; }
        IRepresentationMapMutableObject SetSourceRef(IList<IRepresentationMapRefMutableObject> reference);
        IRepresentationMapMutableObject AddSourceRef(IStructureReference reference);
        IRepresentationMapMutableObject AddSourceRef(TextType reference);

        /// <summary>
        /// </summary>
        /// <returns>
        ///  a Cross Reference to either a Codelist or Valuelist, a null response indicates that the target is free text
        /// </returns> 
        IList<IRepresentationMapRefMutableObject> TargetRef { get; }
        IRepresentationMapMutableObject SetTargetRef(IList<IRepresentationMapRefMutableObject> reference);
        IRepresentationMapMutableObject AddTargetRef(IStructureReference reference);
        IRepresentationMapMutableObject AddTargetRef(TextType reference);

        /// <summary>
        /// </summary>
        /// <returns>
        ///  immutable list of mapped values, or an empty list if no mapped values exist
        /// </returns> 
        IList<IMappedRelationshipMutableObject> MappedValues { get; }

        IRepresentationMapMutableObject SetMappedValues(IList<IMappedRelationshipMutableObject> values);

        /// <summary>
        ///  Creates, adds, and returns a new IMappedRelationshipMutableObject
        /// </summary>
        /// <returns>
        /// </returns> 
        IMappedRelationshipMutableObject AddMappedRelationship();

    }

}