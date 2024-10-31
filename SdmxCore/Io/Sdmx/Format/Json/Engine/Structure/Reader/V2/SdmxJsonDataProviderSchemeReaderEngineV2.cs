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

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2
{
    using System.Collections.Generic;
    using global::Io.Sdmx.Api.Singleton;
    using global::Io.Sdmx.Utils.Core.Application;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    public class SdmxJsonDataProviderSchemeReaderEngineV2 :
        SdmxJsonOrganisationSchemeReaderEngineV2<IDataProviderScheme, IDataProviderMutableObject, IDataProviderSchemeMutableObject, IDataProvider>,
        IFusionSingleton
    {
        private static SdmxJsonDataProviderSchemeReaderEngineV2 _instance;

        public static SdmxJsonDataProviderSchemeReaderEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonDataProviderSchemeReaderEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }
       
        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonDataProviderSchemeReaderEngineV2()
                : base(SdmxStructureEnumType.DataProviderScheme)
        {
        }


        protected override List<IDataProviderMutableObject> ReadItems(JsonReader jReader)
        {
            List<IDataProviderMutableObject> returnList = [];
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                if (jReader.IsStartObject())
                {
                    IDataProviderMutableObject aDP = new DataProviderMutableCore();
                    PopulateOrganisationMutableObject(jReader, aDP);
                    returnList.Add(aDP);
                }
            }
            return returnList;
        }

        protected override IDataProviderSchemeMutableObject GetSchemeMut()
        {
            return new DataProviderSchemeMutableCore();
        }

        protected override string GetItemLabel()
        {
            return "dataProviders";
        }

    }

}