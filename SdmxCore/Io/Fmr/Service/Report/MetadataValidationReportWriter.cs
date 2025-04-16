// -----------------------------------------------------------------------
// <copyright file="MetadataValidationReportWriter.cs" company="EUROSTAT">
//   Date Created : 2025-04-07
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Io.Fmr.Validation.Service.Report
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using Io.Sdmx.Utils.Json;
    using Org.Sdmxsource.Json;
    using Org.Sdmxsource.Sdmx.Api.Exception;

    public class MetadataValidationReportWriter
    {
        public void WriteValidationReport(IDictionary<string, IList<string>> errors, Stream output)
        {
            JsonGenerator jsonGenerator = GetJsonGenerator(output);
            try
            {
                jsonGenerator.WriteStartArray();
                foreach (string errorType in errors.Keys)
                {
                    jsonGenerator.WriteStartObject();
                    jsonGenerator.WriteStringField("Type", errorType);
                    jsonGenerator.WriteArrayFieldStart("Errors");
                    WriteErrors(errors[errorType], jsonGenerator);
                    jsonGenerator.WriteEndArray();
                    jsonGenerator.WriteEndObject();
                }
                jsonGenerator.WriteEndArray();
                jsonGenerator.Close();
            }
            catch (IOException e)
            {
                throw new SdmxException("Could not write Validation Report", e);
            }
        }

        private JsonGenerator GetJsonGenerator(Stream output)
        {         
            try
            {
                return JsonWriterUtil.CreateJsonWriter(output);
            }
            catch (IOException e)
            {
                throw new SystemException(string.Empty, e);
            }
        }

        private void WriteErrors(IList<string> errors, JsonGenerator jsonGenerator)
        {
            foreach (string currentError in errors)
            {
                jsonGenerator.WriteStartObject();
                jsonGenerator.WriteStringField("Error", currentError);
                jsonGenerator.WriteEndObject();
            }
        }


    }
}