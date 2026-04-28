using System.Collections.Generic;
using Io.Sdmx.Api.Singleton;
using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
using Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2;
using Io.Sdmx.Format.Json.Util;
using Io.Sdmx.Utils.Core.Application;
using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Valuelist;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2
{
    public class SdmxJsonValueListWriterEngine : SdmxJsonMaintainableStructureWriterEngineV2<IValueListObject>, IFusionSingleton
    {
        private static SdmxJsonValueListWriterEngine _instance;

        public static SdmxJsonValueListWriterEngine Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonValueListWriterEngine();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonValueListWriterEngine()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ValueList))
        {
        }

        protected override void WriteStructureInternal(JsonGenerator writer, IExternalMaintainableLinks externalLinks, IValueListObject maint)
        {
            IList<IValueItemObject> items = maint.Items;

            writer.WriteBooleanField("isPartial", maint.IsPartial);
            WriteItems(writer, externalLinks, items);
        }

        protected void WriteItems(JsonGenerator writer, IExternalMaintainableLinks externalLinks, IList<IValueItemObject> items)
        {
            if (items == null || items.Count == 0)
            {
                return;
            }

            writer.WriteArrayFieldStart("valueItems");
            foreach (IValueItemObject currentItem in items)
            {
                WriteItem(writer, externalLinks, currentItem);
            }
            writer.WriteEndArray();
        }

        protected void WriteItem(JsonGenerator writer, IExternalMaintainableLinks externalLinks, IValueItemObject currentItem)
        {
            writer.WriteStartObject();
            SdmxJsonStaticHelper.WriteNameable(writer, currentItem);
            WriteItemDetails(writer, externalLinks, currentItem);
            writer.WriteEndObject();
        }

        private void WriteItemDetails(JsonGenerator writer, IExternalMaintainableLinks externalLinks, IValueItemObject item)
        {
            if (item.Id != null)
            {
                writer.WriteStringField("id", item.Id);
            }
        }
    }
}