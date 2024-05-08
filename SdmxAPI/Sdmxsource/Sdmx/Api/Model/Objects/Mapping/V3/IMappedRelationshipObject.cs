namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///  Properties as reported in the Diff 
    /// </summary> 
    public enum MappedRelationshipProperties
    {
        [Description("Source Value")]
        SourceValue,

        [Description("Validity Period")]
        ValidityPeriod,

        [Description("Target Value")]
        TargetValue
    }


    /// <summary>  
    ///  Defines a relationship between one or more source values (in combination) which are the equivalent to one or more  
    ///  target values (in combination)
    /// </summary> 
    public interface IMappedRelationshipObject : IAnnotableObject
    {

          
        /// <summary>   /// Returns the validity period (valid from and to dates) for this mapping, not null (SdmxPeriod for AllPeriods (no start or end date) returned to indicate all periods)   /// </summary>
        /// <returns>
        ///   /// </returns> 
        ISdmxPeriod ValidityPeriod { get; }

        /// <summary>   /// </summary>
        /// <returns>
        /// position in the list of mapped relationships   /// </returns> 
        int Position { get; }

        /// <summary>
        /// Returns true if there is a the validity period
        ///  default ValidityPeriod != null
        /// </summary>
        /// <returns>
        ///  </returns> 
        bool HasValidityPeriod { get; }


        /// <summary>   /// </summary>
        /// <returns>
        /// one or more source values which map to the target, as a matched value can contain rules these are captured in the {@link IMappedValueObject}   /// </returns> 
        IList<IMappedValueObject> SourceValue { get; }

        /// <summary>   /// </summary>
        /// <returns>
        /// one or more output target values mapped from the source, target values are absolute values   /// </returns> 
        IList<string> TargetValue { get; }
    }

}
