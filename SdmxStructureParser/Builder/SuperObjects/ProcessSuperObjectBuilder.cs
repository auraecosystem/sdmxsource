// -----------------------------------------------------------------------
// <copyright file="ProcessSuperObjectBuilder.cs" company="EUROSTAT">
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
    ///     ProcessSuperObjectBuilder
    /// </summary>
    public class ProcessSuperObjectBuilder
    {
        // @Autowired 
        private readonly ProcessStepSuperBeanBuilder _processStepSuperBeanBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessSuperObjectBuilder" /> class.
        /// </summary>
        /// <param name="processStepSuperBeanBuilder">The process step super bean builder.</param>
        public ProcessSuperObjectBuilder(ProcessStepSuperBeanBuilder processStepSuperBeanBuilder)
        {
            _processStepSuperBeanBuilder = processStepSuperBeanBuilder;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessSuperObjectBuilder" /> class.
        /// </summary>
        public ProcessSuperObjectBuilder()
            : this(new ProcessStepSuperBeanBuilder())
        {
        }

        /**
	 * Build the Process from a Process XML Bean
	 */

        /// <summary>
        ///     Builds the specified build from.
        /// </summary>
        /// <param name="buildFrom">The build from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        /// <returns></returns>
        public IProcessSuperObject Build(IProcessObject buildFrom, IIdentifiableRetrievalManager retrievalManager)
        {
            var steps =
                buildFrom.ProcessSteps.Select(
                    processStepSuperObject =>
                    _processStepSuperBeanBuilder.Build(processStepSuperObject, retrievalManager)).ToList();

            return new ProcessSuperObject(buildFrom, steps);
        }
    }
}