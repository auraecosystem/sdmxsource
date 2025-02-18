// -----------------------------------------------------------------------
// <copyright file="ObsBuilder.cs" company="EUROSTAT">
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

using System.Collections.Generic;
using log4net;
using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Model;
using Org.Sdmxsource.Translator;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200
{
    internal class ErrorWriter
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(ErrorWriter));
        private readonly IList<IFooterMessage> _errors;
        private readonly JsonGenerator _jsonGenerator;
        private readonly ITranslator _translator;


        public ErrorWriter(IList<IFooterMessage> errors, JsonGenerator jsonGenerator, ITranslator translator)
        {
            _errors = errors;
            _jsonGenerator = jsonGenerator;
            _translator = translator;
        }

        /// <summary>
        /// Writes errors array.
        /// </summary>
        public void WriteErrors()
        {
            _log.Debug("{errors}");

            this._jsonGenerator.WriteArrayFieldStart("errors");

            if (this._errors != null)
            {
                foreach (var errorMessage in this._errors)
                {
                    this.WriteError(errorMessage);
                }
            }

            this._jsonGenerator.WriteEndArray();
            _log.Debug("{/errors}");
        }

        /// <summary>
        /// Write error.
        /// </summary>
        /// <param name="footerMessage">The error.</param>
        private void WriteError(IFooterMessage footerMessage)
        {
            _log.Debug("{error}");
            this._jsonGenerator.WriteStartObject();

            if (footerMessage.Code != null)
            {
                this._jsonGenerator.WriteStringField("code", footerMessage.Code);
            }

            CommonWriter.WriteLocalizedText("title", "titles", footerMessage.FooterText, this._jsonGenerator, _translator);

            _log.Debug("{/error}");
            this._jsonGenerator.WriteEndObject();
        }
    }
}