/*******************************************************************************
 *  This software and the accompanying materials of the FMR tools are licensed under the
 *  Apache Licence, version 2.0 (the “Licence”) which accompanies the distribution and is
 *  available at: http://www.apache.org/licenses/LICENSE-2.0
 *  You may not use this file except in compliance with the Licence.
 *  This file is part of the FMR tools and source code libraries.
 *  The software is distributed on an “AS IS” BASIS, WITHOUT WARRANTIES OR
 *  CONDITIONS OF ANY KIND, either express or implied. See the Apache 2.0 Licence for
 *  more details regarding permissions and limitations under the Licence.
 * Copyright © 2022, Bank for International Settlements
 ******************************************************************************/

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
