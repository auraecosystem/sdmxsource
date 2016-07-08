namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    using System;
    using System.Collections.Generic;
    using System.IO;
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
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Translator;
    using Org.Sdmxsource.Util;

    /// <summary>
    /// SeriesDataWriter class.
    /// </summary>
    public class SeriesDataWriter : AbstractJsonDataWriter
    {
        private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private bool _seriesArrayStarted = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="SeriesDataWriter" /> class.
        /// </summary>
        /// <param name="jsonGenerator">The jsonGenerator.</param>
        /// <param name="superObjectRetrievalManager">The superObjectRetrievalManager.</param>
        /// <param name="translator">The translator.</param>
        public SeriesDataWriter(JsonGenerator jsonGenerator, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, ITranslator translator)
            : base(jsonGenerator, superObjectRetrievalManager, translator)
        {
        }

        /// <summary>
        /// Writes json datset.
        /// </summary>
        /// <param name="datasetHeader">The dataset header.</param>
        protected override void WriteJsonDataSet(IDatasetHeader datasetHeader)
        {
            _log.Debug("[dataSets]");
            JsonGenerator.WriteArrayFieldStart("dataSets");

            _log.Debug("{}");
            JsonGenerator.WriteStartObject();
            DatasetAction action = DatasetAction.GetFromEnum(DatasetActionEnumType.Information);

            if (datasetHeader != null)
            {
                action = datasetHeader.Action;

                if (datasetHeader.ReportingBeginDate != default(DateTime))
                {
                    JsonGenerator.WriteStringField("reportingBegin", DateUtil.FormatDate(datasetHeader.ReportingBeginDate));
                }

                if (datasetHeader.ReportingEndDate != default(DateTime))
                {
                    JsonGenerator.WriteStringField("reportingEnd", DateUtil.FormatDate(datasetHeader.ReportingEndDate));
                }

                if (datasetHeader.ValidFrom != default(DateTime))
                {
                    JsonGenerator.WriteStringField("validFrom", DateUtil.FormatDate(datasetHeader.ValidFrom));
                }

                if (datasetHeader.ValidTo != default(DateTime))
                {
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
        /// Writes dataset attributes.
        /// </summary>
        /// <param name="datasetAttributes">The dataset attributes.</param>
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
        /// Starts a series.
        /// </summary>
        /// <param name="annotations">The annotations.</param>
        public override void StartSeries( params IAnnotation[] annotations )
        {
            base.StartSeries( annotations );

            if (!_seriesArrayStarted)
            {
                _log.Debug("{series}");
                JsonGenerator.WriteObjectFieldStart("series");

                _seriesArrayStarted = true;
            }
        }

        /// <summary>
        /// Writes the key.
        /// </summary>
        /// <param name="key">The key.</param>
        protected override void WriteKey(IKeyable key)
        {
            if (key.Series)
            {
                base.WriteKey(key);
            }
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="obs">Thge observation.</param>
        protected override void WriteObs(IObservation obs)
        {
            WriteJsonObs(CurrentKey, PrevKey, obs);
            PrevKey = CurrentKey;
        }

        /// <summary>
        /// Writes the dataset array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsDataset()
        {
            JsonGenerator.WriteArrayFieldStart("dataset");
            JsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes the series array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsSeries()
        {
            _log.Debug("[series]");
            JsonGenerator.WriteArrayFieldStart("series");

            int position = 0;
            IDimensionSuperObject timeDimension = null;

            foreach (IDimensionSuperObject dimension in CurrentDsdSuperObject.Dimensions)
            {
                if (dimension.Id.Equals(DimensionAtObservation))
                {
                    continue;
                }

                if (dimension.TimeDimension)
                {
                    // Always write the time dimension at the end.
                    timeDimension = dimension;
                }
                else
                {
                    WriteComponent(dimension, position);
                    position++;
                }
            }

            if (timeDimension != null)
            {
                WriteComponent(timeDimension, position);
            }

            _log.Debug("[/series]");
            JsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes the observation array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsObservation()
        {
            _log.Debug("[observation]");
            JsonGenerator.WriteArrayFieldStart("observation");

            IDimension dimension = DataStructureDefinition.GetDimension(DimensionAtObservation);
            IDimensionSuperObject superObject = CurrentDsdSuperObject.GetDimensionById(DimensionAtObservation);

            // Note that a Dimensions' position is 1 indexed, but we need it 0-indexed, so subtract 1
            WriteComponent(dimension, superObject, dimension.Position - 1);

            _log.Debug("[/observation]");
            JsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes the attributes object.
        /// </summary>
        protected override void WriteAttributes()
        {
            _log.Debug("{attributes}");
            JsonGenerator.WriteObjectFieldStart("attributes");

            JsonGenerator.WriteArrayFieldStart("dataset");

            foreach (IAttributeObject attr in DataStructureDefinition.DatasetAttributes)
            {
                IAttributeSuperObject superAttr = (IAttributeSuperObject)CurrentDsdSuperObject.GetComponentById(attr.Id);

                if (superAttr != null)
                {
                    WriteComponent(superAttr, -1);
                }
            }

            JsonGenerator.WriteEndArray();

            JsonGenerator.WriteArrayFieldStart("series");

            foreach (IAttributeObject dimension in DataStructureDefinition.GetSeriesAttributes(DimensionAtObservation))
            {
                IList<IAttributeSuperObject> seriesAttributes = CurrentDsdSuperObject.SeriesAttributes;

                foreach (IAttributeSuperObject attributeSuperObject in seriesAttributes)
                {
                    if (attributeSuperObject.Id.Equals(dimension.Id))
                    {
                        WriteComponent(attributeSuperObject, -1);
                        break;
                    }
                }
            }

            JsonGenerator.WriteEndArray();

            _log.Debug("[observation]");
            JsonGenerator.WriteArrayFieldStart("observation");

            foreach (IAttributeObject attr in DataStructureDefinition.GetObservationAttributes(DimensionAtObservation))
            {
                IAttributeSuperObject superAttr = (IAttributeSuperObject)CurrentDsdSuperObject.GetComponentById(attr.Id);

                if (superAttr != null)
                {
                    WriteComponent(superAttr, -1);
                }
            }

            _log.Debug("[/observation]");
            JsonGenerator.WriteEndArray();

            _log.Debug("{/attributes}");
            JsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Writes the closing tags along with the structure.
        /// </summary>
        /// <param name="footer">The footer.</param>
        public override void Close(params IFooterMessage[] footer)
        {
            base.Close(footer);

            try
            {
                // End the observations object.
                _log.Debug("{/observations}");
                JsonGenerator.WriteEndObject();

                // End the current series.
                _log.Debug("{/}");
                JsonGenerator.WriteEndObject();

                // End the series object.
                _log.Debug("{/series}");
                JsonGenerator.WriteEndObject();

                // End the dataSet object.
                _log.Debug("{/dataSet}");
                JsonGenerator.WriteEndObject();

                // End dataSets array.
                _log.Debug("[/dataSets]");
                JsonGenerator.WriteEndArray();

                WriteStructure();
            }
            catch (IOException e)
            {
                throw new ArgumentException("Illegal argument", e);
            }
            finally
            {
                JsonGenerator.Close();
            }
        }

        private void WriteJsonObs(string currentKey, string prevKey, IObservation obs)
        {
            int idx = GetReportedIndex(DimensionAtObservation, obs.ObsTime);

            if (currentKey.Equals(prevKey))
            {
                WriteJsonObs(obs, idx);
            }
            else
            {
                // Close the previous key if there was one open.
                if (prevKey != null)
                {
                    // End current object.
                    _log.Debug("{/}");
                    JsonGenerator.WriteEndObject();

                    // End Observations.
                    _log.Debug("/observations]");
                    JsonGenerator.WriteEndObject();
                }

                string seriesIndex = currentKey;

                // Start Series.
                _log.Debug("{series}");
                JsonGenerator.WriteObjectFieldStart("" + seriesIndex);

                _log.Debug("[attributes]");
                JsonGenerator.WriteArrayFieldStart("attributes");

                IList<IAttributeSuperObject> seriesAttributes = CurrentDsdSuperObject.SeriesAttributes;

                foreach (IAttributeSuperObject sBean in seriesAttributes)
                {
                    string id = sBean.Concept.Id;

                    // If this is Time Series query against the Series Key.
                    bool timeSeries = DimensionAtObservation.Equals(DimensionObject.TimeDimensionFixedId);
                    string value = null;

                    if (timeSeries)
                    {
                        if (obs.SeriesKey.GetAttribute(id) != null)
                        {
                            value = obs.SeriesKey.GetAttribute(id).Code;
                        }
                    }
                    else if (obs.GetAttribute(id) != null)
                    {
                        value = obs.GetAttribute(id).Code;
                    }

                    if (value == null)
                    {
                        JsonGenerator.WriteNull();
                    }
                    else
                    {
                        int reportedIndex = GetReportedIndex(id, value);
                        JsonGenerator.WriteNumber(reportedIndex);
                    }
                }

                _log.Debug("[/attributes]");
                JsonGenerator.WriteEndArray();

                _log.Debug("[annotations]");
                JsonGenerator.WriteArrayFieldStart("annotations");

                // Write the annotation values.
                foreach (IAnnotation currentAnnotation in obs.SeriesKey.Annotations)
                {
                    if (!Annotations.Contains(currentAnnotation))
                    {
                        Annotations.Add(currentAnnotation);
                    }

                    int index = Annotations.IndexOf(currentAnnotation);
                    JsonGenerator.WriteNumber(index);
                }

                _log.Debug("[/annotations]");
                JsonGenerator.WriteEndArray();
                _log.Debug("{observations}");
                JsonGenerator.WriteObjectFieldStart("observations");

                WriteJsonObs(obs, idx);
            }
        }

        private void WriteJsonObs(IObservation obs, int idx)
        {
            String seriesKey = "" + idx;
            _log.Debug("['variable series key']");
            JsonGenerator.WriteArrayFieldStart(seriesKey);

            // Write the observation value as the first array field.
            JsonGenerator.WriteString(obs.ObservationValue);

            // Write the attribute values.
            IList<int?> obsAttrs = new List<int?>();

            foreach (IAttributeSuperObject attr in CurrentDsdSuperObject.ObservationAttributes)
            {
                IKeyValue kv = obs.GetAttribute(attr.Id) ?? obs.SeriesKey.GetAttribute(attr.Id);
                string attrValue = (kv != null) ? kv.Code : null;

                if (attrValue == null)
                {
                    obsAttrs.Add(null);
                }
                else
                {
                    int index = GetReportedIndex(attr.Id, attrValue);
                    obsAttrs.Add(index);
                }
            }

            // Only write out the attributes, if they are not all null and there are no annotations following.
            if (ObjectUtil.ValidCollection(obsAttrs))
            {
                if (obsAttrs.Any(a => a.HasValue) || obs.Annotations.Count > 0)
                {
                    foreach (int? attrIdx in obsAttrs)
                    {
                        if (!attrIdx.HasValue)
                        {
                            JsonGenerator.WriteNull();
                        }
                        else
                        {
                            JsonGenerator.WriteNumber(attrIdx.Value);
                        }
                    }
                }
            }

            foreach (IAnnotation currentAnnotation in obs.Annotations)
            {
                if (!Annotations.Contains(currentAnnotation))
                {
                    Annotations.Add(currentAnnotation);
                }

                int index = Annotations.IndexOf(currentAnnotation);
                JsonGenerator.WriteNumber(index);
            }

            _log.Debug("[/'variable series key']");
            JsonGenerator.WriteEndArray();
        }

        private void WriteComponent(IComponent component, IComponentSuperObject superObject, int position)
        {
            _log.Debug("{}");
            JsonGenerator.WriteStartObject();
            JsonGenerator.WriteStringField("id", component.Id);
            JsonGenerator.WriteStringField("name", Translator.GetTranslation(superObject.Concept.Names));

            if (position >= 0)
            {
                JsonGenerator.WriteNumberField("keyPosition", position);
            }

            bool isTime = component.Id.Equals(DimensionObject.TimeDimensionFixedId);
            if (isTime)
            {
                JsonGenerator.WriteStringField("role", "time");
            }
            else
            {
                JsonGenerator.WriteNullField("role");
            }

            _log.Debug("[values]");
            JsonGenerator.WriteArrayFieldStart("values");
            IList<string> allCodes = GetReportedValues(component.Id);

            foreach (string currentCode in allCodes)
            {
                _log.Debug("{}");
                JsonGenerator.WriteStartObject();
                string id = currentCode;
                string name = currentCode;

                if (isTime)
                {
                    string start = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, true), TimeFormatEnumType.DateTime);
                    string end = DateUtil.FormatDate(DateUtil.FormatDate(currentCode, false), TimeFormatEnumType.DateTime);
                    JsonGenerator.WriteStringField("start", start);
                    JsonGenerator.WriteStringField("end", end);
                }
                else
                {
                    ICodelistSuperObject codelist = superObject.GetCodelist(true);

                    if (codelist != null)
                    {
                        ICodeSuperObject code = codelist.GetCodeByValue(currentCode);

                        if (code != null)
                        {
                            id = code.Id;
                            name = Translator.GetTranslation(code.Names);
                        }
                    }
                }

                JsonGenerator.WriteStringField("id", id);
                JsonGenerator.WriteStringField("name", name);
                _log.Debug("{/}");
                JsonGenerator.WriteEndObject();
            }

            _log.Debug("[/values]");
            JsonGenerator.WriteEndArray();
            _log.Debug("{/}");
            JsonGenerator.WriteEndObject();
        }
    }
}
