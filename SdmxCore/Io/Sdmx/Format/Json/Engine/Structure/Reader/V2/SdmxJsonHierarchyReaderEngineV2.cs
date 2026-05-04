using System.Collections.Generic;
using Io.Sdmx.Api.Singleton;
using Io.Sdmx.Utils.Core.Application;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Codelist;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Reference;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Sdmx.Util.Objects;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util;
using SdmxCore.Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Util;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2
{
    public class SdmxJsonHierarchyReaderEngineV2 : SdmxJsonMaintainableBeanReaderEngineV2<IMaintainableObject>, IFusionSingleton
    {
        private static SdmxJsonHierarchyReaderEngineV2 _instance;

        public static SdmxJsonHierarchyReaderEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonHierarchyReaderEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonHierarchyReaderEngineV2() : base(SdmxStructureEnumType.HierarchyV30)
        {
        }

        protected override IMaintainableObject Build(JsonReader jReader, ISdmxObjectRetrievalManager beanRetrievalManager)
        {
            var hierarchy = new HierarchyMutableCoreV30();

            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                string fieldName = jReader.GetCurrentFieldName();

                if (SdmxJsonMaintainableUtil.ProcessBean(hierarchy, jReader))
                {
                    continue;
                }

                switch (fieldName)
                {
                    case "hasFormalLevels":
                        hierarchy.SetFormalLevels(jReader.GetValueAsBoolean().HasValue? jReader.GetValueAsBoolean().Value : false);
                        break;

                    case "hierarchicalCodes":
                        foreach (var code in ReadHierarchicalCodes(jReader))
                        {
                            hierarchy.AddHierarchicalCodeBean(code);
                        }
                        break;

                    case "level":
                        hierarchy.SetLevel(ReadLevel(jReader));
                        break;
                }
            }

            MaintainableUtil<IMaintainableObject>.CheckForNonFinalAnnotation(hierarchy);

            return hierarchy.ImmutableInstance;
        }

        private static List<CodeRefMutableCore> ReadHierarchicalCodes(JsonReader jReader)
        {
            var ret = new List<CodeRefMutableCore>();

            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }

                if (jReader.IsStartObject())
                {
                    ret.Add(ReadHierarchicalCode(jReader));
                }
            }

            return ret;
        }

        private static CodeRefMutableCore ReadHierarchicalCode(JsonReader jReader)
        {
            var codeRef = new CodeRefMutableCore();

            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                string fieldName = jReader.GetCurrentFieldName();

                if (SdmxJsonIdentifiableUtil.ProcessBean(codeRef, jReader))
                {
                    continue;
                }

                switch (fieldName)
                {
                    case "validFrom":
                        codeRef.ValidFrom = DateUtil.FormatDate(jReader.GetValueAsString(), true);
                        break;

                    case "validTo":
                        codeRef.ValidTo = DateUtil.FormatDate(jReader.GetValueAsString(), true);
                        break;

                    case "code":
                        codeRef.CodeReference = StructureReferenceImpl.BuildAndVerify(
                            jReader.GetValueAsString(),
                            SdmxStructureEnumType.Code);
                        break;

                    case "level":
                        codeRef.LevelReference = jReader.GetValueAsString();
                        break;

                    case "hierarchicalCodes":
                        foreach (var child in ReadHierarchicalCodes(jReader))
                        {
                            codeRef.AddCodeRef(child);
                        }
                        break;
                }
            }

            return codeRef;
        }

        private static LevelMutableCore ReadLevel(JsonReader jReader)
        {
            var level = new LevelMutableCore();

            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                string fieldName = jReader.GetCurrentFieldName();

                if (SdmxJsonNameableUtil.ProcessBean(level, jReader))
                {
                    continue;
                }

                switch (fieldName)
                {
                    case "codingFormat":
                        level.CodingFormat = TextFormatUtilV3.ReadTextFormat(jReader);
                        break;

                    case "level":
                        level.ChildLevel = ReadLevel(jReader);
                        break;
                }
            }

            return level;
        }
    }
}