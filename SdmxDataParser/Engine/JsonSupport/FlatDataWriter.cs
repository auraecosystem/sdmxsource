namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using log4net;

    using Org.Sdmxsource.Json;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Translator;
    using Org.Sdmxsource.Util;

    /// <summary>
    /// 
    /// </summary>
    public class FlatDataWriter : AbstractJsonDataWriter
    {
        private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private bool _observationsArrayStarted = false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonGenerator"></param>
        /// <param name="superObjectRetrievalManager"></param>
        /// <param name="translator"></param>
        public FlatDataWriter(JsonGenerator jsonGenerator, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, ITranslator translator)
            : base(jsonGenerator, superObjectRetrievalManager, translator)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="datasetHeader"></param>
        protected override void WriteJsonDataSet(IDatasetHeader datasetHeader)
        {
            _log.Debug("[dataSets]");
            JsonGenerator.WriteArrayFieldStart("dataSets"); // Start the JSON "datasSets" section

            _log.Debug("{}");
            JsonGenerator.WriteStartObject();
            DatasetAction action = DatasetActionEnumType.Information;

            if (datasetHeader != null)
            {
                action = datasetHeader.Action;

                if (datasetHeader.ReportingBeginDate != default(DateTime))
                {
                    //TODO: DateTime cannot be null in C#
                    JsonGenerator.WriteStringField("reportingBegin",
                        DateUtil.FormatDate(datasetHeader.ReportingBeginDate));
                }

                if (datasetHeader.ReportingEndDate != default(DateTime))
                {
                    //TODO: DateTime cannot be null in C#
                    JsonGenerator.WriteStringField("reportingEnd",
                        DateUtil.FormatDate(datasetHeader.ReportingEndDate));
                }

                if (datasetHeader.ValidFrom != default(DateTime))
                {
                    //TODO: DateTime cannot be null in C#
                    JsonGenerator.WriteStringField("validFrom", DateUtil.FormatDate(datasetHeader.ValidFrom));
                }

                if (datasetHeader.ValidTo != default(DateTime))
                {
                    //TODO: DateTime cannot be null in C#
                    JsonGenerator.WriteStringField("validTo", DateUtil.FormatDate(datasetHeader.ValidTo));
                }

                if (datasetHeader.PublicationYear > 0)
                {
                    JsonGenerator.WriteNumberField("publicationYear", datasetHeader.PublicationYear);
                }

                if (ObjectUtil.ValidString(datasetHeader.PublicationPeriod))
                {
                    JsonGenerator.WriteStringField("publicationPeriod", datasetHeader.PublicationPeriod);
                }
            }

            JsonGenerator.WriteStringField("action", action.Action);

            if (Annotations != null)
            {
                _log.Debug("[annotations]");
                JsonGenerator.WriteArrayFieldStart("annotations");

                // Write the annotation values
                foreach (IAnnotation currentAnnotation in Annotations)
                {
                    if (!Annotations.Contains(currentAnnotation))
                    {
                        Annotations.Add(currentAnnotation);
                    }

                    int idx = Annotations.IndexOf(currentAnnotation);
                    JsonGenerator.WriteNumber(idx);
                }

                _log.Debug("[/annotations]");
                JsonGenerator.WriteEndArray();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="annotations"></param>
        public override void StartSeries(params IAnnotation[] annotations)
        {
            base.StartSeries(annotations);

            if (!_observationsArrayStarted)
            {
                // This is flat, so do not write a series tag but go straight into the observations tag
                _log.Debug("{observations}");
                JsonGenerator.WriteObjectFieldStart("observations");

                _observationsArrayStarted = true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="datasetAttributes"></param>
        protected override void WriteDatasetAttributes(IList<IKeyValue> datasetAttributes)
        {
            base.WriteDatasetAttributes(datasetAttributes);

            _log.Debug("[attributes]");
            JsonGenerator.WriteArrayFieldStart("attributes");

            foreach (var attr in CurrentDsdSuperObject.DatasetAttributes)
            {
                var currentKeyValue = datasetAttributes.FirstOrDefault(a => attr.Concept.Id == a.Concept);

                if (currentKeyValue == null || string.IsNullOrWhiteSpace(currentKeyValue.Code))
                {
                    JsonGenerator.WriteNull();
                }
                else
                {
                    var reportedIndex = GetReportedIndex(currentKeyValue.Concept, currentKeyValue.Code);
                    JsonGenerator.WriteNumber(reportedIndex);
                }
            }

            _log.Debug("[/attributes]");
            JsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        protected override void WriteKey(IKeyable key)
        {
            if (key.Series)
            {
                base.WriteKey(key);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obs"></param>
        protected override void WriteObs(IObservation obs)
        {
            WriteJsonObs(CurrentKey, obs);
        }

        private void WriteJsonObs(string currentKey, IObservation obs)
        {
            string seriesKey = currentKey + ":" + GetReportedIndex(DimensionObject.TimeDimensionFixedId, obs.ObsTime);
            WriteJsonObs(obs, seriesKey);
        }

        private void WriteJsonObs(IObservation obs, string seriesKey)
        {
            _log.Debug("['variable series key']");
            JsonGenerator.WriteArrayFieldStart(seriesKey);

            // Write the observation value as the first array field
            JsonGenerator.WriteString(obs.ObservationValue);

            // Write the attribute values (or null)
            foreach ( IAttributeSuperObject attr in CurrentDsdSuperObject.Attributes.Where( a => a.AttachmentLevel != AttributeAttachmentLevel.DataSet ) )
            {
                IKeyValue kv = obs.GetAttribute(attr.Id);
                if (kv == null)
                {
                    kv = obs.SeriesKey.GetAttribute(attr.Id);
                }

                string attrValue = (kv != null) ? kv.Code : null;

                if (attrValue == null)
                {
                    JsonGenerator.WriteNull();
                }
                else
                {
                    int idx = GetReportedIndex(attr.Id, attrValue);
                    JsonGenerator.WriteNumber(idx);
                }
            }

            // Write the annotation values
            foreach (IAnnotation currentAnnotation in obs.SeriesKey.Annotations)
            {
                if (!Annotations.Contains(currentAnnotation))
                {
                    Annotations.Add(currentAnnotation);
                }

                int idx = Annotations.IndexOf(currentAnnotation);
                JsonGenerator.WriteNumber(idx);
            }

            foreach (IAnnotation currentAnnotation in obs.Annotations)
            {
                if (!Annotations.Contains(currentAnnotation))
                {
                    Annotations.Add(currentAnnotation);
                }

                int idx = Annotations.IndexOf(currentAnnotation);
                JsonGenerator.WriteNumber(idx);
            }

            _log.Debug("[/'variable series key']");
            JsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="footer"></param>
        public override void Close(params IFooterMessage[] footer)
        {
            base.Close(footer);

            try
            {
                _log.Debug("{/observations}");
                JsonGenerator.WriteEndObject(); // End observations

                _log.Debug("{/}");
                JsonGenerator.WriteEndObject(); //End ???

                _log.Debug("[/dataSets]");
                JsonGenerator.WriteEndArray(); // End dataSets array

                WriteStructure();
            }
            catch (System.IO.IOException e)
            {
                throw new ArgumentException("Illegal argument", e);
            }
            finally
            {
                try
                {
                    JsonGenerator.Close();
                }
                catch (System.IO.IOException e)
                {
                    //e.printStackTrace( );
                }
            }
        }

        /// <summary>
        /// Write: root -> structure -> dimensions -> dataset
        /// </summary>
        protected override void WriteDimensionsDataset()
        {
            // NOTE: In this release we are not writing this section.  Instead this information can be located under: root -> datasets
            JsonGenerator.WriteArrayFieldStart("dataset");
            JsonGenerator.WriteEndArray(); //End the dataset array
        }

        /// <summary>
        /// Write: root -> structure -> dimensions -> series
        /// </summary>
        protected override void WriteDimensionsSeries()
        {
            // Flat data types do not need an entry in the series
            JsonGenerator.WriteArrayFieldStart("series");
            JsonGenerator.WriteEndArray(); //End series array
        }

        /// <summary>
        /// Write structure -> dimensions -> observations
        /// </summary>
        protected override void WriteDimensionsObservation()
        {
            _log.Debug("[observation]");
            JsonGenerator.WriteArrayFieldStart("observation");

            int i = 0;
            IDimensionSuperObject timeDimension = null;
            foreach (IDimensionSuperObject dimension in CurrentDsdSuperObject.Dimensions)
            {
                if (dimension.TimeDimension)
                {
                    // Always write the Time Dimension at the end
                    timeDimension = dimension;
                }
                else
                {
                    WriteComponent(dimension, i);
                    i++;
                }
            }

            if (timeDimension != null)
            {
                WriteComponent(timeDimension, i);
            }

            JsonGenerator.WriteEndArray(); //End observation array
            _log.Debug("[/observation]");
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void WriteAttributes()
        {
            _log.Debug("{attributes}");
            JsonGenerator.WriteObjectFieldStart("attributes");

            JsonGenerator.WriteArrayFieldStart("dataset");
            foreach ( IAttributeObject attr in DataStructureDefinition.DatasetAttributes ) {

                IAttributeSuperObject superAttr = ( IAttributeSuperObject ) CurrentDsdSuperObject.GetComponentById( attr.Id );

                if ( superAttr != null ) {
                    WriteComponent( superAttr, -1 );
                }
            }
            JsonGenerator.WriteEndArray(); //End dataset array

            JsonGenerator.WriteArrayFieldStart("series");
            JsonGenerator.WriteEndArray(); //End series array

            _log.Debug("[observation]");
            JsonGenerator.WriteArrayFieldStart("observation");

            foreach ( IAttributeSuperObject attribute in CurrentDsdSuperObject.Attributes.Where( a => a.AttachmentLevel != AttributeAttachmentLevel.DataSet ) )
            {
                WriteComponent( attribute, -1);
            }

            _log.Debug("[/observation]");
            JsonGenerator.WriteEndArray(); //End observation array
            _log.Debug("{/attributes}");
            JsonGenerator.WriteEndObject(); //End attributes
        }
    }
}
