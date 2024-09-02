namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2
{
    using System;
    using System.Collections.Generic;
    using global::Io.Sdmx.Api.Singleton;
    using global::Io.Sdmx.Utils.Core.Application;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
    using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2;
    using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util;

    public class SdmxJsonGeographicCodelistReaderEngineV2 : SdmxJsonItemSchemeReaderEngineV2<IGeographicCodelistObject, IGeoFeatureSetCodeMutableObject, IGeographicCodelistMutableObject>, IFusionSingleton
    {
        private static SdmxJsonGeographicCodelistReaderEngineV2 _instance;

        public static SdmxJsonGeographicCodelistReaderEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonGeographicCodelistReaderEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonGeographicCodelistReaderEngineV2()
            : base(SdmxStructureEnumType.GeographicCodeList)
        {
        }

        protected override List<IGeoFeatureSetCodeMutableObject> ReadItems(JsonReader jReader)
        {
            List<IGeoFeatureSetCodeMutableObject> returnList = new List<IGeoFeatureSetCodeMutableObject>();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                if (jReader.IsStartObject())
                {
                    var aCode = ReadGeoCode(jReader);
                    returnList.Add(aCode);
                }
            }

            return returnList;
        }

        private IGeoFeatureSetCodeMutableObject ReadGeoCode(JsonReader jReader)
        {
            IGeoFeatureSetCodeMutableObject aCode = new GeoFeatureSetCodeMutableCore();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                SdmxJsonNameableUtil.ProcessBean(aCode, jReader);
                string fieldName = jReader.GetCurrentFieldName();
                string value = jReader.GetValueAsString();
                if (fieldName.Equals("parentCode"))
                {
                    aCode.ParentCode = value;
                }
                else if (fieldName.Equals("value"))
                {
                    aCode.GeoFeatureSet = value;
                }
                else if (fieldName.Equals("isInherited") && value.Equals("true", StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }
            }
            return aCode;
        }

        protected override IGeographicCodelistMutableObject GetSchemeMut()
        {
            return new GeographicCodelistMutableObjectCore();
        }

        protected override string GetItemLabel()
        {
            return "geoFeatureSetCodes";
        }
    }
}
