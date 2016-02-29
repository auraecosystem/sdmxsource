/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/

using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Process;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Process;

namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects
{
    /// <summary>
    ///     ProcessStepSuperBeanBuilder
    /// </summary>
    public class ProcessStepSuperBeanBuilder
    {
        //@Autowired 
        private readonly InputOutputSuperObjectBuilder _inputOutputSuperObjectBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessStepSuperBeanBuilder" /> class.
        /// </summary>
        /// <param name="inputOutputSuperObjectBuilder">The input output super object builder.</param>
        public ProcessStepSuperBeanBuilder(InputOutputSuperObjectBuilder inputOutputSuperObjectBuilder)
        {
            _inputOutputSuperObjectBuilder = inputOutputSuperObjectBuilder;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessStepSuperBeanBuilder" /> class.
        /// </summary>
        public ProcessStepSuperBeanBuilder() : this(new InputOutputSuperObjectBuilder())
        {
        }

        /// <summary>
        /// Builds the specified build from.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        /// <returns></returns>
        public IProcessStepSuperObject Build(IProcessStepObject buildFrom,
            IIdentifiableRetrievalManager retrievalManager)
        {
            var input =
                buildFrom.Input.Select(
                    inputOutputObject => _inputOutputSuperObjectBuilder.Build(inputOutputObject, retrievalManager))
                    .ToList();

            var output =
                buildFrom.Output.Select(
                    inputOutputObject => _inputOutputSuperObjectBuilder.Build(inputOutputObject, retrievalManager))
                    .ToList();

            var transitions = buildFrom.Transitions.ToList();

            var processSteps =
                buildFrom.ProcessSteps.Select(processStepObject => Build(processStepObject, retrievalManager)).ToList();

            return new ProcessStepSuperObject(buildFrom, input, output, buildFrom.Computation, transitions, processSteps);
        }
    }
}