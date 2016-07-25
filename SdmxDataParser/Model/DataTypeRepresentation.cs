namespace Org.Sdmxsource.Sdmx.DataParser.Model
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;

    /// <summary>
    /// The data type representation enum.
    /// </summary>
    public enum DataTypeRepresentationEnumType
    {
        /// <summary>
        /// Flat type.
        /// </summary>
        Flat = 0,

        /// <summary>
        /// Time series type.
        /// </summary>
        TimeSeries = 1,

        /// <summary>
        /// Cross sectional type.
        /// </summary>
        CrossSectional = 2
    }


    /// <summary>
    /// DataTypeRepresentation class.
    /// </summary>
    public class DataTypeRepresentation : BaseConstantType<DataTypeRepresentationEnumType>
    {
        private readonly DataTypeRepresentationEnumType _node;
        private static readonly Dictionary<DataTypeRepresentationEnumType, DataTypeRepresentation> _instances =
            new Dictionary<DataTypeRepresentationEnumType, DataTypeRepresentation>
            {
                {
                    DataTypeRepresentationEnumType.Flat,
                    new DataTypeRepresentation(DataTypeRepresentationEnumType.Flat)
                },
                {
                    DataTypeRepresentationEnumType.TimeSeries,
                    new DataTypeRepresentation(DataTypeRepresentationEnumType.TimeSeries)
                },
                {
                    DataTypeRepresentationEnumType.CrossSectional,
                    new DataTypeRepresentation(DataTypeRepresentationEnumType.CrossSectional)
                }
            };

        /// <summary>
        /// Initializes a new <see cref="DataTypeRepresentation" /> class.
        /// </summary>
        /// <param name="node">The data type.</param>
        private DataTypeRepresentation(DataTypeRepresentationEnumType node) : base(node)
        {
            _node = node;
        }

        /// <summary>
        /// Gets the data type.
        /// </summary>
        /// <param name="dimensionAtObservation">The dimension at observation.</param>
        /// <returns>The <see cref="DataTypeRepresentation"/> instance.</returns>
        public static DataTypeRepresentation GetDataType(string dimensionAtObservation)
        {
            DataTypeRepresentationEnumType dataType;

            if (dimensionAtObservation == null)
            {
                throw new ArgumentNullException("dimensionAtObservation");
            }

            if (dimensionAtObservation.Equals(DimensionObject.TimeDimensionFixedId))
            {
                dataType = DataTypeRepresentationEnumType.TimeSeries;
            }
            else if (dimensionAtObservation.Equals(DatasetStructureReference.AllDimensions))
            {
                dataType = DataTypeRepresentationEnumType.Flat;
            }
            else
            {
                dataType = DataTypeRepresentationEnumType.CrossSectional;
            }

            return GetFromEnum(dataType);
        }

        /// <summary>
        /// Checks for equal DataTypeRepresentationEnumType.
        /// </summary>
        /// <param name="enumType">The DataTypeRepresentationEnumType.</param>
        /// <returns></returns>
        public bool Equals(DataTypeRepresentationEnumType enumType)
        {
            return _node.Equals(enumType);
        }

        private static DataTypeRepresentation GetFromEnum(DataTypeRepresentationEnumType enumType)
        {
            DataTypeRepresentation output;

            if (_instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }
    }
}
