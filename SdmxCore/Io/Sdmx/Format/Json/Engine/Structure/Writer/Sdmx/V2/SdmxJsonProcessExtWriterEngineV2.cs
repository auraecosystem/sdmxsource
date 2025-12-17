// -----------------------------------------------------------------------
// <copyright file="SdmxJsonProcessExtWriterEngineV2.cs" company="EUROSTAT">
//   Date Created : 2025-11-24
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

namespace Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2
{
    using System.Collections.Generic;
    using System.Linq;
    using Io.Sdmx.Api.Singleton;
    using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
    using Io.Sdmx.Format.Json.Util;
    using Io.Sdmx.Utils.Core.Application;
    using Io.Sdmx.Utils.Json;
    using Org.Sdmxsource.Json;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    public class SdmxJsonProcessExtWriterEngineV2 : SdmxJsonMaintainableStructureWriterEngineV2<IProcessExtObject>, IFusionSingleton
    {
        private static SdmxJsonProcessExtWriterEngineV2 _instance;
        private static readonly object _lock = new object();
     
        public static SdmxJsonProcessExtWriterEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new SdmxJsonProcessExtWriterEngineV2();
                            IFusionObjectStore.RegisterInstance(_instance);
                        }
                    }
                }
                return _instance;
            }
        }

        public void DestroyInstance()
        {
            lock (_lock)
            {
                _instance = null;
            }
        }

        private SdmxJsonProcessExtWriterEngineV2() 
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ProcessExt))
        {
        }

        protected override void WriteStructureInternal(JsonGenerator jsonGenerator, IExternalMaintainableLinks externalLinks, IProcessExtObject process)
        {
            WriteProcessExtProperties(jsonGenerator, process);

            if (!process.ProcessStepsExt.Any())
            {
                return;
            }
            WriteProcessStepExt(process.ProcessStepsExt, externalLinks, jsonGenerator);
        }

        private static void WriteProcessExtProperties(JsonGenerator jsonGenerator, IProcessExtObject process)
        {           
            WriteDictionary(jsonGenerator, process.Listen, "listen");           
            WriteDictionary(jsonGenerator, process.Variables, "variables");                 
            JsonWriterUtil.WriteStringArray(jsonGenerator, "associations", [.. process.Associations.Select(e => e.GetTargetUrn(true))]); 
            SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "technicalErrorStep", process.TechnicalErrorStep);
        }

        private static void WriteDictionary(JsonGenerator jsonGenerator, IDictionary<string, string> dict, string dictionaryName)
        {
            if (dict == null || !dict.Any())
            {
                return;
            }

            jsonGenerator.WritePropertyName(dictionaryName);
            jsonGenerator.WriteStartObject();
            foreach (KeyValuePair<string, string> item in dict)
            {
                SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, item.Key, item.Value);
            }
            jsonGenerator.WriteEndObject();

        }

        private static void WriteArray(JsonGenerator jsonGenerator, IList<string> array, string arrayName)
        {
            if (!ObjectUtil.ValidCollection(array))
            {
                return;
            }
            jsonGenerator.WriteArrayFieldStart(arrayName);
            foreach (string currentItem in array)
            {
                jsonGenerator.WriteString(currentItem);
            }
            jsonGenerator.WriteEndArray();
        }

        private void WriteProcessStepExt(IList<IProcessStepExtObject> processSteps, IExternalMaintainableLinks externalLinks, JsonGenerator jsonGenerator)
        {
            jsonGenerator.WriteArrayFieldStart("processSteps");

            foreach (var processStep in processSteps)
            {
                WriteProcessStepExt(processStep, externalLinks, jsonGenerator);
            }

            jsonGenerator.WriteEndArray();
        }

        private void WriteProcessStepExt(IProcessStepExtObject processStepExt, IExternalMaintainableLinks externalLinks, JsonGenerator jsonWriter)
        {
            jsonWriter.WriteStartObject();
            SdmxJsonStaticHelper.WriteNonNullString(jsonWriter, "id", processStepExt.Id);
            SdmxJsonStaticHelper.WriteNonNullString(jsonWriter, "name", processStepExt.Name);
            WriteArray(jsonWriter, processStepExt.Required, "required");
            //WriteNameable(jsonWriter, processStepExt, externalLinks);
            WriteInputOutputObject(processStepExt.Input, jsonWriter, "inputs");
            WriteInputOutputObject(processStepExt.Output, jsonWriter, "outputs");          
            WriteComputation(processStepExt.Computation, jsonWriter);
            
            jsonWriter.WriteEndObject();
        }

        private static void WriteInputOutputObject(IList<IInputOutputExtObject> inOutBeans, JsonGenerator jsonGenerator, string field)
        {
            if (!inOutBeans.Any())
            {
                return;
            }
           
            jsonGenerator.WriteArrayFieldStart(field);

            foreach (var inOut in inOutBeans)
            {
                jsonGenerator.WriteStartObject();
                SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "localID", inOut.LocalId);
                SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "href", inOut.Href.ToString());
                if (inOut.IsWait)
                {
                    SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "type", inOut.Type);
                }

                // SdmxJsonStaticHelper.WriteAnnotable(jsonGenerator, inOut);
                if (inOut.Parameters.Count > 0)
                {
                    jsonGenerator.WritePropertyName("parameters");
                    jsonGenerator.WriteStartObject();
                    foreach (var parameter in inOut.Parameters)
                    {
                        SdmxJsonStaticHelper.WriteObjectValue(jsonGenerator, parameter.Key, parameter.Value);
                    }
                    jsonGenerator.WriteEndObject();
                }
                jsonGenerator.WriteEndObject();
            }

            jsonGenerator.WriteEndArray();
        }

        private static void WriteComputation(IComputationExtObject computation, JsonGenerator jsonGenerator)
        {
            if (computation == null)
            {
                return;
            }

            jsonGenerator.WritePropertyName("computation");
            jsonGenerator.WriteStartObject();

            SdmxJsonStaticHelper.WriteAnnotable(jsonGenerator, computation);        
            SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "description", computation.Description);
            SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "softwarePackage", computation.SoftwarePackage);
            SdmxJsonStaticHelper.WriteNonNullString(jsonGenerator, "softwareVersion", computation.SoftwareVersion);        

            jsonGenerator.WriteEndObject();
        }
    }
}
