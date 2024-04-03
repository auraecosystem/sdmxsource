using Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3;
using Org.Sdmxsource.Sdmx.Api.Constants;
using SdmxCoreTests.Format.Ml.Reader.Generic;

namespace SdmxCoreTests.Format.Ml.Reader.V3
{
    /// <summary>  /// Reads in version 3.0 format - the response files are in src/test/resources/engine/structure/3.0/Hierarchy   /// and the names follow the test names, which are in the abstract supertype  /// </summary> 
    public class TestReadingMetadataflowV3 : AbstractTestReadingMetadataflow
    {

        public TestReadingMetadataflowV3() 
            : base(SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionThree), StaxStructureReaderEngineV3.Instance)
        {
        }

    }

}