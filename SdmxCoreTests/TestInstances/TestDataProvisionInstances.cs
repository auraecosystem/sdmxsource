using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using SdmxCore.Io.Sdmx.Im.Util.Model;
using SdmxCoreTests.TestUtils;

namespace SdmxCoreTests.TestInstances
{
    public class TestDataProvisionInstances
    {
        public static IProvisionAgreementObject GetEXRProvision(string providerId)
        {
            return TestDataProvisionUtil.GenerateProvision("ACY", providerId, new StructureReferenceImpl("ECB", "DF_EXR", "1.0.0", SdmxStructureEnumType.Dataflow));
        }

        /**
         * Generates a provision with all references built and added to the objects container
         *
         * @param providerId Id of the data provider
         * @param flowRef agency, id, version of dataflow
         * @param time has time dimenison
         * @param pm has primary measure
         * @param dimensionIds dimension ids, postfix with :CL or :VL for codelist/valuelist reference or any valid TEXT_TYPE, e.g. DimId:INTEGER, CL:REF_AREA, CL:FREQ, CL:DATA_PROVIDER, CL:INDICATOR will create codelists with specific codes
         * all other codelists/valuelists will be generated combination of characters @see TestDSDInstances.geoCodes and TestDSDInstances.getCodes
         * @return
         */
        public static ISdmxObjects GetProvisionWithDescendants(string providerId, IMaintainableRefObject flowRef, bool time, bool pm, params string[] dimensionIds)
        {

            IDataStructureObject dsd = TestDSDUtil.GenerateDSD(flowRef, time, pm, dimensionIds);
            ISdmxObjects objects = TestDSDInstances.GenerateReferences(dsd, true);

            IProvisionAgreementObject prov = TestDataProvisionUtil.GenerateProvision(flowRef.AgencyId, providerId,
                    new StructureReferenceImpl(flowRef.AgencyId, flowRef.MaintainableId, flowRef.Version, SdmxStructureEnumType.Dataflow));

            IDataProviderScheme dps = TestDataProviderSchemeUtil.GenerateDataProviderScheme(prov.DataproviderRef.AgencyId, prov.DataproviderRef.FullId);
            objects.AddIdentifiable(dps);

            objects.AddIdentifiable(TestDataflowUtil.GenerateDataflow((IStructureReference)dsd));
            objects.AddIdentifiable(prov);
            return objects;
        }
    }
}
