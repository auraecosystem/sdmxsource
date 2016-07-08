namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    using System.Collections.Generic;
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

            Annotations = new List<IAnnotation>();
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

            foreach (var annotationObject in annotations)
            {
                Annotations.Add(annotationObject);
            }

            WriteJsonDataSet(header);
        }

        /// <summary>
        /// Writes the key.
        /// </summary>
        /// <param name="key">The key.</param>
        protected override void WriteKey(IKeyable key)
        {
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
        /// Writes the json dataset.
        /// </summary>
        /// <param name="datasetHeader"></param>
        protected abstract void WriteJsonDataSet(IDatasetHeader datasetHeader);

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

        private void WriteAnnotations()
        {
            JsonGenerator.WriteArrayFieldStart("annotations");

            foreach (IAnnotation annotation in Annotations)
            {
                WriteAnnotation(annotation);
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
    }
}