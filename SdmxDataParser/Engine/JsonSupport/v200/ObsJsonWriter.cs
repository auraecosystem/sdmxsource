// -----------------------------------------------------------------------
// <copyright file="FlatJsonWriter.cs" company="EUROSTAT">
//   Date Created : 2025-01-23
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
using log4net;
using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Util.Extensions;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

internal class ObsJsonWriter : IJsonWriter
{
    private static readonly ILog _log = LogManager.GetLogger(typeof(ObsJsonWriter));
    private readonly JsonGenerator _jsonGenerator;
    

    public ObsJsonWriter(JsonGenerator jsonGenerator)
    {
        _jsonGenerator = jsonGenerator;
    }

    enum ObsWriterStatus
    {
        NotStarted,
        Started,
        Finished,
        OpenObservation
    }

    private ObsWriterStatus _status  = ObsWriterStatus.NotStarted;
    private readonly List<int> _annotations = new List<int>();
    private readonly List<ComponentValue> _attributes = new List<ComponentValue>();
    private string _currentKey = null;
    
    public void Start()
    {
        if (this._status != ObsWriterStatus.NotStarted)
        {
            return;
        }

        _log.Debug("{observations}");
        _status = ObsWriterStatus.Started;
        this._jsonGenerator.WriteObjectFieldStart("observations");
    }

    public void Close()
    {
        switch (_status)
        {
            case ObsWriterStatus.NotStarted:
            case ObsWriterStatus.Finished:
                return;
            case ObsWriterStatus.Started:
                _status = ObsWriterStatus.Finished;
                this._jsonGenerator.WriteEndObject();
                _log.Debug("{/observations}");
                break;
            case ObsWriterStatus.OpenObservation:
                CloseSubSection();
                this._jsonGenerator.WriteEndObject();
                _status = ObsWriterStatus.Finished;
                _log.Debug("{/observations}");
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public void CloseSubSection()
    {
        if (_status != ObsWriterStatus.OpenObservation)
        {
            return;
        }
        _log.Debug("{/observation}");
        CommonWriter.WriteAttributes(_jsonGenerator, _attributes);
        CommonWriter.WriteAnnotationReferences(_annotations, _jsonGenerator);
        _annotations.Clear();
        _attributes.Clear();
        _currentKey = null;
        this._jsonGenerator.WriteEndArray();
        _status = ObsWriterStatus.Started;
        
    }

    public void WriteSubSection(JsonKeyEntry jsonKeyEntry)
    {
        if (!_status.IsOneOf(ObsWriterStatus.Started, ObsWriterStatus.OpenObservation) || jsonKeyEntry == null)
        {
            return;
        }

        if (jsonKeyEntry.Key != null && !string.Equals(jsonKeyEntry.Key, _currentKey))
        {
            CloseSubSection();
            _currentKey = jsonKeyEntry.Key;
            _log.Debug("{observation}");
            _jsonGenerator.WriteArrayFieldStart(jsonKeyEntry.Key);
        }
        
        _log.Debug("{observation.contents}");
        _status = ObsWriterStatus.OpenObservation;
        if (jsonKeyEntry.Measures != null)
        {
            CommonWriter.WriteMeasures(_jsonGenerator, jsonKeyEntry.Measures);
        }
        if (jsonKeyEntry.Attributes != null)
        {
            _attributes.AddRange(jsonKeyEntry.Attributes);
        }

        if (jsonKeyEntry.Annotations != null)
        {
            _annotations.AddRange(jsonKeyEntry.Annotations);
        }
    }

    public void Restart()
    {
        _status = ObsWriterStatus.NotStarted;
        _currentKey = null;
        _annotations.Clear();
    }

    public void EnsureHasStarted()
    {
        if (_status.IsOneOf(ObsWriterStatus.NotStarted, ObsWriterStatus.Finished))
        {
            throw new InvalidOperationException("observations has not started yet or it is closed.");
        } 
    }
}