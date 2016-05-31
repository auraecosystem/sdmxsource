using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;

namespace Org.Sdmxsource.Sdmx.DataParser.Model
{
    public enum DataTypeRepresentationEnumType
    {
        /// <summary>
        /// 
        /// </summary>
        Flat = 0,
        
        /// <summary>
        /// 
        /// </summary>
        TimeSeries = 1,
        
        /// <summary>
        /// 
        /// </summary>
        CrossSectional = 2
    }


    /// <summary>
    /// 
    /// </summary>
    public class DataTypeRepresentation: BaseConstantType<DataTypeRepresentationEnumType>
    {
        /// <summary>
        ///     The enumeration value of this instance.
        /// </summary>
        private readonly DataTypeRepresentationEnumType _node;


        ///     Initializes a new instance of the <see cref="DataTypeRepresentation" /> class.
        /// </summary>
        /// <param name="node">
        ///     The node.
        /// </param>
        /// <param name="rootNode">
        ///     The root node.
        /// </param>
        private DataTypeRepresentation( DataTypeRepresentationEnumType node )
            : base( node )
        {
            _node = node;
        }

        /// <summary>
        ///     The <see cref="DataTypeRepresentation" /> instances.
        /// </summary>
        private static readonly Dictionary<DataTypeRepresentationEnumType, DataTypeRepresentation> Instances =
            new Dictionary<DataTypeRepresentationEnumType, DataTypeRepresentation>
                {
                    {
                        DataTypeRepresentationEnumType.Flat,
                        new DataTypeRepresentation( DataTypeRepresentationEnumType.Flat )
                    },
                                        {
                        DataTypeRepresentationEnumType.TimeSeries,
                        new DataTypeRepresentation( DataTypeRepresentationEnumType.TimeSeries )
                    },
                    {
                        DataTypeRepresentationEnumType.CrossSectional,
                        new DataTypeRepresentation( DataTypeRepresentationEnumType.CrossSectional )
                    }
                };

        /// <summary>
        ///     Gets the instances of <see cref="DataTypeRepresentation" />
        /// </summary>
        public static IEnumerable<DataTypeRepresentation> Values => Instances.Values;


        /// <summary>
        /// 
        /// </summary>
        /// <param name="dimensionAtObservation"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static DataTypeRepresentation GetDataType(string dimensionAtObservation) {

            DataTypeRepresentationEnumType dataType;

            if ( dimensionAtObservation.Equals( DimensionObject.TimeDimensionFixedId ) ) {
                dataType = DataTypeRepresentationEnumType.TimeSeries;
            }
            else if ( dimensionAtObservation.Equals( DatasetStructureReference.AllDimensions ) ) {
                dataType = DataTypeRepresentationEnumType.Flat;
            }
            else 
                dataType = DataTypeRepresentationEnumType.CrossSectional;

            return GetFromEnum( dataType );
        }

        /// <summary>
        ///     Gets the instance of <see cref="DataTypeRepresentation" /> mapped to <paramref name="enumType" />
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="DataQueryDetail" /> mapped to <paramref name="enumType" />
        /// </returns>
        public static DataTypeRepresentation GetFromEnum( DataTypeRepresentationEnumType enumType )
        {
            DataTypeRepresentation output;
            if ( Instances.TryGetValue( enumType, out output ) ) {
                return output;
            }

            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumType"></param>
        /// <returns></returns>
        public bool Equals( DataTypeRepresentationEnumType enumType ) {
            return _node.Equals( enumType );
        }
    }

}
