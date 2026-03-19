using System;
using System.Collections.Generic;
using System.Text;
using Io.Sdmx.Api.Singleton;
using Io.Sdmx.Utils.Core.Application;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping.V3;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2
{
    public class SdmxJsonRepresentationMapReaderEngineV2: SdmxJsonMaintainableBeanReaderEngineV2<IMaintainableObject>, IFusionSingleton
    {
        private static SdmxJsonRepresentationMapReaderEngineV2 _instance;

        public static SdmxJsonRepresentationMapReaderEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonRepresentationMapReaderEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }


        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonRepresentationMapReaderEngineV2() : base(SdmxStructureEnumType.RepresentationMapV30)
        {
        }

        protected override IMaintainableObject Build(JsonReader jReader, ISdmxObjectRetrievalManager beanRetrievalManager)
        {
            var bean = new RepresentationMapMutableCore();

            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                if (SdmxJsonMaintainableUtil.ProcessBean(bean, jReader))
                {
                    continue;
                }

                switch (jReader.GetCurrentFieldName())
                {
                    case "source":
                        ProcessSourceRefs(jReader, bean);
                        break;

                    case "target":
                        ProcessTargetRefs(jReader, bean);
                        break;

                    case "representationMappings":
                        ProcessMappedRelationships(jReader, bean);
                        break;
                }
            }

            return bean.ImmutableInstance;
        }

        private void ProcessTargetRefs(JsonReader jReader, IRepresentationMapMutableObject mutable)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }

                if (jReader.GetCurrentFieldName() != null && jReader.GetValueAsString() != null)
                {
                    switch (jReader.GetCurrentFieldName())
                    {
                        case "dataType":
                            Enum.TryParse<TextEnumType>(jReader.GetValueAsString(), out var dataType);
                            mutable.AddTargetRef(TextType.ParseString(jReader.GetValueAsString()));
                            break;

                        case "codelist":
                            mutable.AddTargetRef(new StructureReferenceImpl(jReader.GetValueAsString()));
                            break;
                    }
                }
            }
        }

        private void ProcessSourceRefs(JsonReader jReader, IRepresentationMapMutableObject mutable)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }

                if (jReader.GetCurrentFieldName() != null && jReader.GetValueAsString() != null)
                {
                    switch (jReader.GetCurrentFieldName())
                    {
                        case "dataType":
                            mutable.AddSourceRef(TextType.ParseString(jReader.GetValueAsString()));
                            break;

                        case "codelist":
                            mutable.AddSourceRef(new StructureReferenceImpl(jReader.GetValueAsString()));
                            break;
                    }
                }
            }
        }

        private void ProcessMappedRelationships(JsonReader jReader, IRepresentationMapMutableObject mutable)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }

                if (jReader.IsStartObject())
                {
                    ProcessMappedRelationship(jReader, mutable);
                }
            }
        }

        private void ProcessMappedRelationship(JsonReader jReader, IRepresentationMapMutableObject mutable)
        {
            var mr = mutable.AddMappedRelationship();

            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                if (SdmxJsonAnnotableUtil.ProcessBean(mr, jReader))
                {
                    continue;
                }

                switch (jReader.GetCurrentFieldName())
                {
                    case "validFrom":
                        mr.ValidFrom = jReader.GetValueAsString();
                        break;

                    case "validTo":
                        mr.ValidTo = jReader.GetValueAsString();
                        break;

                    case "sourceValues":
                        ProcessSourceValues(jReader, mr);
                        break;

                    case "targetValues":
                        foreach (var targetValue in jReader.ReadStringArray())
                        {
                            mr.AddTargetValue(targetValue);
                        }
                        break;
                }
            }
        }

        private void ProcessSourceValues(JsonReader jReader, IMappedRelationshipMutableObject mr)
        {
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }

                if (jReader.IsStartObject())
                {
                    ProcessSourceValue(jReader, mr);
                }
            }
        }

        private void ProcessSourceValue(JsonReader jReader, IMappedRelationshipMutableObject mr)
        {
            var mv = mr.AddSourceValue();

            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }

                switch (jReader.GetCurrentFieldName())
                {
                    case "isRegEx":
                        mv.RegEx = jReader.GetValueAsBoolean() ?? false;
                        break;

                    case "startIndex":
                        mv.StartIndex = jReader.GetValueAsInt();
                        break;

                    case "endIndex":
                        mv.EndIndex = jReader.GetValueAsInt();
                        break;

                    case "value":
                        mv.Value = jReader.GetValueAsString();
                        break;
                }
            }
        }
    }
}
