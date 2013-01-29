// --------------------------------------------------------------------------------------------------------------------
// <copyright file="GenericDataWriterEngine.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The generic stream data writer.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.SdmxDataParser.Engine
{
    using System;
    using System.Xml;

    using Estat.Sri.SdmxDataParser.Properties;
    using Estat.Sri.SdmxParseBase.Engine;
    using Estat.Sri.SdmxParseBase.Model;
    using Estat.Sri.SdmxXmlConstants;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;

    /// <summary>
    ///     The generic stream data writer.
    /// </summary>
    /// <example>
    ///     A sample in C# for <see cref="GenericDataWriterEngine" />
    ///     <code source="..\ReUsingExamples\DataWriting\ReUsingGenericWriter.cs" lang="cs" />
    /// </example>
    public class GenericDataWriterEngine : DataWriterEngineBase
    {
        #region Fields

        /// <summary>
        ///     The concept attribute
        /// </summary>
        private readonly AttributeNameTable _conceptAttribute;

        /// <summary>
        ///     The write observation method.
        /// </summary>
        private readonly Action<string> _writeObservationMethod;

        /// <summary>
        ///     This field holds a value that indicates whether the attribute element is open.
        /// </summary>
        private bool _startedAttributes;

        /// <summary>
        ///     This field holds a value that indicates whether the dataset element is open.
        /// </summary>
        private bool _startedDataSet;

        /// <summary>
        ///     This field holds a value that indicates whether a group element is open.
        /// </summary>
        private bool _startedGroup;

        /// <summary>
        ///     This field holds a value that indicates whether the *key element is open.
        /// </summary>
        private bool _startedKey;

        /// <summary>
        ///     This field holds a value that indicates whether a Observation element is open.
        /// </summary>
        private bool _startedObservation;

        /// <summary>
        ///     This field holds a value that indicates whether a series element is open.
        /// </summary>
        private bool _startedSeries;

        /// <summary>
        ///     This field holds the total number of groups written to <see cref="Writer.SdmxMLWriter" />
        /// </summary>
        private int _totalGroupsWritten;

        /// <summary>
        ///     This field holds the total number of observations written to <see cref="Writer.SdmxMLWriter" />
        /// </summary>
        private int _totalObservationsWritten;

        /// <summary>
        ///     This field holds the total number of series written to <see cref="Writer.SdmxMLWriter" />
        /// </summary>
        private int _totalSeriesWritten;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericDataWriterEngine"/> class.
        /// </summary>
        /// <param name="writer">
        /// The writer.
        /// </param>
        /// <param name="schema">
        /// The schema.
        /// </param>
        public GenericDataWriterEngine(XmlWriter writer, SdmxSchema schema)
            : base(writer, schema)
        {
            if (this.IsTwoPointOne)
            {
                this._conceptAttribute = AttributeNameTable.id;
                this._writeObservationMethod = this.WriteObservation21;
            }
            else
            {
                this._conceptAttribute = AttributeNameTable.concept;
                this._writeObservationMethod = this.WriteObservation20;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericDataWriterEngine"/> class.
        /// </summary>
        /// <param name="writer">
        /// The writer.
        /// </param>
        /// <param name="namespaces">
        /// The namespaces.
        /// </param>
        /// <param name="schema">
        /// The schema.
        /// </param>
        public GenericDataWriterEngine(XmlWriter writer, SdmxNamespaces namespaces, SdmxSchema schema)
            : base(writer, namespaces, schema)
        {
            if (this.IsTwoPointOne)
            {
                this._conceptAttribute = AttributeNameTable.id;
                this._writeObservationMethod = this.WriteObservation21;
            }
            else
            {
                this._conceptAttribute = AttributeNameTable.concept;
                this._writeObservationMethod = this.WriteObservation20;
            }
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the total groups written
        /// </summary>
        public int TotalGroupsWritten
        {
            get
            {
                return this._totalGroupsWritten;
            }
        }

        /// <summary>
        ///     Gets the total number of observation written
        /// </summary>
        public int TotalObservationsWritten
        {
            get
            {
                return this._totalObservationsWritten;
            }
        }

        /// <summary>
        ///     Gets the total Series Written.
        /// </summary>
        public int TotalSeriesWritten
        {
            get
            {
                return this._totalSeriesWritten;
            }
        }

        #endregion

        #region Properties

        /// <summary>
        ///   Gets the default namespace
        /// </summary>
        protected override NamespacePrefixPair DefaultNS
        {
            get
            {
                return this.Namespaces.Generic;
            }
        }

        /// <summary>
        ///     Gets DataFormatType.
        /// </summary>
        protected override BaseDataFormatEnumType DataFormatType
        {
            get
            {
                return BaseDataFormatEnumType.Generic;
            }
        }

        /// <summary>
        ///     Gets MessageElement.
        /// </summary>
        protected override string MessageElement
        {
            get
            {
                return NameTableCache.GetElementName(ElementNameTable.GenericData);
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     Close writer
        /// </summary>
        public override void Close()
        {
            this.EndKey();
            this.EndAttribute();
            this.EndGroup();
            this.EndObservation();
            this.EndSeries();
            this.EndDataSet();
            this.CloseMessageTag();
        }

        /// <summary>
        /// Start a group with <paramref name="groupId"/>
        /// </summary>
        /// <param name="groupId">
        /// The group id and the element name
        /// </param>
        public override void StartGroup(string groupId)
        {
            base.StartGroup(groupId);
            if (this._startedSeries)
            {
                throw new InvalidOperationException(Resources.ErrorStartGroupAfterStartSeries);
            }

            this.EndAttribute();
            this.EndKey();
            this.EndGroup();

            this.WriteStartElement(this.Namespaces.Generic, ElementNameTable.Group);
            string type = !string.IsNullOrEmpty(groupId) ? groupId : "Sibling";
            this.WriteAttributeString(AttributeNameTable.type, type);
            this._totalGroupsWritten++;
            this._startedGroup = true;
        }

        /// <summary>
        ///     Start a series
        /// </summary>
        public override void StartSeries()
        {
            base.StartSeries();
            this.EndAttribute();
            this.EndKey();
            this.EndGroup();
            this.EndObservation();
            this.EndSeries();

            // <generic:Series>
            this.WriteStartElement(this.Namespaces.Generic, ElementNameTable.Series);
            this._totalSeriesWritten++;
            this._startedSeries = true;
        }

        /// <summary>
        /// Write an <paramref name="attribute"/> and the <paramref name="attributeValue"/>
        /// </summary>
        /// <param name="attribute">
        /// The attribute concept id
        /// </param>
        /// <param name="attributeValue">
        /// The value
        /// </param>
        public override void WriteAttributeValue(string attribute, string attributeValue)
        {
            base.WriteAttributeValue(attribute, attributeValue);
            this.EndKey();
            this.StartAttribute();
            this.WriteConceptValue(attribute, attributeValue);
        }

        /// <summary>
        /// Write a group <paramref name="key"/> and the <paramref name="value"/>
        /// </summary>
        /// <param name="key">
        /// The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        /// The value
        /// </param>
        public override void WriteGroupKeyValue(string key, string value)
        {
            base.WriteGroupKeyValue(key, value);
            if (this._startedGroup)
            {
                this.StartKey(ElementNameTable.GroupKey);
                this.WriteConceptValue(key, value);
            }
            else
            {
                throw new InvalidOperationException(Resources.ErrorStartGroupNotCalledOrStartSeriesStarted);
            }
        }

        /// <summary>
        /// Write the <paramref name="obsIdValue"/> and the <paramref name="primaryMeasureValue"/>
        /// </summary>
        /// <param name="obsIdValue">
        /// The time period value or cross sectional concept
        /// </param>
        /// <param name="primaryMeasureValue">
        /// The primary measure value
        /// </param>
        public override void WriteObservation(string obsIdValue, string primaryMeasureValue)
        {
            if (obsIdValue == null)
            {
                throw new ArgumentNullException("obsIdValue");
            }

            base.WriteObservation(obsIdValue, primaryMeasureValue);

            this.EndAttribute();
            this.EndKey();
            this.EndObservation();

            this.WriteStartElement(this.Namespaces.Generic, ElementNameTable.Obs);
            string obsValue = string.IsNullOrEmpty(primaryMeasureValue) ? this.DefaultObs : primaryMeasureValue;
            this._writeObservationMethod(obsIdValue);

            if (!string.IsNullOrEmpty(obsValue))
            {
                // <generic:ObsValue value="3.14"/>
                this.WriteStartElement(this.Namespaces.Generic, ElementNameTable.ObsValue);
                this.WriteAttributeString(AttributeNameTable.value, obsValue);
                this.WriteEndElement();
            }

            this._startedObservation = true;
            this._totalObservationsWritten++;
        }

        /// <summary>
        /// Write a series <paramref name="key"/> and the <paramref name="value"/>
        /// </summary>
        /// <param name="key">
        /// The key. i.e. the dimension
        /// </param>
        /// <param name="value">
        /// The value
        /// </param>
        public override void WriteSeriesKeyValue(string key, string value)
        {
            base.WriteSeriesKeyValue(key, value);
            if (!this._startedSeries)
            {
                this.StartSeries();
            }

            this.StartKey(ElementNameTable.SeriesKey);
            this.WriteConceptValue(key, value);
        }

        #endregion

        #region Methods

        /// <summary>
        ///     Conditionally end DataSet element
        /// </summary>
        protected override void EndDataSet()
        {
            base.EndDataSet();
            if (this._startedDataSet)
            {
                this._startedDataSet = false;
            }
        }

        /// <summary>
        /// Conditionally start the DataSet if <see cref="_startedDataSet"/> is false
        /// </summary>
        /// <param name="header">
        /// The dataset header
        /// </param>
        protected override void WriteFormatDataSet(IDatasetHeader header)
        {
            if (this._startedDataSet)
            {
                return;
            }

            this.WriteStartElement(this.Namespaces.Message, ElementNameTable.DataSet);
            this.WriteDataSetHeader(header);

            if (this.TargetSchema.EnumType != SdmxSchemaEnumType.VersionTwoPointOne)
            {
                this.TryToWriteElement(this.Namespaces.Generic, ElementNameTable.KeyFamilyRef, this.KeyFamily.Id);
            }

            this._startedDataSet = true;
        }

        /// <summary>
        ///     End a <see cref="ElementNameTable.Attributes" /> is <see cref="_startedAttributes" /> is true
        /// </summary>
        private void EndAttribute()
        {
            if (!this._startedAttributes)
            {
                return;
            }

            this.WriteEndElement();
            this._startedAttributes = false;
        }

        /// <summary>
        ///     Conditionally end group element
        /// </summary>
        private void EndGroup()
        {
            if (this._startedGroup)
            {
                this.WriteEndElement();
                this._startedGroup = false;
            }
        }

        /// <summary>
        ///     End element if <see cref="_startedKey" /> is true
        /// </summary>
        private void EndKey()
        {
            if (!this._startedKey)
            {
                return;
            }

            this.WriteEndElement();
            this._startedKey = false;
        }

        /// <summary>
        ///     Conditionally end observation
        /// </summary>
        private void EndObservation()
        {
            if (this._startedObservation)
            {
                this.WriteEndElement();
                this._startedObservation = false;
            }
        }

        /// <summary>
        ///     Conditionally end series
        /// </summary>
        private void EndSeries()
        {
            if (this._startedSeries)
            {
                // in which case close it
                this.WriteEndElement();
                this._startedSeries = false;
            }
        }

        /// <summary>
        ///     Start a <see cref="ElementNameTable.Attributes" /> is <see cref="_startedAttributes" /> is false
        /// </summary>
        private void StartAttribute()
        {
            if (this._startedAttributes)
            {
                return;
            }

            // <generic:GroupKey>
            this.WriteStartElement(this.Namespaces.Generic, ElementNameTable.Attributes);
            this._startedAttributes = true;
        }

        /// <summary>
        /// Start a <see cref="ElementNameTable.SeriesKey"/> or a <see cref="ElementNameTable.GroupKey"/> is
        ///     <see cref="_startedKey"/>
        ///     is false
        /// </summary>
        /// <param name="keyTag">
        /// The  a <see cref="ElementNameTable.SeriesKey"/> or a <see cref="ElementNameTable.GroupKey"/>
        /// </param>
        private void StartKey(ElementNameTable keyTag)
        {
            if (this._startedKey)
            {
                return;
            }

            // <generic:GroupKey>
            this.WriteStartElement(this.Namespaces.Generic, keyTag);
            this._startedKey = true;
        }

        /// <summary>
        /// Write <see cref="ElementNameTable.Value"/> with <paramref name="concept"/> and <paramref name="value"/>
        /// </summary>
        /// <param name="concept">
        /// The concept id
        /// </param>
        /// <param name="value">
        /// The value
        /// </param>
        private void WriteConceptValue(string concept, string value)
        {
            this.WriteStartElement(this.Namespaces.Generic, ElementNameTable.Value);

            this.WriteAttributeString(this._conceptAttribute, concept);
            this.WriteAttributeString(AttributeNameTable.value, value);

            this.WriteEndElement();
        }

        /// <summary>
        /// Write the SDMX 2.0 part of the observation .
        /// </summary>
        /// <param name="obsConcept">
        /// The observation concept.
        /// </param>
        private void WriteObservation20(string obsConcept)
        {
            if (!this._startedSeries)
            {
                throw new InvalidOperationException(Resources.ErrorStartSeriesNotCalled);
            }

            // <generic:Time>2000-01</generic:Time>
            this.WriteElement(this.Namespaces.Generic, ElementNameTable.Time, obsConcept);
        }

        /// <summary>
        /// Write the SDMX 2.1 part of the observation .
        /// </summary>
        /// <param name="obsConcept">
        /// The observation concept.
        /// </param>
        private void WriteObservation21(string obsConcept)
        {
            this.WriteStartElement(this.Namespaces.Generic, ElementNameTable.ObsDimension);
            if (this.IsCrossSectional)
            {
                this.WriteAttributeString(AttributeNameTable.id, this.DimensionAtObservation);
            }

            this.WriteAttributeString(AttributeNameTable.value, obsConcept);
            this.WriteEndElement();
        }

        #endregion
    }
}