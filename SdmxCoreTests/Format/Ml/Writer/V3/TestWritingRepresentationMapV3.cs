namespace SdmxCoreTests.Format.Ml.Writer.V3
{
    using Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using SdmxCoreTests.Format.Ml.Writer.Generic;

    /// <summary> 
    ///  Writes in version 3.0 format - the response files are in src/test/resources/engine/structure/3.0/RepresentationMap
    ///  and the names follow the test names, which are in the abstract supertype  
    ///  <p/>The output files are tested against both the SDMX schema (src/main/resources/xsd/3_0) and the expected output file
    /// </summary> 
    public class TestWritingRepresentationMapV3 : AbstractTestWritingRepresentationMap
    {

        public TestWritingRepresentationMapV3()
                : base(SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionThree),
                      StaxStructureWriterEngineV3.GetInstance(true, null, null, null, null, null, null))
        {
        }

    }

}