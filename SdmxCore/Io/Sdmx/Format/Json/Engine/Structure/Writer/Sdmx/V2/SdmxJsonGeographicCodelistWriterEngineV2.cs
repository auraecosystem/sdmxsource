using Io.Sdmx.Api.Singleton;
using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
using Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Io.Sdmx.Utils.Core.Application;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Json;

// Assuming necessary using directives for other classes/interfaces

namespace io.sdmx.format.json.engine.structure.writer.sdmx.v2
{
    /// <summary>
    /// Codelist output as following JSON:
    /// {
    /// "type" : "Codelist",
    /// "id" : "CL_FREQ",
    /// "urn" : "urn:sdmx:org.sdmx.infomodel.codelist.Codelist=BIS_IMF:CL_FREQ(1.0)",
    /// "name" : "Code list for Frequency (FREQ)",
    /// "agency" : "BIS and IMF (joint exercise)",
    /// "uri" : "http://localhost:8080/FusionRegistry/ws/registry/ws/registry/view/codelist/BIS_IMF/CL_FREQ/1.0",
    /// "agencyUrl" : "http://localhost:8080/FusionRegistry/ws/registry/ws/registry/view/agencyscheme/SDMX/AGENCIES/1.0",
    /// "resourceUrl" : "http://localhost:8080/FusionRegistry/ws/registry/ws/rest/codelist/BIS_IMF/CL_FREQ/1.0",
    /// "agencyId" : "BIS_IMF",
    /// "version" : "1.0",
    /// "ispartial" : false,
    /// "items" : [{
    ///     "type" : "Code",
    ///     "id" : "A",
    ///     "urn" : "urn:sdmx:org.sdmx.infomodel.codelist.Code=BIS_IMF:CL_FREQ(1.0).A",
    ///     "name" : "Annual",
    ///     "parentCode" : null
    ///   },
    ///   ...
    ///   ]
    /// </summary>
    public class SdmxJsonGeographicCodelistWriterEngineV2 : SdmxJsonItemSchemeWriterEngineV2<IGeoFeatureSetCode, IGeographicCodelistObject>, IFusionSingleton
    {
        private static SdmxJsonGeographicCodelistWriterEngineV2 _instance;

        public static SdmxJsonGeographicCodelistWriterEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonGeographicCodelistWriterEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonGeographicCodelistWriterEngineV2()
           : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CodeList))
        {

        }
        protected override void WriteStructureInternal(JsonGenerator jsonGenerator, IExternalMaintainableLinks externalLinks, IGeographicCodelistObject maint)
        {
            jsonGenerator.WritePropertyName("geoType");
            jsonGenerator.WriteValue("GeographicCodelist");
            base.WriteStructureInternal(jsonGenerator, externalLinks, maint);
        }

        protected override void WriteItemDetails(JsonGenerator jsonWriter, IExternalMaintainableLinks externalLinks, IGeoFeatureSetCode item)
        {
            IGeoFeatureSetCode code = item;
            if (code.ParentCode != null)
            {
                jsonWriter.WritePropertyName("parent");
                jsonWriter.WriteValue(code.ParentCode);
            }
            if (code.GeoFeatureSet != null)
            {
                jsonWriter.WritePropertyName("value");
                jsonWriter.WriteValue(code.GeoFeatureSet);
            }
        }

        protected override string ItemName
        {
            get
            {
                return "geoFeatureSetCodes";
            }
        }
    }
}
