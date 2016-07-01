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
    /// 
    /// </summary>
    public class SeriesDataWriter : AbstractJsonDataWriter
    {
        private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private bool _seriesArrayStarted = false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonGenerator"></param>
        /// <param name="superObjectRetrievalManager"></param>
        /// <param name="translator"></param>
        public SeriesDataWriter(JsonGenerator jsonGenerator, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, ITranslator translator)
            : base(jsonGenerator, superObjectRetrievalManager, translator)
        {
        }

        /// <summary>
        /// Write: root -> dataSets
        /// </summary>
        /// <param name="datasetHeader"></param>
        protected override void WriteJsonDataSet(IDatasetHeader datasetHeader)
        {
            _log.Debug("[dataSets]");
            JsonGenerator.WriteArrayFieldStart("dataSets"); // Start the JSON "datasSets" section

            _log.Debug("{}");
            JsonGenerator.WriteStartObject();
            DatasetAction action = DatasetAction.GetFromEnum(DatasetActionEnumType.Information);

            if (datasetHeader != null)
            {
                action = datasetHeader.Action;

                if (datasetHeader.ReportingBeginDate != default(DateTime))
                {
                    //TODO: DateTime cannot be null in C#
                    JsonGenerator.WriteStringField("reportingBegin", DateUtil.FormatDate(datasetHeader.ReportingBeginDate));
                }

                if (datasetHeader.ReportingEndDate != default(DateTime))
                {
                    //TODO: DateTime cannot be null in C#
                    JsonGenerator.WriteStringField("reportingEnd", DateUtil.FormatDate(datasetHeader.ReportingEndDate));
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
        /// <param name="datasetAttributes"></param>
        protected override void WriteDatasetAttributes( IList<IKeyValue> datasetAttributes )
        {
            base.WriteDatasetAttributes( datasetAttributes );

            _log.Debug( "[attributes]" );
            JsonGenerator.WriteArrayFieldStart( "attributes" );

            foreach ( var attr in CurrentDsdSuperObject.DatasetAttributes ) {
                var currentKeyValue = datasetAttributes.FirstOrDefault( a => attr.Concept.Id == a.Concept );

                if ( currentKeyValue == null || string.IsNullOrWhiteSpace( currentKeyValue.Code ) ) {
                    JsonGenerator.WriteNull( );
                }
                else {
                    var reportedIndex = GetReportedIndex( currentKeyValue.Concept, currentKeyValue.Code );
                    JsonGenerator.WriteNumber( reportedIndex );
                }
            }

            _log.Debug( "[/attributes]" );
            JsonGenerator.WriteEndArray();

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="annotations"></param>
        public override void StartSeries( params IAnnotation[] annotations )
        {
            base.StartSeries( annotations );

            if ( !_seriesArrayStarted ) {
                // Non-flat now needs the series tag
                _log.Debug( "{series}" );
                JsonGenerator.WriteObjectFieldStart( "series" );

                _seriesArrayStarted = true;
            }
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
            WriteJsonObs(CurrentKey, PrevKey, obs);
            PrevKey = CurrentKey;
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
                // Close the previous key if there was one open
                if (prevKey != null)
                {
                    _log.Debug("{/}");
                    JsonGenerator.WriteEndObject(); // End current object
                    _log.Debug("/observations]");
                    JsonGenerator.WriteEndObject(); // End Observations
                }
                prevKey = currentKey;

                string seriesIndex = currentKey;

                _log.Debug("{series}");
                JsonGenerator.WriteObjectFieldStart("" + seriesIndex); // Start Series

                _log.Debug("[attributes]");
                JsonGenerator.WriteArrayFieldStart("attributes");

                IList<IAttributeSuperObject> seriesAttributes = CurrentDsdSuperObject.SeriesAttributes;

                foreach (IAttributeSuperObject sBean in seriesAttributes)
                {
                    string id = sBean.Concept.Id;

                    // If this is Time Series query against the Series Key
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

                // Write the annotation values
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

            // Write the observation value as the first array field
            JsonGenerator.WriteString(obs.ObservationValue);

            // Write the attribute values
            IList<int?> obsAttrs = new List<int?>();
            foreach (IAttributeSuperObject attr in CurrentDsdSuperObject.ObservationAttributes)
            {
                IKeyValue kv = obs.GetAttribute(attr.Id);

                if (kv == null)
                {
                    kv = obs.SeriesKey.GetAttribute(attr.Id);
                }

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

            // Only write out the attributes, if they are not all null and there are no annotations following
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
            _log.Debug("[series]");
            JsonGenerator.WriteArrayFieldStart("series");

            int i = 0;
            IDimensionSuperObject timeDimension = null;

            foreach (IDimensionSuperObject dimension in CurrentDsdSuperObject.Dimensions)
            {
                if (dimension.Id.Equals(DimensionAtObservation))
                {
                    continue;
                }

                if (dimension.TimeDimension)
                {
                    // Always write the time dimension at the end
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

            _log.Debug("[/series]");
            JsonGenerator.WriteEndArray(); //End series array
        }

        /// <summary>
        /// Write: root -> structure -> dimensions -> observations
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
            JsonGenerator.WriteEndArray(); //End observation array
        }

        private void WriteComponent(IComponent component, IComponentSuperObject superObject, int position)
        {
            _log.Debug("{}");
            JsonGenerator.WriteStartObject(); //Start component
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
                JsonGenerator.WriteStartObject(); //Start code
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
                JsonGenerator.WriteEndObject(); //End code
            }

            _log.Debug("[/values]");
            JsonGenerator.WriteEndArray();
            _log.Debug("{/}");
            JsonGenerator.WriteEndObject(); // End component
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

            JsonGenerator.WriteEndArray(); //End series array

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
            JsonGenerator.WriteEndArray(); //End observation array

            _log.Debug("{/attributes}");
            JsonGenerator.WriteEndObject(); //End attributes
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
                _log.Debug("{/}");
                JsonGenerator.WriteEndObject(); // End the current Observation object

                _log.Debug("{/observations}");
                JsonGenerator.WriteEndObject(); // End observations

                _log.Debug("{/}");
                JsonGenerator.WriteEndObject(); // End the current series object

                _log.Debug("{/series}");
                JsonGenerator.WriteEndObject(); //End the series tag

                _log.Debug("[/dataSets]");
                JsonGenerator.WriteEndArray(); // End dataSets array

                WriteStructure();
            }
            catch (IOException e)
            {
                throw new ArgumentException("Illegal argument", e);
            }
            finally
            {
                try
                {
                    JsonGenerator.Close();
                }
                catch (IOException e)
                {
                    //TODO: e.printStackTrace( );
                }
            }
        }
    }
}
