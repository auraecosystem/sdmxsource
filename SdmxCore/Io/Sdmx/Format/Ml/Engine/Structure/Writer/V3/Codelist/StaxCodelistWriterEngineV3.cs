using System.Collections.Generic;
using System.Linq;
using Io.Sdmx.Api.Singleton;
using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
using Io.Sdmx.Format.Ml.Constant;
using Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.Util;
using Io.Sdmx.Utils.Core.Application;
using Io.Sdmx.Utils.Core.Xml;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Codelist;

namespace Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.Codelist
{
    public class StaxCodelistWriterEngineV3 : AbstractV3Writer<ICodelistObject>, IFusionSingleton
    {
        private static StaxCodelistWriterEngineV3 _instance;

        public static StaxCodelistWriterEngineV3 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new StaxCodelistWriterEngineV3();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }

        protected override string RootNodeName => "Codelist";

        public void DestroyInstance()
        {
            _instance = null;
        }

        protected override void WriteMaintainableInternal(ICodelistObject maint, IExternalMaintainableLinks externalLinks, StaxWriter writer)
        {
            WriteCodes(maint.Items, externalLinks, writer);    
            
            WriteCodelistExtensions(maint.CodelistExtensions, externalLinks, writer);
        }

        private void WriteCodelistExtensions(IList<ICodelistInheritanceRule> codelistExtensions, IExternalMaintainableLinks externalLinks, StaxWriter writer)
        {
            if (codelistExtensions != null)
            {
                foreach (var codelistExtension in codelistExtensions)
                {
                    writer.WriteStartElement(StaxStructureWriterUtil.StrcutureNs3_0, "CodelistExtension");
                    writer.WriteAttribute("prefix", codelistExtension.Prefix);
                    writer.WriteStartElement(StaxStructureWriterUtil.StrcutureNs3_0, "Codelist");
                    writer.WriteElementText(codelistExtension.CodelistRef.TargetUrn.ToString());
                    writer.WriteEndElement();
                    if (codelistExtension.CodeSelection != null)
                    {
                        string selectionName = codelistExtension.CodeSelection.IsInclusive ? "InclusiveCodeSelection" : "ExclusiveCodeSelection";
                        writer.WriteStartElement(StaxStructureWriterUtil.StrcutureNs3_0, selectionName);

                        foreach (IMemberValue memberValue in codelistExtension.CodeSelection.MemberValues)
                        {
                            writer.WriteStartElement(StaxStructureWriterUtil.StrcutureNs3_0, "MemberValue");
                            writer.WriteAttribute("cascadeValues", BuildCascadeValue(memberValue.Cascade));
                            writer.WriteElementText(memberValue.Value);
                            writer.WriteEndElement();
                        }

                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                }
            }

        }

        private static string BuildCascadeValue(CascadeSelection cascadeSelection)
        {
            switch (cascadeSelection)
            {
                case CascadeSelection.False:
                    return "false";
                case CascadeSelection.True:
                    return "true";
                case CascadeSelection.ExcludeRoot:
                    return "excluderoot";
            }

            return "false";
        }

        private void WriteCodes(IList<ICode> codes, IExternalMaintainableLinks externalLinks, StaxWriter writer)
        {
            foreach (CodeCore code in codes)
            {
                StaxNameableWriterUtilV3.WriteObject(code, "Code", externalLinks, writer);
                if (code.ParentCode != null)
                {
                    StaxRefUtilV3.WriteLocalReference(code.ParentCode, writer, "Parent");
                }
                writer.WriteEndElement();
            }
        }
       
    }
}
