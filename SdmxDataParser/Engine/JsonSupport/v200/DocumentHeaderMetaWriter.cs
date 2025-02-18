// -----------------------------------------------------------------------
// <copyright file="MetaWriter.cs" company="EUROSTAT">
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
using System.Collections.Generic;
using log4net;
using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Header;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Translator;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

internal class DocumentHeaderMetaWriter
{
    /// <summary>
    /// The _json generator.
    /// </summary>
    private readonly JsonGenerator _jsonGenerator;
    private bool _headerWritten = false;
    private readonly ITranslator _translator;
    private static readonly ILog _log = LogManager.GetLogger(typeof(DocumentHeaderMetaWriter));

    public DocumentHeaderMetaWriter(JsonGenerator jsonGenerator, ITranslator translator)
    {
        _jsonGenerator = jsonGenerator;
        this._translator = translator;
    }

    /// <summary>
    /// The write document header.
    /// </summary>
    public void WriteDocumentHeader(IHeader header)
    {
        if (_headerWritten)
        {
            return;
        }
        string id;
        DateTime prepared;
        bool isTest;
        
        if (header != null)
        {
            id = header.Id;
            prepared = header.Prepared.GetValueOrDefault(DateTime.Now);
            isTest = header.Test;
        }
        else
        {
            id = Guid.NewGuid().ToString();
            prepared = DateTime.Now;
            isTest = false;
        }
        
        _log.Debug("{meta}");
        this._jsonGenerator.WriteObjectFieldStart("meta");
        this._jsonGenerator.WriteStringField("schema", SdmxConstants.DataJsonV20);
        this._jsonGenerator.WriteStringField("id", id);
        this._jsonGenerator.WriteStringField("prepared", DateUtil.FormatDateUTC(prepared));
        this._jsonGenerator.WriteBooleanField("test", isTest);
                    
        _jsonGenerator.WriteArrayFieldStart("contentLanguages");
        
        foreach (var lang in _translator.SelectedLanguages)
        {
            _jsonGenerator.WriteString(lang);
        }
        
        _jsonGenerator.WriteEndArray();
        
        this.WriteSender(header);
        this.WriteReceiver(header);
        
        this._jsonGenerator.WriteEndObject();
        _log.Debug("{/meta}");
        
        this._headerWritten = true;
    }
    
    /// <summary>
    /// The write receiver.
    /// </summary>
    private void WriteReceiver(IHeader header)
    {
        if (header == null || !ObjectUtil.ValidCollection(header.Receiver))
        {
            // Do not write receiver since it's empty.
            return;
        }
    
        _log.Debug("{receiver}");
    
        this._jsonGenerator.WriteObjectFieldStart("receiver");
    
        // Simply use the first receiver.
        IParty receiver = header.Receiver[0];
        this.WriteContactDetails(receiver);
    
        _log.Debug("{/receiver}");
        this._jsonGenerator.WriteEndObject();
    }
    
    /// <summary>
    /// The write sender.
    /// </summary>
    private void WriteSender(IHeader header)
    {
        _log.Debug("{sender}");
        this._jsonGenerator.WriteObjectFieldStart("sender");
    
        IParty sender = null;
        if (header != null)
        {
            sender = header.Sender;
        }
    
        this.WriteContactDetails(sender);
    
        _log.Debug("{/sender}");
        this._jsonGenerator.WriteEndObject();
    }
    /// <summary>
    /// The write contact details.
    /// </summary>
    /// <param name="partyObject">
    /// The party object.
    /// </param>
    private void WriteContactDetails(IParty partyObject)
    {
        string senderId = "unknown";
        string senderName = "unknown";
        IList<ITextTypeWrapper> textTypeWrapper = null;
    
        if (partyObject != null)
        {
            senderId = partyObject.Id;
    
            if (ObjectUtil.ValidCollection(partyObject.Name))
            {
                textTypeWrapper = partyObject.Name;
            }
        }
                    
        this._jsonGenerator.WriteStringField("id", senderId);
    
        if(textTypeWrapper != null)
        {
            CommonWriter.WriteLocalizedText("name", "names", textTypeWrapper, this._jsonGenerator, _translator, true);
        }
        else
        {
            CommonWriter.WriteLocalizedText("name", "names", senderName, this._jsonGenerator, _translator);
        }
    }
}