// -----------------------------------------------------------------------
// <copyright file="DatasetJsonWriter.cs" company="EUROSTAT">
//   Date Created : 2025-01-26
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
using Io.Sdmx.Format.Json.Util;
using Io.Sdmx.Utils.Sdmx.Xs;
using log4net;
using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Util.Extensions;
using static Io.Sdmx.Format.Json.Util.SdmxJsonStaticHelper;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

internal class DatasetJsonWriter : IJsonWriter
{
    private static readonly ILog _log = LogManager.GetLogger(typeof(ObsJsonWriter));
    private readonly JsonGenerator _jsonGenerator;
    private IStructureReference _structureReference;

    private enum WriterStatus
    {
        NotStarted,
        Started,
        Finished,
        OpenDataset,
    }
    
    private WriterStatus _status = WriterStatus.NotStarted;
    private DatasetAction _action;


    public DatasetJsonWriter(JsonGenerator jsonGenerator)
    {
        _jsonGenerator = jsonGenerator;
    }

    public void Start()
    {
        if (this._status == WriterStatus.NotStarted)
        {
            _log.Debug("{datasets}");
            this._status = WriterStatus.Started;
            this._jsonGenerator.WriteObjectFieldStart("data");
            this._jsonGenerator.WriteArrayFieldStart("dataSets");
        }
    }

    public void Close()
    {
        switch (_status)
        {
            case WriterStatus.NotStarted:
            case WriterStatus.Finished:
                return;
            case WriterStatus.OpenDataset:
                CloseSubSection();
                _log.Debug("{/datasets}");
                _status = WriterStatus.Finished;
                _jsonGenerator.Flush();
                this._jsonGenerator.WriteEndArray();
                break;
            case WriterStatus.Started:
                _log.Debug("{/datasets}");
                _status = WriterStatus.Finished;
                _jsonGenerator.Flush();
                this._jsonGenerator.WriteEndArray();
                break;
        }
    }

    public void CloseSubSection()
    {
        if (_status == WriterStatus.OpenDataset)
        {
            _log.Debug("{/dataset}");
            _status = WriterStatus.Started;
            this._jsonGenerator.WriteEndObject();
        }
    }

    public void SetContext(IStructureReference structureReference)
    {
        if (structureReference is null)
        {
            throw new ArgumentNullException(nameof(structureReference));
        }

        this._structureReference = structureReference;
    }

    public void SetAction(DatasetAction action) 
    {
        this._action = action;
    }
    public void WriteSubSection(JsonKeyEntry jsonKeyEntry)
    {
        if (_status != WriterStatus.Started)
        {
            return;
        }
        _log.Debug("{dataset}");
        this._jsonGenerator.WriteStartObject();
  
        this._jsonGenerator.WriteNumberField("structure", jsonKeyEntry.Index);
        if (this._action != null) 
        {
            this._jsonGenerator.WriteStringField("action", _action.Action);
        }
        if (this._structureReference != null) 
        {
            var rel = this._structureReference.MaintainableStructureEnumType.UrnPackage;
            var link = new LinkObject(rel, null, null, URN.GetInstance(this._structureReference.MaintainableUrn), null);
            SdmxJsonStaticHelper.WriteLinks(new [] {link}, _jsonGenerator, true);
        }
        this._jsonGenerator.WriteArrayFieldStart("annotations");
        CommonWriter.WriteAnnotationReferences(jsonKeyEntry.Annotations, _jsonGenerator);
        this._jsonGenerator.WriteEndArray();
         
        this._jsonGenerator.WriteArrayFieldStart("attributes");
        CommonWriter.WriteAttributes(_jsonGenerator, jsonKeyEntry.Attributes);
        this._jsonGenerator.WriteEndArray();

        _status = WriterStatus.OpenDataset;

    }

    public void Restart()
    {
        _status = WriterStatus.Started;
    }

    public void EnsureHasStarted()
    {
        if (this._status.IsOneOf(WriterStatus.NotStarted, WriterStatus.Finished))
        {
            throw new InvalidOperationException("dataset has not started yet or it is closed.");
        }
    }
}