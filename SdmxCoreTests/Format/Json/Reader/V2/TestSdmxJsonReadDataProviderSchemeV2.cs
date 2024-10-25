namespace SdmxCoreTests.Format.Json.Reader.V2
{
    using SdmxCore.Io.Sdmx.Parsers;
    using SdmxCoreTests.Format.Json.Reader.Generic;

    /// <summary>  
    ///  Reads in SDMX-JSON version 2.0 format - the files are in src/test/resources/engine/structure/SdmxJsonV2/DataProviderScheme 
    ///  and the names follow the test names, which are in the abstract supertype  
    /// </summary> 
    public class TestSdmxJsonReadDataProviderSchemeV2 : AbstractTestReadingDataProviderScheme
    {

        public TestSdmxJsonReadDataProviderSchemeV2() : base("SdmxJsonV2", SdmxJsonStructureReaderManagerV2.Instance)
        {
        }
    }

}