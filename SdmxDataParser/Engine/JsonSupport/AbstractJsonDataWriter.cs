namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport
{
    using System.Collections.Generic;
    using System.Globalization;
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

    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractJsonDataWriter : DatasetInfoDataWriterEngine
    {
        private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        protected string CurrentKey;
        protected string PrevKey;
        protected JsonGenerator JsonGenerator;
        protected IHeader Header;
        protected bool HeaderWritten = false;
        protected IList<IAnnotation> Annotations = new List<IAnnotation>();
        private readonly IList<CultureInfo> _languages;
        private CultureInfo _selectedLanguage;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonGenerator"></param>
        /// <param name="superObjectRetrievalManager"></param>
        /// <param name="languages"></param>
        protected AbstractJsonDataWriter(JsonGenerator jsonGenerator, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, IList<CultureInfo> languages) 
            : base(superObjectRetrievalManager)
        {
            JsonGenerator = jsonGenerator;

            _languages = languages;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataflow"></param>
        /// <param name="dsd"></param>
        /// <param name="header"></param>
        /// <param name="annotations"></param>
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
        /// 
        /// </summary>
        /// <param name="key"></param>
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

        /// <summary>
        /// 
        /// </summary>
        protected void WriteStructure()
        {
            _log.Debug("{structure}");
            JsonGenerator.WriteObjectFieldStart("structure");
            IMaintainableObject maint = Flow;
            if (maint == null)
            {
                maint = CurrentDsdSuperObject.BuiltFrom;
            }
            //JsonGenerator.WriteStringField("uri", serviceRetrievalManager.getStructureOrServiceURL(maint).getUrl().toString()); //commented in original java code
            JsonGenerator.WriteStringField("name", GetTranslatedValue(maint.Names));
            JsonGenerator.WriteStringField("description", maint.Description);

            WriteStructureDimensions();
            WriteAttributes();
            WriteAnnotations();

            _log.Debug("{/structure}");
            JsonGenerator.WriteEndObject();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="datasetHeader"></param>
        protected abstract void WriteJsonDataSet(IDatasetHeader datasetHeader);

        /// <summary>
        /// 
        /// </summary>
        protected abstract void WriteAttributes();

        /// <summary>
        /// 
        /// </summary>
        protected abstract void WriteDimensionsDataset();

        /// <summary>
        /// 
        /// </summary>
        protected abstract void WriteDimensionsSeries();

        /// <summary>
        /// 
        /// </summary>
        protected abstract void WriteDimensionsObservation();

        /**
        * Writing the JSON section:
        * (root) --> structure --> dimensions
        */

        /// <summary>
        /// 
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
        /// 
        /// </summary>
        /// <param name="component"></param>
        /// <param name="position"></param>
        protected void WriteComponent(IComponentSuperObject component, int position)
        {
            _log.Debug("{}");
            JsonGenerator.WriteStartObject(); // Start component
            JsonGenerator.WriteStringField("id", component.Id);
            JsonGenerator.WriteStringField("name", GetTranslatedValue(component.Concept));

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
                    ICodelistSuperObject codelist = component.GetCodelist(true);

                    ICodeSuperObject code = (codelist != null) ? codelist.GetCodeByValue(currentCode) : null;

                    if (code != null)
                    {
                        id = code.Id;
                        name = GetTranslatedValue(code);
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

        public string GetTranslatedValue(INameableSuperObject nameableSuperObject)
        {
            return nameableSuperObject == null ? string.Empty : GetTranslatedValue(nameableSuperObject.Names);
        }

        public string GetTranslatedValue(IList<ITextTypeWrapper> nameList)
        {
            return nameList == null ? string.Empty : GetTranslatedValue(nameList.ToDictionary(x => CultureInfo.CreateSpecificCulture(x.Locale), y => y.Value));
        }

        public string GetTranslatedValue(IDictionary<CultureInfo, string> names)
        {
            if (names == null || !names.Any())
            {
                return string.Empty;
            }

            if (_selectedLanguage == null)
            {
                _selectedLanguage = GetSelectedLanguage(names.Keys);
            }

            var cultureInfo = names.Keys.FirstOrDefault(x => x.TwoLetterISOLanguageName == _selectedLanguage.TwoLetterISOLanguageName) ??
                names.Keys.FirstOrDefault(x => x.TwoLetterISOLanguageName == _languages.Last().TwoLetterISOLanguageName);

            return cultureInfo != null ? names[cultureInfo] : string.Empty;
        }

        private CultureInfo GetSelectedLanguage(ICollection<CultureInfo> availableLanguages)
        {
            foreach (var language in _languages)
            {
                var selectedLanguage = availableLanguages.FirstOrDefault(x => x.TwoLetterISOLanguageName.Equals(language.TwoLetterISOLanguageName));

                if (selectedLanguage != null)
                {
                    return selectedLanguage;
                }
            }

            return _languages.Last();
        }
    }
}