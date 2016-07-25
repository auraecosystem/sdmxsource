namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using log4net;

    using Org.Sdmxsource.Json;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Translator;
    using Org.Sdmxsource.Util;

    /// <summary>
    /// Abstract JsonDataWriter class.
    /// </summary>
    public abstract class AbstractJsonDataWriter : DatasetInfoDataWriterEngine
    {
        private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Gets or sets the previous key.
        /// </summary>
        protected string PrevKey { get; set; }

        /// <summary>
        /// Gets the current key.
        /// </summary>
        protected string CurrentKey { get; private set; }

        /// <summary>
        /// Gets the json generator.
        /// </summary>
        protected JsonGenerator JsonGenerator { get; private set; }

        /// <summary>
        /// Gets the annotatinos.
        /// </summary>
        protected IList<IAnnotation> Annotations { get; private set; }

        /// <summary>
        /// Gets the translator.
        /// </summary>
        public ITranslator Translator { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractJsonDataWriter" /> class.
        /// </summary>
        /// <param name="jsonGenerator">The json generator.</param>
        /// <param name="superObjectRetrievalManager">The superObjectRetrievalManager.</param>
        /// <param name="translator">The translator.</param>
        protected AbstractJsonDataWriter(JsonGenerator jsonGenerator, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, ITranslator translator) 
            : base(superObjectRetrievalManager)
        {
            JsonGenerator = jsonGenerator;
            Translator = translator;
        }

        /// <summary>
        /// Starts a dataset with the data conforming to the DSD.
        /// </summary>
        /// <param name="dataflow">The dataflow.</param>
        /// <param name="dsd">The data structure definition.</param>
        /// <param name="header">The header.</param>
        /// <param name="annotations">The annotations.</param>
        public override void StartDataset(IDataflowObject dataflow, IDataStructureObject dsd, IDatasetHeader header, params IAnnotation[] annotations)
        {
            base.StartDataset(dataflow, dsd, header, annotations);

            if (annotations != null)
            {
                Annotations = new List<IAnnotation>(annotations);
            }

            WriteJsonDataSet(header);
        }

        /// <summary>
        /// Writes the key.
        /// </summary>
        /// <param name="key">The key.</param>
        protected override void WriteKey(IKeyable key)
        {
            if (key == null)
            {
                throw new ArgumentNullException("key");
            }

            if (!key.Series)
            {
                return;
            }

            base.WriteKey(key);

            StringBuilder sb = new StringBuilder();
            string delimiter = "";

            foreach (IKeyValue kv in key.Key)
            {
                int currentIndex = GetReportedIndex(kv.Concept, kv.Code);
                sb.Append(delimiter + currentIndex);
                delimiter = ":";
            }

            if (CurrentKey != null)
            {
                PrevKey = CurrentKey;
            }

            CurrentKey = sb.ToString();
        }

        /// <summary>
        /// Writes the structure.
        /// </summary>
        protected void WriteStructure()
        {
            _log.Debug("{structure}");
            JsonGenerator.WriteObjectFieldStart("structure");

            IMaintainableObject maint = Dataflow ?? (IMaintainableObject)CurrentDsdSuperObject.BuiltFrom;

            JsonGenerator.WriteStringField("name", Translator.GetTranslation(maint.Names));
            JsonGenerator.WriteStringField("description", Translator.GetTranslation(maint.Descriptions));

            WriteStructureDimensions();
            WriteAttributes();
            WriteAnnotations();

            _log.Debug("{/structure}");
            JsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Writes the attributes.
        /// </summary>
        protected abstract void WriteAttributes();

        /// <summary>
        /// Writes the dimensions.
        /// </summary>
        protected abstract void WriteDimensionsDataset();

        /// <summary>
        /// Writes the series.
        /// </summary>
        protected abstract void WriteDimensionsSeries();

        /// <summary>
        /// Writes the observations.
        /// </summary>
        protected abstract void WriteDimensionsObservation();

        /// <summary>
        /// Writes the structure.
        /// </summary>
        protected void WriteStructureDimensions()
        {
            _log.Debug("{dimensions}");
            JsonGenerator.WriteObjectFieldStart("dimensions");

            WriteDimensionsDataset();
            WriteDimensionsSeries();
            WriteDimensionsObservation();

            _log.Debug("{/dimensions}");
            JsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// Writes a component.
        /// </summary>
        /// <param name="component">The component.</param>
        /// <param name="position">The position.</param>
        protected void WriteComponent(IComponentSuperObject component, int position)
        {
            if (component == null)
            {
                throw new ArgumentNullException("component");
            }

            _log.Debug("{}");
            JsonGenerator.WriteStartObject();
            JsonGenerator.WriteStringField("id", component.Id);
            JsonGenerator.WriteStringField("name", Translator.GetTranslation(component.Concept.Names));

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
                    ICodelistSuperObject codelist = component.GetCodelist(true);

                    ICodeSuperObject code = (codelist != null) ? codelist.GetCodeByValue(currentCode) : null;

                    if (code != null)
                    {
                        id = code.Id;
                        name = Translator.GetTranslation(code.Names);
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

        private void WriteAnnotations()
        {
            JsonGenerator.WriteArrayFieldStart("annotations");

            if (Annotations != null)
            {
                foreach (IAnnotation annotation in Annotations)
                {
                    WriteAnnotation(annotation);
                }
            }

            JsonGenerator.WriteEndArray();
        }

        private void WriteAnnotation(IAnnotation annotation)
        {
            _log.Debug("{}");
            JsonGenerator.WriteStartObject();

            if (annotation.Id != null)
            {
                JsonGenerator.WriteStringField("id", annotation.Id);
            }

            if (annotation.Title != null)
            {
                JsonGenerator.WriteStringField("title", annotation.Title);
            }

            if (annotation.Type != null)
            {
                JsonGenerator.WriteStringField("type", annotation.Type);
            }

            if (annotation.Uri != null)
            {
                JsonGenerator.WriteStringField("uri", annotation.Uri.ToString());
            }

            if (annotation.Text.Count > 0)
            {
                IList<ITextTypeWrapper> text = annotation.Text;
                ITextTypeWrapper defaultLocale = TextTypeUtil.GetDefaultLocale(text);
                JsonGenerator.WriteStringField("text", defaultLocale.Value);
            }

            _log.Debug("{/}");
            JsonGenerator.WriteEndObject();
        }

        private void WriteJsonDataSet(IDatasetHeader datasetHeader)
        {
            _log.Debug("[dataSets]");
            JsonGenerator.WriteArrayFieldStart("dataSets");

            _log.Debug("{}");
            JsonGenerator.WriteStartObject();
            DatasetAction action = DatasetActionEnumType.Information;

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
    }
}