namespace Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.Mapping
{
    using System.Collections.Generic;
    using Io.Sdmx.Api.Singleton;
    using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
    using Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3;
    using Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.Util;
    using Io.Sdmx.Utils.Core.Application;
    using Io.Sdmx.Utils.Core.Xml;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Util.Date;

    public class StaxRepresentationMapWriterEngineV3 : AbstractV3Writer<IRepresentationMapObject>, IFusionSingleton
    {
        private static StaxRepresentationMapWriterEngineV3 _instance;

        //Private constructor - lazy load instance
        private StaxRepresentationMapWriterEngineV3() { }

        public static StaxRepresentationMapWriterEngineV3 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new StaxRepresentationMapWriterEngineV3();
                    IFusionObjectStore.RegisterInstance(_instance);
                }

                return _instance;
            }       
        }
     
        public void DestroyInstance()
        {
            _instance = null;
        }
      
        protected override string RootNodeName => "RepresentationMap";        
       
        protected override void WriteMaintainableInternal(IRepresentationMapObject maint, IExternalMaintainableLinks externalLinks, StaxWriter writer)
        {
            foreach (IRepresentationMapRefObject reference in maint.SourceRef) {
                if (reference.EnumerationRef != null)
                {
                    StaxRefUtilV3.WriteReference(reference.EnumerationRef, writer, "SourceCodelist");
                }
                else
                {
                    writer.WriteElement(Ns, "SourceDataType", reference.TextType.Sdmx3);
                }
            }
            foreach (IRepresentationMapRefObject reference in maint.TargetRef) {
                if (reference.EnumerationRef != null)
                {
                    StaxRefUtilV3.WriteReference(reference.EnumerationRef, writer, "TargetCodelist");
                }
                else
                {
                    writer.WriteElement(Ns, "TargetDataType", reference.TextType.Sdmx3);
                }
            }
            WriteMappedValues(maint.MappedValues, writer);
        }

        private void WriteMappedValues(IList<IMappedRelationshipObject> maps, StaxWriter writer)
        {
            foreach (IMappedRelationshipObject map in maps)
            {
                writer.WriteStartElement(Ns, "RepresentationMapping");
                WriteMappedValue(map, writer);
                writer.WriteEndElement(); //End RepresentationMapping
            }
        }

        private void WriteMappedValue(IMappedRelationshipObject map, StaxWriter writer)
        {
            if (map.ValidityPeriod != null)
            {
                ISdmxPeriod period = map.ValidityPeriod;
                if (period.HasStartPeriod())
                {
                    //NOTE SDMX Schema for 3.0 expects a full date, 2008 is invalid, 2008-01-01 is okay
                    writer.WriteAttribute("validFrom", DateUtil.FormatDate(period.GetStartPeriod().Date, TimeFormat.Date));
                }
                if (period.HasEndPeriod())
                {
                    //NOTE SDMX Schema for 3.0 expects a full date, 2008 is invalid, 2008-12-31 is okay                    
                    writer.WriteAttribute("validTo", DateUtil.FormatDate(DateUtil.FormatDateWithOffSet(period.GetEndPeriod().PeriodEndDate, false), TimeFormatEnumType.Date));               
                }
            }
            StaxAnnotableWriterUtilV3.WriteObject(map, writer);
            WriteSourceValues(map.SourceValue, writer);
            foreach (string target in map.TargetValue)
            {
                writer.WriteElement(Ns, "TargetValue", target);
            }
        }

        private void WriteSourceValues(IList<IMappedValueObject> sourceValues, StaxWriter writer)
        {
            foreach (IMappedValueObject map in sourceValues)
            {
                writer.WriteStartElement(Ns, "SourceValue");
                WriteSourceValue(map, writer);
                writer.WriteEndElement(); //End SourceValue
            }
        }

        private void WriteSourceValue(IMappedValueObject sourceValue, StaxWriter writer)
        {
            if (sourceValue.IsRegEx())
            {
                writer.WriteAttribute("isRegEx", sourceValue.IsRegEx().ToString().ToLower());
            }
            if (sourceValue.StartIndex > 0)
            {
                writer.WriteAttribute("startIndex", sourceValue.StartIndex);
            }
            if (sourceValue.EndIndex > 0)
            {
                writer.WriteAttribute("endIndex", sourceValue.EndIndex);
            }
            writer.WriteElementText(sourceValue.Value);
        }
    }

}