namespace Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.Codelist
{
    using System.Collections.Generic;
    using Io.Sdmx.Api.Singleton;
    using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
    using Io.Sdmx.Format.Ml.Constant;
    using Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3;
    using Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.Util;
    using Io.Sdmx.Utils.Core.Application;
    using Io.Sdmx.Utils.Core.Xml;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Valuelist;

    public class StaxValuelistWriterEngineV3 : AbstractV3Writer<IValueListObject>, IFusionSingleton
    {
        private static StaxValuelistWriterEngineV3 _instance;

        //Private constructor - lazy load instance
        private StaxValuelistWriterEngineV3() { }

        public static StaxValuelistWriterEngineV3 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new StaxValuelistWriterEngineV3();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }

        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        protected override string RootNodeName => "ValueList";

        protected override void WriteMaintainableInternal(IValueListObject maint, IExternalMaintainableLinks externalLinks, StaxWriter writer)
        {
            WriteValues(maint.Items, externalLinks, writer);
        }

        private void WriteValues(IList<IValueItemObject> codes, IExternalMaintainableLinks externalLinks, StaxWriter writer)
        {
            foreach (IValueItemObject code in codes)
            {
                writer.WriteStartElement(SdmxNamespace.GetFromEnum(SdmxNamespaceEnumType.Structure3).Namespace, "ValueItem");
                writer.WriteAttribute("id", code.Id);
                StaxAnnotableWriterUtilV3.WriteObject(code, writer);
                StaxTextWriterUtilV3.WriteTextTypes(code.Names, writer, "Name");
                StaxTextWriterUtilV3.WriteTextTypes(code.Descriptions, writer, "Description");
                writer.WriteEndElement();
            }
        }

    }

}