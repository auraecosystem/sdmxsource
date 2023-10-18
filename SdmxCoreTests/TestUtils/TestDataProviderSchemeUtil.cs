using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

namespace SdmxCoreTests.TestUtils
{
    public class TestDataProviderSchemeUtil
    {
        public static IDataProviderScheme GenerateDataProviderScheme(string agencyId, params string[] providerIds)
        {
            IDataProviderSchemeMutableObject mutable = new DataProviderSchemeMutableCore();
            TestMaintainableUtil.SetMaintainableProperties(mutable, agencyId, DataProviderScheme.FixedId, DataProviderScheme.FixedVersion);
            foreach (string providerId in providerIds)
            {
                mutable.CreateItem(providerId, providerId);
            }
            return mutable.ImmutableInstance;
        }
    }
}
