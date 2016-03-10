// -----------------------------------------------------------------------
// <copyright file="ProcessStepSuperBeanBuilder.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects
{
    using System.Linq;

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Process;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Process;

    /// <summary>
    ///     ProcessStepSuperBeanBuilder
    /// </summary>
    public class ProcessStepSuperBeanBuilder
    {
        // @Autowired 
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
        public ProcessStepSuperBeanBuilder()
            : this(new InputOutputSuperObjectBuilder())
        {
        }

        /// <summary>
        ///     Builds the specified build from.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        /// <returns></returns>
        public IProcessStepSuperObject Build(
            IProcessStepObject buildFrom, 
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

            return new ProcessStepSuperObject(
                buildFrom, 
                input, 
                output, 
                buildFrom.Computation, 
                transitions, 
                processSteps);
        }
    }
}