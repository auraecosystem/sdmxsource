// -----------------------------------------------------------------------
// <copyright file="TestProcessExtUtil.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ProcessExt;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.ProcessExt;
    using TestUtils;

    public class TestProcessExtUtil
    {

        /// <summary> 
        /// </summary>
        /// <param name="agencyId"> 
        /// </param>
        /// <param name="id"> 
        /// </param>
        /// <param name="version"> 
        /// </param>
        /// <param name="processSteps"> Ids
        /// </param>
        /// <returns>
        /// 
        /// </returns> 
        public static IProcessExtObject GetProcess(string agencyId, string id, string version, params string[] processSteps)
        {
            IProcessExtMutableObject mutable = new ProcessExtMutableCore();
            TestMaintainableUtil.SetMaintainableProperties(mutable, agencyId, id, version);          
            
            if (processSteps != null)
            {
                foreach (string processStep in processSteps)
                {
                    string[] split = processStep.Split(".");                 
                    string processStepId = split[0];
                    string processStepName = split.Length > 1 ? split[1] : processStepId;

                    IProcessStepExtMutableObject processStepExt = new ProcessStepExtMutableCore
                    {
                        Id = processStepId,
                        Name = processStepName                      
                    };               
                 
                    processStepExt.AddName("en", processStepExt.Name);
                    mutable.AddProcessExtStep(processStepExt);
                }
            }
            
            return mutable.ImmutableInstance;
        }

        public static IProcessExtObject AddInputOutput(IProcessExtObject process, string stepId, InputOutputExtMutableCore inputOutputExt, bool isInput)
        {
            IProcessExtMutableObject mutable = process.MutableInstance;
            IProcessStepExtMutableObject step = GetProcessStep(mutable, stepId);
         
            if (isInput)
            {
                step.AddInput(inputOutputExt);
            }
            else
            {
                step.AddOutput(inputOutputExt);
            }

            return mutable.ImmutableInstance;
        }

        /// <summary> 
        /// </summary>
        /// <param name="process"> 
        /// </param>
        /// <param name="processId"> 
        /// </param>
        /// </param>
        /// <param name="softwarePackage"> 
        /// </param>    
        /// <param name="softwareVersion"> 
        /// </param>
        /// <param name="description">  label, default to en, to add a locale prefix with locale:description, e.g. en:My Description 
        /// </param>
        /// <returns>
        /// 
        /// </returns> 
        public static IProcessExtObject AddComputation(IProcessExtObject process, string stepId, string softwarePackage, string softwareVersion, string description)
        {
            IProcessExtMutableObject mutable = process.MutableInstance; 
            IProcessStepExtMutableObject step = GetProcessStep(mutable, stepId);

            IComputationExtMutableObject comp = new ComputationExtMutableCore();        
            comp.SoftwarePackage = softwarePackage;
            comp.SoftwareVersion = softwareVersion;
            comp.Description = description;
           
            step.Computation = comp;
            return mutable.ImmutableInstance;
        }

        public static IProcessExtObject AddRequired(IProcessExtObject process, string stepId, params string [] required)
        {
            IProcessExtMutableObject mutable = process.MutableInstance;
            IProcessStepExtMutableObject step = GetProcessStep(mutable, stepId);

            foreach (var item in required)
            {
                step.Required.Add(item);
            }
            
            return mutable.ImmutableInstance;
        }
    
        public static IProcessStepExtMutableObject GetProcessStep(IProcessExtMutableObject process, string stepId)
        {
            return process.ProcessStepsExt.First(x=>x.Id == stepId);           
        }      
    }

}