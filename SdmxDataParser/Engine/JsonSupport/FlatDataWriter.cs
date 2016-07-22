namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    using System;
    using System.Linq;

    using log4net;

    using Org.Sdmxsource.Json;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.DataParser.Model;
    using Org.Sdmxsource.Translator;

    /// <summary>
    /// FlatDataWriter class.
    /// </summary>
    public class FlatDataWriter : AbstractJsonDataWriter
    {
        private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private bool _observationsArrayStarted = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="FlatDataWriter" /> class.
        /// </summary>
        /// <param name="jsonGenerator">The jsonGenerator.</param>
        /// <param name="superObjectRetrievalManager">The superObjectRetrievalManager.</param>
        /// <param name="translator">The translator.</param>
        public FlatDataWriter(JsonGenerator jsonGenerator, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, ITranslator translator)
            : base(jsonGenerator, superObjectRetrievalManager, translator)
        {
        }

        /// <summary>
        /// Starts the series.
        /// </summary>
        /// <param name="annotations">The annotations.</param>
        public override void StartSeries(params IAnnotation[] annotations)
        {
            base.StartSeries(annotations);

            if (!_observationsArrayStarted)
            {
                _log.Debug("{observations}");
                JsonGenerator.WriteObjectFieldStart("observations");

                _observationsArrayStarted = true;
            }
        }

        /// <summary>
        /// Writes the onservation.
        /// </summary>
        /// <param name="obs">The observation.</param>
        protected override void WriteObs(IObservation obs)
        {
            WriteJsonObs(CurrentKey, obs);
        }

        /// <summary>
        /// Writes the closing tags (only if needed) for the
        /// - observations object in the current dataSet object
        /// - current dataSet object
        /// - dataSets array
        /// along with the structure.
        /// </summary>
        /// <param name="footer">The footer.</param>
        public override void Close(params IFooterMessage[] footer)
        {
            base.Close(footer);

            try
            {
                JsonGenerator.WriteEnd();

                if (CurrentPosition == DataPosition.SeriesKey || CurrentPosition == DataPosition.SeriesKeyAttribute ||
                    CurrentPosition == DataPosition.Observation || CurrentPosition == DataPosition.ObservationAttribute)
                {
                    JsonGenerator.WriteEnd();

                    if (CurrentPosition == DataPosition.Observation || CurrentPosition == DataPosition.ObservationAttribute)
                    {
                        JsonGenerator.WriteEnd();
                    }
                }

                WriteStructure();
            }
            catch (System.IO.IOException e)
            {
                throw new ArgumentException("Illegal argument", e);
            }
            finally
            {
                JsonGenerator.Close();
            }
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
            JsonGenerator.WriteArrayFieldStart("series");
            JsonGenerator.WriteEndArray();
        }

        /// <summary>
        /// Writes the observation array into root -> structure -> dimensions.
        /// </summary>
        protected override void WriteDimensionsObservation()
        {
            _log.Debug("[observation]");
            JsonGenerator.WriteArrayFieldStart("observation");

            int position = 0;
            IDimensionSuperObject timeDimension = null;

            foreach (IDimensionSuperObject dimension in CurrentDsdSuperObject.Dimensions)
            {
                if (dimension.TimeDimension)
                {
                    // Always write the Time Dimension at the end.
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

            JsonGenerator.WriteEndArray();
            _log.Debug("[/observation]");
        }

        /// <summary>
        /// Writes the attributes.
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
            JsonGenerator.WriteEndArray();

            _log.Debug("[observation]");
            JsonGenerator.WriteArrayFieldStart("observation");

            foreach (IAttributeSuperObject attribute in CurrentDsdSuperObject.Attributes.Where(a => a.AttachmentLevel != AttributeAttachmentLevel.DataSet))
            {
                WriteComponent(attribute, -1);
            }

            _log.Debug("[/observation]");
            JsonGenerator.WriteEndArray();
            _log.Debug("{/attributes}");
            JsonGenerator.WriteEndObject();
        }

        private void WriteJsonObs(string currentKey, IObservation obs)
        {
            string seriesKey = CurrentDsdSuperObject.TimeDimension != null
                ? currentKey + ":" + GetReportedIndex(DimensionObject.TimeDimensionFixedId, obs.ObsTime)
                : currentKey;

            WriteJsonObs(obs, seriesKey);
        }

        private void WriteJsonObs(IObservation obs, string seriesKey)
        {
            _log.Debug("['variable series key']");
            JsonGenerator.WriteArrayFieldStart(seriesKey);

            // Write the observation value as the first array field.
            JsonGenerator.WriteRawValue(obs.ObservationValue);

            // Write the attribute values (or null).
            foreach (IAttributeSuperObject attr in CurrentDsdSuperObject.Attributes.Where(a => a.AttachmentLevel != AttributeAttachmentLevel.DataSet))
            {
                IKeyValue kv = obs.GetAttribute(attr.Id) ?? obs.SeriesKey.GetAttribute(attr.Id);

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

            // Write the annotation values.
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
    }
}
