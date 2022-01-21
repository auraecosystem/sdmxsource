using System;
using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.DataParser.Model;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.Csv
{
    using System.IO;
    using System.Linq;
    using Api.Manager.Retrieval;
    using Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using SdmxObjects.Model.Data;
    using Translator;
    using Util.Objects;
    using Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Attributes;

    /// <summary>
    /// This class is responsible for writing SDMX-Csv v2.0 data messages.
    /// https://github.com/sdmx-twg/sdmx-csv/blob/master/data-message/docs/sdmx-csv-field-guide.md
    /// </summary>
    public class CsvV20DataWriterEngine : CsvDataWriterEngineBase
    {
        private readonly ISdmxObjectRetrievalManager _objectRetrievalManager;
        private IMetadataStructureDefinitionObject _currentMsdObject;
        private readonly string _structureColumnId;
        private const string STRUCTURE_ID_COLUMN_ID = "STRUCTURE_ID";
        private const string STRUCTURE_COLUMN_VALUE = "DATAFLOW";
        private const string VALUE_COLUMN_ID = "OBS_VALUE";
        
        
        private readonly List<string> _requestedComponentIds;

        /// <summary>
        /// 
        /// </summary>
        public CsvV20DataWriterEngine(Stream outStream, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, SdmxCsvOptions options, ITranslator translator, ISdmxObjectRetrievalManager objectRetrievalManager)
        :base(outStream, superObjectRetrievalManager, options, translator)
        {
            this._structureColumnId = $"STRUCTURE{(options.MultipleValueDelimiter != null ? $"[{options.MultipleValueDelimiter}]" : "")}";
            this._requestedComponentIds = options.RequestedComponentIds ?? new List<string>();
            this._objectRetrievalManager = objectRetrievalManager;
        }

        /// <summary>
        /// Starts the dataset. Writes the header
        /// </summary>
        /// <param name="dataflow">
        /// The dataflow.
        /// </param>
        /// <param name="dataStructure">
        /// The data structure.
        /// </param>
        /// <param name="header">
        /// The header.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public override void StartDataset(IDataflowObject dataflow, IDataStructureObject dataStructure, IDatasetHeader header, params IAnnotation[] annotations)
        {
            this.CheckClosed();

            if (dataflow == null)
                throw new ArgumentNullException("dataflow");

            if (dataStructure == null)
                throw new ArgumentNullException("dataStructure");

            if (this.datasetStarted)
                throw new InvalidOperationException("Dataset has been already started");

            if (header != null && header.DataStructureReference != null)
            {
                this.dimensionAtObservation = header.DataStructureReference.DimensionAtObservation;
            }

            if (!ObjectUtil.ValidString(this.dimensionAtObservation))
            {
                this.dimensionAtObservation = DimensionObject.TimeDimensionFixedId;
            }

            this.currentDsdSuperObject = this.superObjectRetrievalManager.GetDataStructureSuperObject(dataStructure.AsReference.MaintainableReference);

            this.SetCurrentMsd(dataStructure);

            this.WriteCsvHeader(dataflow, dataStructure);
            this.datasetStarted = true;
        }

        /// <summary>
        /// Writes the observation.
        /// </summary>
        /// <param name="observationConceptId">
        /// The observation concept id.
        /// </param>
        /// <param name="obsConceptValue">
        /// The observation concept value.
        /// </param>
        /// <param name="obsValue">
        /// The observation value.
        /// </param>
        /// <param name="annotations">
        /// The annotations.
        /// </param>
        public override void WriteObservation(string observationConceptId, string obsConceptValue, string obsValue, params IAnnotation[] annotations)
        {
            this.CheckClosed();
            this.CheckDatasetStarted();
            this.FlushRow();

            this.currentPosition = DataPosition.Observation;
            this.currentObsBuffer = new string[this.currentObsBuffer.Length];

            //Time Dimension
            if (this._requestedComponentIds.Any(c => c.Equals(observationConceptId, StringComparison.CurrentCultureIgnoreCase)))
            {
                Column column;
                if (!this.columnMap.TryGetValue(this.GetDimId(observationConceptId), out column))
                    throw new InvalidOperationException("Invalid Dimension: " + observationConceptId);

                this.currentObsBuffer[column.Index] = NormalizeTimeFormat(column, obsConceptValue);
            }
            //Primary Measure
            if (this._requestedComponentIds.Any(c => c.Equals(VALUE_COLUMN_ID, StringComparison.CurrentCultureIgnoreCase)))
            {
                this.currentObsBuffer[this.obsevationValueIndex] = obsValue;
            }

            GenerateGroupBuffer(obsConceptValue);
            this.flushObsRequired = true;
        }

        #region Private methods

        /// <summary>
        /// Initialize the CSV header for SDMX-CSV v2.0
        /// </summary>
        /// <param name="dataflow"></param>
        /// <param name="dataStructure"></param>
        /// 
        protected override void WriteCsvHeader(IDataflowObject dataflow, IDataStructureObject dataStructure)
        {
            base.columnMap = new Dictionary<string, Column>();
            var index = 0;

            // STRUCTURE
            base.csvWriter.WriteField(this._structureColumnId);
            index++;

            // STRUCTURE ID
            this.csvWriter.WriteField(STRUCTURE_ID_COLUMN_ID);
            index++;

            // Requested Dimensions
            if (dataStructure?.DimensionList?.Dimensions != null)
            {
                foreach (var dim in dataStructure.DimensionList.Dimensions)
                {
                    if (this._requestedComponentIds.Any(r => r.Equals(dim.Id, StringComparison.CurrentCultureIgnoreCase)))
                    {
                        this.columnMap[this.GetDimId(dim.Id)] = new Column(dim.Id, index++, dim.TimeDimension);
                        this.csvWriter.WriteField(this.GetColumn(dim));
                    }
                }
            }

            // Requested Measures
            if (dataStructure?.PrimaryMeasure?.Id != null)
            {
                if (this._requestedComponentIds.Any(r => r.Equals(dataStructure.PrimaryMeasure.Id, StringComparison.CurrentCultureIgnoreCase)))
                {
                    this.csvWriter.WriteField(VALUE_COLUMN_ID);
                    this.obsevationValueIndex = index++;
                }
            }

            // Requested Attributes 
            if (dataStructure?.AttributeList?.Attributes != null)
            {
                foreach (var attr in dataStructure.AttributeList.Attributes)
                {
                    if (this._requestedComponentIds.Any(r => r.Equals(attr.Id, StringComparison.CurrentCultureIgnoreCase)))
                    {
                        this.columnMap[this.GetAttrId(attr.Id)] = new Column(attr.Id, index++);
                        this.csvWriter.WriteField(this.GetColumn(attr));
                    }
                }
            }

            // Requested metadata attributes 
            if (_currentMsdObject != null)
            {
                foreach (var reportStructure in _currentMsdObject.ReportStructures)
                {
                    foreach (var metadataAttribute in reportStructure.MetadataAttributes)
                    {
                        if (this._requestedComponentIds.Any(r => r.Equals(metadataAttribute.Id, StringComparison.CurrentCultureIgnoreCase)))
                        {
                            this.columnMap[this.GetAttrId(metadataAttribute.Id)] = new Column(metadataAttribute.Id, index++);
                            this.csvWriter.WriteField(this.GetColumn(metadataAttribute));
                        }
                    }
                }
            }

            this.datasetBuffer = new string[index];
            this.seriesBuffer = new string[index];
            this.currentObsBuffer = new string[index];
            this.groupBuffer = new string[index];
            this.datasetBuffer[0] = STRUCTURE_COLUMN_VALUE;
            this.datasetBuffer[1] = UrnUtil.GetUrnPostfix(dataflow.AgencyId, dataflow.Id, dataflow.Version);
            
            this.csvWriter.NextRecord();
        }


        private void SetCurrentMsd(IDataStructureObject dsd)
        {
            if (this._objectRetrievalManager == null)
            {
                return;
            }

            if (!dsd.Annotations.Any())
            {
                return;
            }

            var msdAnnotation = dsd.Annotations.FirstOrDefault(x => x.Type.Equals("Metadata", StringComparison.OrdinalIgnoreCase));

            if (msdAnnotation == null || string.IsNullOrEmpty(msdAnnotation.Title))
            {
                return;
            }

            var msd = _objectRetrievalManager.GetMaintainableObject<IMetadataStructureDefinitionObject>(new StructureReferenceImpl(msdAnnotation.Title));

            if (msd == null)
            {
                throw new SdmxNoResultsException(
                    "Can not read dataset, the data set references the MSD '" + msdAnnotation.Title + "' which could not be resolved");
            }

            this._currentMsdObject = msd;
        }

        #endregion
    }
}
