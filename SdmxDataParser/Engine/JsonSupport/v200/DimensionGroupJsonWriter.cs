// -----------------------------------------------------------------------
// <copyright file="DimensionGroupJsonWriter.cs" company="EUROSTAT">
//   Date Created : 2025-01-24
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
using log4net;
using Org.Sdmxsource.Json;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

internal class DimensionGroupJsonWriter : IJsonWriter
{
    private static readonly ILog _log = LogManager.GetLogger(typeof(ObsJsonWriter));
    private readonly JsonGenerator _jsonGenerator;

    enum SeriesWriterStatus
    {
        NotStarted,
        Started,
        Finished,
    }

    private SeriesWriterStatus _status = SeriesWriterStatus.NotStarted;

    public DimensionGroupJsonWriter(JsonGenerator jsonGenerator)
    {
        _jsonGenerator = jsonGenerator;
    }


    public void Start()
    {
        if (_status == SeriesWriterStatus.NotStarted)
        {
            _log.Debug("{dimensionGroupAttributes}");
            _status = SeriesWriterStatus.Started;
            this._jsonGenerator.WriteObjectFieldStart("dimensionGroupAttributes");
        }
    }

    public void Close()
    {
        switch (_status)
        {
            case SeriesWriterStatus.NotStarted:
            case SeriesWriterStatus.Finished:
                return;
            case SeriesWriterStatus.Started:
                _status = SeriesWriterStatus.Finished;
                _log.Debug("{/dimensionGroupAttributes}");
                this._jsonGenerator.WriteEndObject();
                break;
        }
    }

    public void CloseSubSection()
    {
    }

    public void WriteSubSection(JsonKeyEntry jsonKeyEntry)
    {
        if (_status != SeriesWriterStatus.Started)
        {
            return;
        }

        _log.Debug("{dimensionGroupAttribute}");
        this._jsonGenerator.WriteArrayFieldStart(jsonKeyEntry.Key);
        CommonWriter.WriteAttributes(_jsonGenerator, jsonKeyEntry.Attributes);
        CommonWriter.WriteAnnotationReferences(jsonKeyEntry.Annotations, _jsonGenerator);
        this._jsonGenerator.WriteEndArray();
        _status = SeriesWriterStatus.Started;
        _log.Debug("{/dimensionGroupAttribute}");
    }

    public void Restart()
    {
        _status = SeriesWriterStatus.NotStarted;
    }

    public void EnsureHasStarted()
    {
        if (_status != SeriesWriterStatus.Started)
        {
            throw new InvalidOperationException("DimensionGroupJsonWriter has not started yet or it is closed.");
        } 
    }
}