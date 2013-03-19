// -----------------------------------------------------------------------
// <copyright file="DimensionAtObservation.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public enum DimensionAtObservationEnumType
    {
        /// <summary>
        /// All
        /// </summary>
        All,
        /// <summary>
        /// Time
        /// </summary>
        Time
    }

     /// <summary>
     /// 
     /// </summary>
     public sealed class DimensionAtObservation : BaseConstantType<DimensionAtObservationEnumType>
     {
         private string _value;

         public static readonly IDictionary<DimensionAtObservationEnumType, DimensionAtObservation> Instances =
             new Dictionary<DimensionAtObservationEnumType, DimensionAtObservation>
                 {
                     {
                         DimensionAtObservationEnumType.All,
                         new DimensionAtObservation(DimensionAtObservationEnumType.All, "AllDimensions")
                     },
                     {
                         DimensionAtObservationEnumType.Time,
                         new DimensionAtObservation(
                         DimensionAtObservationEnumType.Time, DimensionObject.TimeDimensionFixedId)
                     }
                 };

         /// <summary>
         /// 
         /// </summary>
         /// <param name="enumType"></param>
         /// <param name="value"></param>
         public DimensionAtObservation(DimensionAtObservationEnumType enumType, string value)
             : base(enumType)
         {
             this._value = value;
         }


         /// <summary>
         ///     Gets all instances
         /// </summary>
         public static IEnumerable<DimensionAtObservation> Values
         {
             get
             {
                 return Instances.Values;
             }
         }
     }
}
