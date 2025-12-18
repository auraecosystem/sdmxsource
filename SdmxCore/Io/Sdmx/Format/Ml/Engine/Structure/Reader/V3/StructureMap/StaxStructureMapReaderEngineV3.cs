using System;
using System.Collections.Generic;
using global::Io.Sdmx.Api.Singleton;
using global::Io.Sdmx.Api.Xml;
using global::Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Util;
using global::Io.Sdmx.Format.Ml.Util;
using global::Io.Sdmx.Utils.Core.Application;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping;
using SdmxCore.IO.Sdmx.Format.Ml.Api.Engine;

namespace SdmxCore.Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.StructureMap
{
    public class StaxStructureMapReaderEngineV3 : AbstractStaxMaintainableReaderEngine<IStructureMapV3Object>, IFusionSingleton
    {
        private static StaxStructureMapReaderEngineV3 _instance;

        public StaxStructureMapReaderEngineV3() { }

        public static StaxStructureMapReaderEngineV3 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new StaxStructureMapReaderEngineV3();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        public override ISet<IStructureMapV3Object> ProcessSDMX(IStaxReader reader)
        {
            HashSet<IStructureMapV3Object> returnSet = new HashSet<IStructureMapV3Object>();

            string containerElement = reader.ElementName;
            while (reader.MoveNextNode())
            {
                string nodeName = reader.ElementName;
                if (reader.IsStartElement)
                {
                    if (nodeName.Equals("StructureMap"))
                    {
                        IStructureMapV3Object maint = ProcessMaint(reader);
                        if (!returnSet.Add(maint))
                        {
                            throw new SdmxSemmanticException("Duplicate Hierarchy found in message. AgencyId=" + maint.AgencyId + " Id=" + maint.Id + " Version=" + maint.Version);
                        }
                    }
                    else
                    {
                        StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                    }
                }
                else if (nodeName.Equals(containerElement))
                {
                    break;
                }
            }
            return returnSet;
        }

        /**
         * Start node is IncludedCodelist
         * @param reader
         * @return
         */
        private static IStructureMapV3Object ProcessMaint(IStaxReader reader)
        {
            var returnBean = new StructureMapV3MutableCore();
            StaxMaintainableUtilV3.ProcessObject(returnBean, reader);

            while (reader.IsStartElement)
            {
                string nodeName = reader.ElementName;
                if (nodeName.Equals("Source"))
                {
                    returnBean.SetSourceRef(StaxStructureRefReaderV3.GetStructureReference(reader, SdmxStructureEnumType.Dsd, SdmxStructureEnumType.Dataflow));
                }
                else if (nodeName.Equals("Target"))
                {
                    returnBean.SetTargetRef(StaxStructureRefReaderV3.GetStructureReference(reader, SdmxStructureEnumType.Dsd, SdmxStructureEnumType.Dataflow));
                }
                else if (nodeName.Equals("EpochMap"))
                {
                    ProcessEpochMap(reader, returnBean);
                }
                else if (nodeName.Equals("DatePatternMap"))
                {
                    ProcessTimePatternMap(reader, returnBean);
                }
                else if (nodeName.Equals("FrequencyFormatMapping"))
                {
                    ProcessFrequencyFormatMap(reader, returnBean);
                }
                else if (nodeName.Equals("ComponentMap"))
                {
                    ProcessComponentMap(reader, returnBean);
                }
                else if (nodeName.Equals("FixedValueMap"))
                {
                    ProcessFixedValueMap(reader, returnBean);
                }
                else
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
                reader.MoveNextNode();
            }
            return returnBean.ImmutableInstance;
        }

        private static void ProcessEpochMap(IStaxReader reader, StructureMapV3MutableCore map)
        {
            IEpochMapMutableObject returnBean = map.AddEpochMap();
            IDictionary<string, string> attributes = reader.GetAttributes();

            returnBean.BasePeriod = attributes["basePeriod"];
            if (attributes.TryGetValue("epochPeriod", out var epochValue) && Enum.TryParse<EPOCH>(epochValue, out var periodEpoch))
            {
                returnBean.EpochInterval = periodEpoch;
            }
            if (attributes.TryGetValue("resolvePeriod", out var periodValue) && Enum.TryParse<PERIOD_POSITION>(periodValue.ToUpperInvariant(), out var periodResolution))
            {
                returnBean.PeriodResolution = periodResolution;
            }
            ProcessBaseTimeMap(reader, returnBean);
        }


        private static void ProcessTimePatternMap(IStaxReader reader, StructureMapV3MutableCore map)
        {
            var returnBean = map.AddTimePatternMap();
            IDictionary<string, string> attributes = reader.GetAttributes();
            if (attributes.TryGetValue("resolvePeriod", out var periodValue) && Enum.TryParse<PERIOD_POSITION>(periodValue.ToUpperInvariant(),out var periodResolution))
            {
                returnBean.PeriodResolution = periodResolution;
            }
            returnBean.Pattern = attributes["sourcePattern"];
            returnBean.Locale = attributes["locale"];
            ProcessBaseTimeMap(reader, returnBean);
        }

        private static void ProcessBaseTimeMap(IStaxReader reader, ITimeComponentMapMutableObject returnBean)
        {
            StaxAnnotableUtilV3.ProcessObject(returnBean, reader);

            while (reader.IsStartElement)
            {
                string nodeName = reader.ElementName;
                if (nodeName.Equals("Source"))
                {
                    returnBean.SourceComponent = reader.GetElementText();
                }
                else if (nodeName.Equals("Target"))
                {
                    returnBean.TargetComponent = reader.GetElementText();
                }
                else if (nodeName.Equals("FrequencyDimension"))
                {
                    returnBean.OutputFrequencyDimId = reader.GetElementText();
                }
                else if (nodeName.Equals("MappedFrequencies"))
                {
                    //returnBean.setSourceComponent(reader.getElementText());
                    returnBean.OutputFrequencyId = reader.GetElementText();
                }
                else if (nodeName.Equals("TargetFrequencyID"))
                {
                    returnBean.OutputFrequencyId = reader.GetElementText();
                }
                else
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
                reader.MoveNextNode();
            }
        }

        private static void ProcessFrequencyFormatMap(IStaxReader reader, IStructureMapV3Mutable map)
        {
            //TODO
            while (reader.MoveNextNode())
            {
                string nodeName = reader.ElementName;
                if (reader.IsStartElement)
                {
                    if (nodeName.Equals("FrequencyId"))
                    {
                        //TODO
                    }
                    else if (nodeName.Equals("DatePattern"))
                    {
                        //TODO
                    }
                }
                else if (nodeName.Equals("FrequencyFormatMapping"))
                {
                    return;
                }
            }
        }

        private static void ProcessComponentMap(IStaxReader reader, StructureMapV3MutableCore map)
        {
            IComponentMapV3MutableObject returnBean = map.AddComponentMap();
            StaxAnnotableUtilV3.ProcessObject(returnBean, reader);
            while (reader.IsStartElement)
            {
                string nodeName = reader.ElementName;
                if (nodeName.Equals("Source"))
                {
                    returnBean.AddSourceComponent(reader.GetElementText());
                }
                else if (nodeName.Equals("Target"))
                {
                    returnBean.AddTargetComponent(reader.GetElementText());
                }
                else if (nodeName.Equals("RepresentationMap"))
                {
                    returnBean.SetRepresentationMapRef(StaxStructureRefReaderV3.GetStructureReference(reader, SdmxStructureEnumType.RepresentationMapV30));
                }
                else
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
                reader.MoveNextNode();
            }
        }

        private static void ProcessFixedValueMap(IStaxReader reader, StructureMapV3MutableCore map)
        {
            StaxAnnotableUtilV3.ProcessObject(map, reader);

            string source = null;
            string target = null;
            string value = null;
            while (reader.IsStartElement)
            {
                string nodeName = reader.ElementName;
                if (nodeName.Equals("Source"))
                {
                    source = reader.GetElementText();
                }
                else if (nodeName.Equals("Target"))
                {
                    target = reader.GetElementText();
                }
                else if (nodeName.Equals("Value"))
                {
                    if (value != null)
                    {
                        value += "," + reader.GetElementText();
                    }
                    else
                    {
                        value = reader.GetElementText();
                    }
                }
                else
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
                reader.MoveNextNode();
            }
            if (source != null)
            {
                map.AddFixedInput(source, value);
            }
            else if (target != null)
            {
                map.AddFixedOutput(target, value);
            }
            else
            {
                throw new SdmxSemmanticException("FixedValueMap requires either a Source or Target value");
            }
        }
    }

}
