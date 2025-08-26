using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.Util.Sdmx
{
    public static class DimensionAtObservationHelper
    {
        private static readonly string _allDimensions =
            Org.Sdmxsource.Sdmx.Api.Constants.DimensionAtObservation.GetFromEnum(DimensionAtObservationEnumType.All)
                .Value;

        /// <summary>
        ///     Builds the effective dimension at observation.
        /// </summary>
        /// <returns>The effective dimension at observation.</returns>
        public static string BuildEffectiveDimensionAtObservation(string dimensionAtObservation,IDataStructureObject dsd, bool hasTimeMapping = false)
        {
            if (DimensionObject.TimeDimensionFixedId.Equals(dimensionAtObservation))
            {
                return DimensionObject.TimeDimensionFixedId;
            }

            if (_allDimensions.Equals(dimensionAtObservation))
            {
                if (hasTimeMapping)
                {
                    return DimensionObject.TimeDimensionFixedId;
                }

                var measures = dsd.GetDimensions(SdmxStructureEnumType.MeasureDimension, SdmxStructureEnumType.Dimension);
                if (ObjectUtil.ValidCollection(measures))
                {
                    return measures.Last().Id;
                }

                return dsd.GetDimensions().Last().Id;
            }

            return dimensionAtObservation;
        }

        /// <summary>
        ///     Gets a value indicating whether this instance is all dimensions.
        /// </summary>
        /// <value>
        ///     <c>true</c> if this instance is all dimensions; otherwise, <c>false</c>.
        /// </value>
        public static bool IsAllDimensions(string dimensionAtObservation) 
        {
           return _allDimensions.Equals(dimensionAtObservation);
        }

    }
}
