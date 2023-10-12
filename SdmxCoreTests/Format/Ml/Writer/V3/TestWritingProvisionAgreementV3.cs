using Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3;
using Org.Sdmxsource.Sdmx.Api.Constants;
using SdmxCoreTests.Format.Ml.Writer.Generic;

namespace SdmxCoreTests.Format.Ml.Writer.V3
{
    public class TestWritingProvisionAgreementV3 : AbstractTestWritingProvisionAgreement
    {
        public TestWritingProvisionAgreementV3() 
            : base(SdmxSchema.GetFromEnum(SdmxSchemaEnumType.VersionThree), 
                  StaxStructureWriterEngineV3.GetInstance(true, null, null, null, null, null, null))
        {
        }
    }
}
