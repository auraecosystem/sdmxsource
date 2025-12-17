// -----------------------------------------------------------------------
// <copyright file="JsovV20DataWriterEngineAlt.cs" company="EUROSTAT">
//   Date Created : 2025-01-17
//   Copyright (c) 2012, 2025 by the European Union.
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxDataParser.
// 
//     SdmxDataParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxDataParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxDataParser.  If not, see <http://www.gnu.org/licenses/>.
// 
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using log4net;
using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Engine;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport;

/// <summary>
/// SDMX-JSON 2.0.0 data writer implementation
/// It support OECD extensions for metadata attributes at group level
/// Limitations:
/// 1. Groups and dataset attributes must be be written before series/observations
/// 
/// It uses intenally 
/// 1. short lived, position specific <see cref="IKeyBuilder"/> to build the keys, data annotations and component value arrays in the correct order
/// 2. <see cref="SpecificDataSetStateIndex"/> to store the indexes of the components and their value
/// 3. <seea cref="DatasetStructureIndex"/> to store the datasets and the structures 
/// 4. Position specific <see cref="IJsonWriter"/> for writing JSON and maintaining the internal state of each position 
/// 5. <see cref="StructureSectionSectionWriter"/> for writing the section
/// 6. <see cref="DocumentHeaderMetaWriter"/> for writing the header
/// </summary>
public class JsovV20DataWriterEngineAlt : IDataWriterEngine
{
    private enum JsonDataPosition 
    {
        Dataset,
        DimensionGroupAttributes,
        Series,
        Observation,
        FlatObservation,
        Structures,
        Errors

    }
    private static readonly ILog _log = LogManager.GetLogger(typeof(JsovV20DataWriterEngineAlt));
    private readonly bool _useHierarchicalCodelists;

    /// <summary>
    /// A value indicating if the instance was already disposed
    /// </summary>
    private bool _disposed;
    /// <summary>
    /// The _json generator.
    /// </summary>
    private readonly JsonGenerator _jsonGenerator;

    private JsonDataPosition _dataPosition;

    private readonly ISdmxSuperObjectRetrievalManager _superObjectRetrievalManager;
    private readonly ISdmxObjectRetrievalManager _objectRetrievalManager;
    private IHeader _header;
    private bool _isFlat;
    private string _dimensionAtObservation;

    private Dictionary<string,Dictionary<string,HclSupport.HclCode>> _hclDictionary;
    
    private SpecificDataSetStateIndex _specificDataSetStateIndex;

    // flags to monitor the state
    private IKeyBuilder _datasetKeyBuilder;
    private DatasetStructureIndex _datasetStructureIndex;

    private readonly DatasetJsonWriter _datasetWriter;
    // dataset.dimensionGroupAttributes
    private IKeyBuilder _groupKeyBuilder;
    private readonly DimensionGroupJsonWriter _dimensionGroupWriter;
    // dataset.series
    private readonly SeriesJsonWriter _seriesWriter;
    private IKeyBuilder _seriesKeyBuilder;

    // dataset.observations
    private IKeyBuilder _obsKeyBuilder;
    private readonly ObsJsonWriter _obsWriter;
    private readonly DocumentHeaderMetaWriter _headerWriter;
    private IFooterMessage[] _footers;

    /// <summary>
    /// Initializes a new instance of <see cref="JsovV20DataWriterEngineAlt"/>
    /// </summary>
    /// <param name="outStream"></param>
    /// <param name="superObjectRetrievalManager"></param>
    /// <param name="objectRetrievalManager"></param>
    /// <param name="translator"></param>
    /// <param name="useHierarchicalCodelists"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public JsovV20DataWriterEngineAlt(
        Stream outStream, 
        ISdmxSuperObjectRetrievalManager superObjectRetrievalManager, 
        ISdmxObjectRetrievalManager objectRetrievalManager, 
        ITranslator translator,
        bool useHierarchicalCodelists
    )
    {
        if (outStream == null)
        {
            throw new ArgumentNullException(nameof(outStream));
        }

        if (superObjectRetrievalManager == null)
        {
            throw new ArgumentNullException(nameof(superObjectRetrievalManager));
        }

        if (translator == null)
        {
            throw new ArgumentNullException(nameof(translator));
        }

        this._jsonGenerator = new JsonGenerator(new StreamWriter(outStream, new UTF8Encoding(false)));
        _jsonGenerator.Formatting = Newtonsoft.Json.Formatting.Indented;
        this._seriesWriter = new SeriesJsonWriter(_jsonGenerator);
        this._obsWriter = new ObsJsonWriter(_jsonGenerator);
        this._dimensionGroupWriter = new DimensionGroupJsonWriter(_jsonGenerator);
        this._datasetWriter = new DatasetJsonWriter(_jsonGenerator);
        this._superObjectRetrievalManager = superObjectRetrievalManager;
        this._objectRetrievalManager = objectRetrievalManager;
        _headerWriter = new DocumentHeaderMetaWriter(_jsonGenerator, translator);
        this.Translator = translator;
        _useHierarchicalCodelists = useHierarchicalCodelists;
        _datasetStructureIndex = new DatasetStructureIndex(this._superObjectRetrievalManager, objectRetrievalManager);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        this.Dispose(true);
    }

    /// <inheritdoc />
    public void WriteHeader(IHeader header)
    {
        this._header = header;
    }

    /// <inheritdoc />
    public void Close(params IFooterMessage[] footer)
    {
        _footers = footer;
        // TODO write error
        this.Dispose();
    }

    /// <inheritdoc />
    public void StartDataset(IDataflowObject dataflow, IDataStructureObject dsd, IDatasetHeader header, params IAnnotation[] annotations)
    {
        if (_datasetStructureIndex.CurrentDataSetIndex == -1)
        {
            _jsonGenerator.WriteStartObject();
            _headerWriter.WriteDocumentHeader(_header);
        }
        else 
        {
            FlushAtPosition(JsonDataPosition.Dataset);
        }

        _dataPosition = JsonDataPosition.Dataset;
        var dimensionAtObservation = GetDimensionAtObservation(dsd, header);
        
        this._isFlat = dimensionAtObservation == DatasetStructureReference.AllDimensions;
        this._dimensionAtObservation = _isFlat
                        ? Util.Sdmx.DimensionAtObservationHelper.BuildEffectiveDimensionAtObservation(dimensionAtObservation, dsd, dsd.TimeDimension!=null)
                        : dimensionAtObservation;
         
        _datasetWriter.Start();
        _datasetWriter.SetAction(header.Action);
        _datasetWriter.SetContext(dsd.AsReference);
        this._specificDataSetStateIndex =_datasetStructureIndex.StartNewDataset(dataflow, dsd,  this._dimensionAtObservation, this._isFlat);
        
        this.BindHierarchicalCodelists(dataflow, dsd);
        var dataflowAndDatasetAnnotations = dsd.Annotations.Union(dataflow?.Annotations ?? []).Union(annotations ?? []).ToArray();
        _datasetKeyBuilder = new DatasetAttributeKeyBuilder(_specificDataSetStateIndex, _datasetStructureIndex)
            .WithDataflow(dataflow)
            .WithDataStructure(dsd)
            .WithAnnotations(dataflowAndDatasetAnnotations);

        this.Dataflow = dataflow;
        this.DataStructureDefinition = dsd;
    }

    private IDataStructureObject DataStructureDefinition { get; set; }

    private IDataflowObject Dataflow { get; set; }

    /// <inheritdoc />
    public void StartGroup(string groupId, params IAnnotation[] annotations)
    {
        FlushAtPosition(JsonDataPosition.DimensionGroupAttributes);
        _groupKeyBuilder = GroupKeyBuilder.NewBuilder(_specificDataSetStateIndex, groupId).WithDataflow(Dataflow).WithAnnotations(annotations).WithDataStructure(DataStructureDefinition);
        _dataPosition = JsonDataPosition.DimensionGroupAttributes;
        _dimensionGroupWriter.Start();
    }

    private void CloseGroup()
    {
        FlushGroup();
        _dimensionGroupWriter.Close();
    }

    /// <inheritdoc />
    public void StartSeries(params IAnnotation[] annotations)
    {
        FlushAtPosition(_isFlat ? JsonDataPosition.FlatObservation : JsonDataPosition.Series);
        
        _seriesKeyBuilder = SeriesKeyBuilder.NewBuilder(_specificDataSetStateIndex, _dimensionAtObservation, _isFlat).WithDataflow(Dataflow).WithAnnotations(annotations).WithDataStructure(DataStructureDefinition);
        if (_isFlat)
        {
            StartObservationObject();
        }
        else
        {
            StartSeriesJsonObject();
        }
    }

    private void StartObservationObject()
    {
        _obsWriter.Start();
        _dataPosition = JsonDataPosition.FlatObservation;
    }

    private void StartSeriesJsonObject()
    {
        _seriesWriter.Start();
        _dataPosition = JsonDataPosition.Series;
    }

    private void FlushSeries()
    {
        if (this._seriesKeyBuilder == null)
        {
            return;
        }
        
        if (!_isFlat)
        {
            JsonKeyEntry jsonKeyEntry = _seriesKeyBuilder.Build();
            _seriesKeyBuilder = null;
            _seriesWriter.WriteSubSection(jsonKeyEntry);
        }

    }

    private void CloseSeries()
    {
        FlushSeries();
        _seriesWriter.Close();
    }


    private void FlushAtPosition(JsonDataPosition dataPosition)
    {
        CheckClosed();
        switch (dataPosition)
        {
            case JsonDataPosition.Dataset:
                CloseObservation();
                CloseSeries();
                CloseGroup();
                FlushDatasetAttributes();
                FlushDataset();
                break;
            case JsonDataPosition.Series:
                FlushDatasetAttributes();
                CloseGroup();
                CloseObservation();
                FlushSeries();
                _seriesWriter.CloseSubSection();
                _obsWriter.Restart();
                break;
            case JsonDataPosition.DimensionGroupAttributes:
                FlushDatasetAttributes();
                FlushGroup();
                break;
            case JsonDataPosition.Observation:
            case JsonDataPosition.FlatObservation:
                FlushDatasetAttributes();
                CloseGroup();
                FlushSeries();
                FlushObservation();
                break;
            default:
                throw new ArgumentOutOfRangeException($"${_dataPosition} not supported");
        }
    }

    private void FlushGroup()
    {
        if (_groupKeyBuilder == null)
        {
            return;
        }
        var jsonKeyEntry = _groupKeyBuilder.Build();
        _groupKeyBuilder = null;
        if (jsonKeyEntry.Attributes.Length == 0 && jsonKeyEntry.Annotations.Length == 0)
        {
            return;
        }
        _dimensionGroupWriter.WriteSubSection(jsonKeyEntry);
    }

    private void CloseObservation()
    {
        FlushObservation();
        _obsWriter.Close();
    }

    private void FlushObservation()
    {
        if (_obsKeyBuilder == null)
        {
            return;
        }
        
        var jsonKeyEntry = _obsKeyBuilder.Build();
        _obsKeyBuilder = null;
        _obsWriter.WriteSubSection(jsonKeyEntry);
        _obsWriter.CloseSubSection();
    }
    /// <inheritdoc />
    public void WriteAttributeValue(string id, string valueRen)
    {
        _specificDataSetStateIndex.StoreComponentValue(id, valueRen, false);
        switch (_dataPosition)
        {
            case JsonDataPosition.Dataset:
                _specificDataSetStateIndex.AddAttributePosition(AttributeAttachmentLevel.DataSet, id);
                _datasetKeyBuilder?.WithAttributeValue(new KeyValueImpl(valueRen, id));

                break;
            case JsonDataPosition.DimensionGroupAttributes:
                _specificDataSetStateIndex.AddAttributePosition(AttributeAttachmentLevel.Group, id);
                _groupKeyBuilder?.WithAttributeValue(new KeyValueImpl(valueRen, id));
                break;
            case JsonDataPosition.Series:
                _specificDataSetStateIndex.AddAttributePosition(AttributeAttachmentLevel.Null, id);
                _seriesKeyBuilder?.WithAttributeValue(new KeyValueImpl(valueRen, id));
                break;
            case JsonDataPosition.FlatObservation:
                _specificDataSetStateIndex.AddAttributePosition(AttributeAttachmentLevel.Null, id);
                _seriesKeyBuilder?.WithAttributeValue(new KeyValueImpl(valueRen, id));
                break;
            case JsonDataPosition.Observation:
                _specificDataSetStateIndex.AddAttributePosition(AttributeAttachmentLevel.Observation, id);
                _obsKeyBuilder?.WithAttributeValue(new KeyValueImpl(valueRen, id));
                break;
            default:
                throw new ArgumentOutOfRangeException($"${_dataPosition} not supported");
        }
    }

    /// <inheritdoc />
    public void WriteGroupKeyValue(string id, string valueRen)
    {
        _dimensionGroupWriter.EnsureHasStarted();
        _specificDataSetStateIndex.StoreComponentValue(id, valueRen, true);
        _groupKeyBuilder.WithKeyValue(new KeyValueImpl(valueRen, id));
    }

    /// <inheritdoc />
    public void WriteObservation(string obsConceptValue, string obsValue, params IAnnotation[] annotations)
    {
        if (!DataStructureDefinition.IsCompatible(SdmxSchema.GetFromEnum(SdmxSchemaEnumType.Json)))
        {
            throw new SdmxSemmanticException("Cannot use SDMX v2.x method with SDMX 3.0.0 only DSD");
        }
        WriteObservation(obsConceptValue, annotations);
        WriteMeasureValue(PrimaryMeasure.FixedId, obsValue);
    }

    /// <inheritdoc />
    public void WriteObservation(string observationConceptId, string obsConceptValue, string obsValue, params IAnnotation[] annotations)
    {
        if (!DataStructureDefinition.IsCompatible(SdmxSchema.GetFromEnum(SdmxSchemaEnumType.Json)))
        {
            throw new SdmxSemmanticException("Cannot use SDMX v2.x method with SDMX 3.0.0 only DSD");
        }

        if (!string.Equals(observationConceptId, _dimensionAtObservation))
        {
            throw new SdmxException($"Provided ${observationConceptId} does not match ${_dimensionAtObservation}");
        }
        WriteObservation(obsConceptValue, annotations);
        WriteMeasureValue(PrimaryMeasure.FixedId, obsValue);
    }

    /// <inheritdoc />
    public void WriteComplexAttributeValue(IKeyValue keyValue)
    {
        // Value is not stored in _specificDataSetStateIndex but written directly
        _specificDataSetStateIndex.StoreComponentOnly(keyValue);
        switch (_dataPosition)
        {
            case JsonDataPosition.Dataset:
                _specificDataSetStateIndex.AddAttributePosition(AttributeAttachmentLevel.DataSet, keyValue.Concept);
                _datasetKeyBuilder.WithAttributeValue(keyValue);
                break;
            case JsonDataPosition.DimensionGroupAttributes:
                _specificDataSetStateIndex.AddAttributePosition(AttributeAttachmentLevel.Group, keyValue.Concept);
                _groupKeyBuilder?.WithAttributeValue(keyValue);
                break;
            case JsonDataPosition.Series:
            case JsonDataPosition.FlatObservation:
                _specificDataSetStateIndex.AddAttributePosition(AttributeAttachmentLevel.Null, keyValue.Concept);
                _seriesKeyBuilder?.WithAttributeValue(keyValue);
                break;
            case JsonDataPosition.Observation:
                _specificDataSetStateIndex.AddAttributePosition(AttributeAttachmentLevel.Observation, keyValue.Concept);
                _obsKeyBuilder?.WithAttributeValue(keyValue);
                break;
            default:
                throw new ArgumentOutOfRangeException($"${_dataPosition} not supported");
        }
    }

    /// <inheritdoc />
    public void WriteComplexMeasureValue(IKeyValue keyValue)
    {
        _obsWriter.EnsureHasStarted();
        _obsKeyBuilder.WithMeasureValue(keyValue);
        _specificDataSetStateIndex.StoreComponentOnly(keyValue);
    }

    /// <inheritdoc />
    public void WriteMeasureValue(string id, string value)
    {
        _obsWriter.EnsureHasStarted();
        _obsKeyBuilder.WithMeasureValue(new KeyValueImpl(value, id));
    }

    /// <inheritdoc />
    public void WriteObservation(string obsConceptValue, params IAnnotation[] annotations)
    {
        FlushAtPosition(JsonDataPosition.Observation);
        _dataPosition = JsonDataPosition.Observation;
        _obsKeyBuilder = new ObsBuilder(_specificDataSetStateIndex)
            .WithDataStructure(DataStructureDefinition)
            .WithDataflow(Dataflow)
            .WithAnnotations(annotations);
        _specificDataSetStateIndex.StoreComponentValue(_dimensionAtObservation, obsConceptValue, true);
        if (!_isFlat)
        {
            _obsKeyBuilder.WithKeyValue(new KeyValueImpl(obsConceptValue, _dimensionAtObservation));
            _obsWriter.Start();
        }
        else
        {
            _seriesKeyBuilder.WithKeyValue(new KeyValueImpl(obsConceptValue, _dimensionAtObservation));
            _obsWriter.WriteSubSection(_seriesKeyBuilder.Build());
        }
    }

    /// <inheritdoc />
    public void WriteObservation(DateTime obsTime, string obsValue, TimeFormat sdmxSwTimeFormat, params IAnnotation[] annotations)
    {
        WriteObservation(DateUtil.FormatDate(obsTime, sdmxSwTimeFormat), obsValue, annotations);
    }

    /// <inheritdoc />
    public void WriteSeriesKeyValue(string id, string valueRen)
    {
        if (_seriesKeyBuilder == null)
        {
            StartSeries();
        }
        _seriesKeyBuilder.WithKeyValue(new KeyValueImpl(valueRen, id));
        _specificDataSetStateIndex.StoreComponentValue(id, valueRen, true);
    }

    /// <summary>
    /// Releases unmanaged and - optionally - managed resources.
    /// </summary>
    /// <param name="disposable">
    /// <c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.
    /// </param>
    protected virtual void Dispose(bool disposable)
    {
        if (this._disposed)
        {
            return;
        }

        if (disposable)
        {
            if (_jsonGenerator != null && _datasetStructureIndex.CurrentDataSetIndex >=0 )
            {
                CloseDataSetArray();
                StructureSectionSectionWriter structureSectionWriter = new StructureSectionSectionWriter(_jsonGenerator, _datasetStructureIndex, Translator, _hclDictionary, _useHierarchicalCodelists);
                structureSectionWriter.WriteStructures();
                _jsonGenerator.WriteEndObject(); // close data
                IList<IFooterMessage> errors = structureSectionWriter.Errors;
                if (ObjectUtil.ValidArray(this._footers)) 
                { 
                   errors = errors.Union(_footers).ToArray();
                }
                ErrorWriter errorWriter = new ErrorWriter(errors, _jsonGenerator, Translator);
                errorWriter.WriteErrors();
            }

            this._jsonGenerator?.Close();
        }

        this._disposed = true;
    }


    private static string GetDimensionAtObservation(IDataStructureObject dsd, IDatasetHeader header)
    {
        if (header?.DataStructureReference != null)
        {
            var dimensionAtObservation = header.DataStructureReference.DimensionAtObservation;
            if (ObjectUtil.ValidString(dimensionAtObservation))
            {
                return dimensionAtObservation;
            }
        }

        return dsd.TimeDimension != null ? DimensionObject.TimeDimensionFixedId : DatasetStructureReference.AllDimensions;
    }


    /// <summary>
    /// Gets the translator.
    /// </summary>
    private ITranslator Translator { get; }

    private void CloseDataSetArray()
    {
        FlushAtPosition(JsonDataPosition.Dataset);
        _dimensionGroupWriter.Close();
        _obsWriter.Close();
        _seriesWriter.Close();
        _datasetWriter.Close();
    }
    private void FlushDataset()
    {
        _dimensionGroupWriter.Close();
        _obsWriter.Close();
        _seriesWriter.Close();
        _datasetWriter.CloseSubSection();
        _dimensionGroupWriter.Restart();
        _obsWriter.Restart();
        _seriesWriter.Restart();
    }
    /// <summary>
    /// Flushes the dataset attributes.
    /// </summary>
    private void FlushDatasetAttributes()
    {
        if (_datasetKeyBuilder == null)
        {
            return;
        }

        var jsonKeyEntry = _datasetKeyBuilder.Build();
        _datasetWriter.WriteSubSection(jsonKeyEntry);
    }
    
    /// <summary>
    /// The check closed.
    /// </summary>
    /// <exception cref="System.InvalidOperationException">Data Writer has already been closed and cannot have any more information written to it!</exception>
    private void CheckClosed()
    {
        if (this._disposed)
        {
            throw new InvalidOperationException("Data Writer has already been closed and cannot have any more information written to it!");
        }
    }

 
    private void BindHierarchicalCodelists(IDataflowObject dataflow, IDataStructureObject dsd)
    {
        if (_useHierarchicalCodelists)
        {
            var lang = this.Translator.SelectedLanguage;

            this._hclDictionary = HclSupport.RetrieveHclCodes(
                dataflow, 
                dsd, 
                this._objectRetrievalManager, 
                lang?.TwoLetterISOLanguageName
            );
        }
    }


}