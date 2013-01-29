// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CompactDataWriterEngine.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   This class is responsible for writing Compact SDMX-ML data messages
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.SdmxDataParser.Engine
{
    using System;
    using System.Globalization;
    using System.Xml;

    using Estat.Sri.SdmxDataParser.Properties;
    using Estat.Sri.SdmxParseBase.Engine;
    using Estat.Sri.SdmxParseBase.Model;
    using Estat.Sri.SdmxXmlConstants;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Util.Objects;

    /// <summary>
    ///     This class is responsible for writing Compact SDMX-ML data messages
    /// </summary>
    /// <example>
    ///     A sample in C# for <see cref="CompactDataWriterEngine" />
    ///     <code source="..\ReUsingExamples\DataWriting\ReUsingCompactWriter.cs" lang="cs" />
    /// </example>
    public class CompactDataWriterEngine : DataWriterEngineBase
    {
        #region Fields

        /// <summary>
        ///     The namespace used in <c>DataSet</c>, <c>Series</c> and <c>Obs</c> elements. It depends on
        ///     <see
        ///         cref="Writer.TargetSchema" />
        /// </summary>
        private NamespacePrefixPair _compactNs;

        /// <summary>
        ///     This field holds a value that indicates whether the dataset element is open.
        /// </summary>
        private bool _startedDataSet;

        /// <summary>
        ///     This field holds a value that indicates whether a group element is open.
        /// </summary>
        private bool _startedGroup;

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

        /// <summary>
        /// The observation concept. It is affected by SDMX version and the <see cref="DataWriterEngineBase.IsCrossSectional"/>
        /// </summary>
        private string _obsConcept;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CompactDataWriterEngine"/> class.
        /// </summary>
        /// <param name="writer">
        /// The writer.
        /// </param>
        /// <param name="schema">
        /// The schema.
        /// </param>
        public CompactDataWriterEngine(XmlWriter writer, SdmxSchema schema)
            : base(writer, schema)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CompactDataWriterEngine"/> class.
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
        public CompactDataWriterEngine(XmlWriter writer, SdmxNamespaces namespaces, SdmxSchema schema)
            : base(writer, namespaces, schema)
        {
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
        ///     Gets the data format namespace Suffix e.g. compact
        /// </summary>
        protected override BaseDataFormatEnumType DataFormatType
        {
            get
            {
                return BaseDataFormatEnumType.Compact;
            }
        }

        /// <summary>
        ///     Gets the Message element tag
        /// </summary>
        protected override string MessageElement
        {
            get
            {
                return NameTableCache.GetElementName(ElementNameTable.CompactData);
            }
        }

        /// <summary>
        ///   Gets the default namespace
        /// </summary>
        protected override NamespacePrefixPair DefaultNS
        {
            get
            {
                return this.Namespaces.DataSetStructureSpecific;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     Close writer
        /// </summary>
        public override void Close()
        {
            this.EndGroup();
            this.EndObservation();
            this.EndSeries();
            this.EndDataSet();
            this.CloseMessageTag();
        }

        /// <summary>
        /// Starts a dataset with the data conforming to the DSD
        /// </summary>
        /// <param name="dsd">
        /// The <see cref="IDataStructureObject"/> for which the dataset will be created
        /// </param>
        /// <param name="header">
        /// The <see cref="IHeader"/> of the dataset
        /// </param>
        /// <exception cref="System.ArgumentNullException">
        /// if the <paramref name="dsd"/> is null
        /// </exception>
        public override void StartDataset(IDataStructureObject dsd, IDatasetHeader header)
        {
            base.StartDataset(dsd, header);
            this._compactNs = this.TargetSchema.EnumType != SdmxSchemaEnumType.VersionTwoPointOne
                                  ? this.Namespaces.DataSetStructureSpecific
                                  : NamespacePrefixPair.Empty;
            this._obsConcept = this.IsTwoPointOne
                                   ? this.DimensionAtObservation
                                   : ConceptRefUtil.GetConceptId(this.KeyFamily.TimeDimension.ConceptRef);
        }

        /// <summary>
        /// Start a group with <paramref name="groupId"/>
        /// </summary>
        /// <param name="groupId">
        /// The group id and the element name
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// Cannot call a StartGroup after StartSeries
        /// </exception>
        public override void StartGroup(string groupId)
        {
            base.StartGroup(groupId);
            if (this._startedSeries)
            {
                throw new InvalidOperationException(Resources.ErrorStartGroupAfterStartSeries);
            }

            this.EndGroup();

            // TODO check java for namespace in 2.0 and 2.1
            if (this.TargetSchema.EnumType == SdmxSchemaEnumType.VersionTwoPointOne)
            {
                this.WriteStartElement(ElementNameTable.Group);
                string format = string.Format(
                    CultureInfo.InvariantCulture, "{0}:{1}", this.Namespaces.DataSetStructureSpecific.NS, groupId);
                this.WriteAttributeString(this.Namespaces.Xsi, AttributeNameTable.type, format);
            }
            else
            {
                this.WriteStartElement(this.Namespaces.DataSetStructureSpecific, groupId);
            }

            this._startedGroup = true;
            this._totalGroupsWritten++;
        }

        /// <summary>
        ///     Start a series
        /// </summary>
        public override void StartSeries()
        {
            base.StartSeries();
            this.EndGroup();

            // check if there is an already open series element
            this.EndSeries();

            // write the series element
            this.WriteStartElement(this._compactNs, ElementNameTable.Series);

            this._startedSeries = true;
            this._totalSeriesWritten++;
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
            this.WriteAttributeString(attribute, attributeValue);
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
                this.WriteAttributeString(key, value);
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
        /// The time period value
        /// </param>
        /// <param name="primaryMeasureValue">
        /// The primary measure value
        /// </param>
        public override void WriteObservation(string obsIdValue, string primaryMeasureValue)
        {
            base.WriteObservation(obsIdValue, primaryMeasureValue);
            if (!this._startedSeries && this.TargetSchema.EnumType != SdmxSchemaEnumType.VersionTwoPointOne)
            {
                throw new InvalidOperationException(Resources.ErrorStartSeriesNotCalled);
            }

            this.EndObservation();

            this.WriteStartElement(this._compactNs, ElementNameTable.Obs);
            this.WriteAttributeString(this._obsConcept, obsIdValue);
            string obsValue = string.IsNullOrEmpty(primaryMeasureValue) ? this.DefaultObs : primaryMeasureValue;
            this.TryWriteAttribute(this.KeyFamily.PrimaryMeasure.Id, obsValue);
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

            this.WriteAttributeString(key, value);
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

            NamespacePrefixPair dataSetNS = this.TargetSchema.EnumType != SdmxSchemaEnumType.VersionTwoPointOne
                                                ? this.Namespaces.DataSetStructureSpecific
                                                : this.Namespaces.Message;
            this.WriteStartElement(dataSetNS, ElementNameTable.DataSet);
            this.WriteDataSetHeader(header);
            this._startedDataSet = true;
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
            this.EndObservation();

            if (this._startedSeries)
            {
                // in which case close it
                this.WriteEndElement();
                this._startedSeries = false;
            }
        }

        #endregion
    }
}