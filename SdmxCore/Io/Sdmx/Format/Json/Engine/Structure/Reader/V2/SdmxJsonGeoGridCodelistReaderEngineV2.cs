using System;
using System.Collections.Generic;
using Io.Sdmx.Api.Singleton;
using Io.Sdmx.Utils.Core.Application;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2;
using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util;

public class SdmxJsonGeoGridCodelistReaderEngineV2 : SdmxJsonItemSchemeReaderEngineV2<IGeoGridCodelistObject, IGeoGridCodeMutableObject, IGeoGridCodelistMutableObject>, IFusionSingleton
{
    private static SdmxJsonGeoGridCodelistReaderEngineV2 _instance;

    public static SdmxJsonGeoGridCodelistReaderEngineV2 Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new SdmxJsonGeoGridCodelistReaderEngineV2();
                IFusionObjectStore.RegisterInstance(_instance);
            }
            return _instance;
        }
    }

    public void DestroyInstance()
    {
        _instance = null;
    }

    private SdmxJsonGeoGridCodelistReaderEngineV2()
        : base(SdmxStructureEnumType.GeoGridCodeList)
    {
    }

    protected override bool ProcessItemSchemeField(IGeoGridCodelistMutableObject mutable, JsonReader jReader, string fieldName, string value)
    {
        if (!base.ProcessItemSchemeField(mutable, jReader, fieldName, value))
        {
            if (fieldName.Equals("gridDefinition"))
            {
                mutable.GridDefinition = value;
            }
            return true;
        }
        return false;
    }

    protected override List<IGeoGridCodeMutableObject> ReadItems(JsonReader jReader)
    {
        List<IGeoGridCodeMutableObject> returnList = new List<IGeoGridCodeMutableObject>();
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

    private IGeoGridCodeMutableObject ReadGeoCode(JsonReader jReader)
    {
        IGeoGridCodeMutableObject aCode = new GeoGridCodeMutableCore();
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
            else if (fieldName.Equals("geoCell"))
            {
                aCode.GeoCell = value;
            }
            else if (fieldName.Equals("isInherited") && value.Equals("true", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
        }
        return aCode;
    }

    protected override IGeoGridCodelistMutableObject GetSchemeMut()
    {
        return new GeoGridCodelistMutableCore();
    }

    protected override string GetItemLabel()
    {
        return "items";
    }
}
