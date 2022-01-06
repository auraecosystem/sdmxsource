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
    using SdmxObjects.Model.Data;
    using Translator;
    using Util.Objects;

    /// <summary>
    /// This class is responsible for writing SDMX-Csv v2.0 data messages.
    /// https://github.com/sdmx-twg/sdmx-csv/blob/master/data-message/docs/sdmx-csv-field-guide.md
    /// </summary>
    public class CsvV20DataWriterEngine : CsvDataWriterEngineBase
    {
        private readonly string _structureColumnId;
        private const string STRUCTURE_ID_COLUMN_ID = "STRUCTURE_ID";
        private const string STRUCTURE_COLUMN_VALUE = "DATAFLOW";
        private const string VALUE_COLUMN_ID = "OBS_VALUE";
        
        
        private readonly List<string> _requestedComponentIds;

        /// <summary>
        /// 
        /// </summary>
        public CsvV20DataWriterEngine(Stream outStream, ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, SdmxCsvOptions options, ITranslator translator)
        :base(outStream, superObjectRetrievalManager, options, translator)
        {
            this._structureColumnId = $"STRUCTURE{(options.MultipleValueDelimiter != null ? $"[{options.MultipleValueDelimiter}]" : "")}";
            this._requestedComponentIds = options.RequestedComponentIds ?? new List<string>();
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

            this.datasetBuffer = new string[index];
            this.seriesBuffer = new string[index];
            this.currentObsBuffer = new string[index];
            this.groupBuffer = new string[index];
            this.datasetBuffer[0] = STRUCTURE_COLUMN_VALUE;
            this.datasetBuffer[1] = UrnUtil.GetUrnPostfix(dataflow.AgencyId, dataflow.Id, dataflow.Version);
            
            this.csvWriter.NextRecord();
        }
        #endregion
    }
}
