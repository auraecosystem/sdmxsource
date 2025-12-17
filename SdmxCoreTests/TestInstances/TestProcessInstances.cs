// -----------------------------------------------------------------------
// <copyright file="TestProcessInstances.cs" company="EUROSTAT">
//   Date Created : 2025-11-25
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

namespace SdmxCoreTests.TestInstances
{
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.ProcessExt;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    public class TestProcessInstances
    {

        public static IProcessExtObject GetProcessWithEmptySteps()
        {
            IProcessExtObject process = TestProcessExtUtil.GetProcess("STRUVAL_PROCESS", "TEST", "1.0.0",
                    "GetStructures.get structures from registry, optional",
                    "BuildConfiguration.Build configuration",
                    "SendRequestToSTRUVAL.Send request to STRUVAL API",
                    "parseresult.parse results",
                    "ErrorHandling.Technical Error Management"
                    );
            return process;
        }


        /// <summary> 
        /// Contains all things a process can contain, including transitions, computations, inputs, outputs - where multiple are supported, multiple instances in a container are added 
        /// </summary>
        /// <returns>
        /// 
        /// </returns> 
        public static IProcessExtObject GetFullProcess()
        {
            IProcessExtObject process = GetProcessWithEmptySteps();

            var mutableProcess = process.MutableInstance;
            mutableProcess.AddName("en", "STRUVAL process");

            mutableProcess.Associations.Add(new StructureReferenceImpl("urn:sdmx:org.sdmx.infomodel.datastructure.Dataflow=ECB:EXR(1.0)"));

            mutableProcess.Listen.Add("path", "dataflow/ECB/EXR/1.0");

            mutableProcess.Variables.Add("dataflow.urn", "urn:sdmx:org.sdmx.infomodel.datastructure.Dataflow=ECB:EXR(1.0)");
            mutableProcess.Variables.Add("dataflow.path", "dataflow/ECB/EXR/1.0");
            mutableProcess.Variables.Add("dataflow.owner", "domain.manager@example.com");

            mutableProcess.TechnicalErrorStep = "ErrorHandling";

            process = mutableProcess.ImmutableInstance;

            //----------------------------------------------------------------------------------

            process = TestProcessExtUtil.AddInputOutput(process, "GetStructures", new InputOutputExtMutableCore
            {
                Href = "${dataflow.urn}",
                Parameters = {
                    { "format", "application/vnd.sdmx.structure+xml;version=3.0.0" }
                }
            }, true); 
                  
            process = TestProcessExtUtil.AddInputOutput(process, "GetStructures", new InputOutputExtMutableCore
            {
                Href = "s3://structures/${dataflow.path}",
            }, false);

            process = TestProcessExtUtil.AddComputation(process, "GetStructures",
               "sdmx-rest-client",
               "2.0.0",
               null);

            //-----------------------------------------------------------------------------------------------------------

            process = TestProcessExtUtil.AddInputOutput(process, "BuildConfiguration", new InputOutputExtMutableCore
            {
                Href = "s3://config/${dataflow.path}/config-${data.format}.json",
                LocalId = "configuration",
                Parameters = {
                    { "errorIfEmpty", true },
                    { "maxErrorNumber", 100 },
                    { "dsd_file", "s3://structures/${dataflow.path}" },
                    { "inputFile", "${data.location}" }
                }
            }, true);

            process = TestProcessExtUtil.AddInputOutput(process, "BuildConfiguration", new InputOutputExtMutableCore
            {
                Href = "s3://build-config/struval/${dataflow.path}/${transmission.uuid}.json",
            }, false);
           
            process = TestProcessExtUtil.AddComputation(process, "BuildConfiguration",
              "ConfigurationMappingManager",
              "1.0.0",
              "This package is responsible for the transformation / mapping of Process Management configuration to the appropriate software configuration (i.e. STRUVAL, CONVAL, etc.)");

            //-------------------------------------------------------------------------------------------------------------------

            process = TestProcessExtUtil.AddInputOutput(process, "SendRequestToSTRUVAL", new InputOutputExtMutableCore
            {
                Href = "s3://build-config/struval/${dataflow.path}/${transmission.uuid}.json"
            }, true);

            process = TestProcessExtUtil.AddInputOutput(process, "SendRequestToSTRUVAL", new InputOutputExtMutableCore
            {
                LocalId = "report",
                Href = "s3://report/struval/${dataflow.path}/${transmission.uuid}.txt",
            }, false);

            process = TestProcessExtUtil.AddInputOutput(process, "SendRequestToSTRUVAL", new InputOutputExtMutableCore
            {
                LocalId = "notify",
                Href = "urn:broker:struval-response-topic",
                Parameters =
                {
                    { "key", "struval/${dataflow.path}/${transmission.uuid}" }
                }
            }, false);

            process = TestProcessExtUtil.AddComputation(process, "SendRequestToSTRUVAL",
              "struval-client",
              "11.2.0",
              null);

            //-------------------------------------------------------------------------------------------------------

            process = TestProcessExtUtil.AddInputOutput(process, "parseresult", new InputOutputExtMutableCore
            {
                Href = "urn:broker:struval-response-topic",
                LocalId = "notify",
                IsWait = true,
                Parameters = {
                    { "key", "struval/${dataflow.path}/${transmission.uuid}" },
                    { "timeout", "3600s" },
                }
            }, true);

            process = TestProcessExtUtil.AddInputOutput(process, "parseresult", new InputOutputExtMutableCore
            {
                Href = "s3://report/struval/${dataflow.path}/${transmission.uuid}.txt",
                LocalId = "report"
            }, true);

            process = TestProcessExtUtil.AddInputOutput(process, "parseresult", new InputOutputExtMutableCore
            {
                LocalId = "target",
                Href = "urn:broker:struval.mrr.consumers",
                Parameters = {
                    { "key", "struval/${dataflow.path}/${transmission.uuid}" },
                    { "report", "s3://report/struval/${dataflow.path}/${transmission.uuid}.txt" },
                    { "contact", "${dataflow.owner}" },
                    { "dsd_file", "s3://structures/${dataflow.path}" },
                    { "inputFile", "${data.location}" },
                    { "format", "${data.format}" },
                }
            }, false);

            process = TestProcessExtUtil.AddComputation(process, "parseresult",
              "struval-result-router",
              "11.2.0",
              "Check if a result has a technical error else inform consumers");

            //----------------------------------------------------------------------------------------------------------

            process = TestProcessExtUtil.AddRequired(process, "ErrorHandling",
                            "last_step.urn",
                            "data.location",
                            "error.technical",
                            "error.type");

            process = TestProcessExtUtil.AddInputOutput(process, "ErrorHandling", new InputOutputExtMutableCore
            {
                Href = "${data.location}",
                Parameters =
                {
                    { "state", "EMBARGO" }
                }
            }, true);

            process = TestProcessExtUtil.AddInputOutput(process, "ErrorHandling", new InputOutputExtMutableCore
            {
                Href = "urn:broker:validation.technical.errors",
                Parameters = {
                    { "retry_attempts", 3 },
                    { "retry_delay", "60s" },
                    { "retry_backoffMultiplier", 2 },
                    { "transmission", "${transmission.uuid}" },
                    { "source", "${last_step.urn}" },
                    { "error", "${error.technical}" },
                    { "dsd_file", "s3://structures/${dataflow.path}" },
                    { "inputFile", "${data.location}" },
                    { "format", "${data.format}" },
                }
            }, false);

            process = TestProcessExtUtil.AddInputOutput(process, "ErrorHandling", new InputOutputExtMutableCore
            {
                Href = "mailto:tech-support@example.com",
                Parameters = {
                    { "template", "s3://templates/error/technical/mail/${error.type}template.yaml" },
                }
            }, false);

            process = TestProcessExtUtil.AddComputation(process, "ErrorHandling",
                "server-error-handler",
                "*",
                null);

            return process;
        }
    }

}