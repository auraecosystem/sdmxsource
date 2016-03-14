// -----------------------------------------------------------------------
// <copyright file="ProcessSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Process
{
    using System.Collections.Generic;
    using System.Linq;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Process;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     ProcessSuperObject class
    /// </summary>
    public class ProcessSuperObject : MaintainableSuperObject, IProcessSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ProcessSuperObject" /> class.
        /// </summary>
        /// <param name="process">The process.</param>
        /// <param name="processSteps">The process steps.</param>
        public ProcessSuperObject(IProcessObject process, List<IProcessStepSuperObject> processSteps)
            : base(process)
        {
            this.Process = process;
            this.ProcessSteps = processSteps;
        }

        /// <summary>
        /// Gets the composite objects that were used to build this object base.
        /// </summary>
        /// <value>
        /// The composite objects.
        /// </value>
        public override ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                ISet<IMaintainableObject> returnSet = base.CompositeObjects;
                returnSet.Add(Process);
                AddToSet(returnSet, ProcessSteps.ToList());
                return returnSet;
            }
        }

        /// <summary>
        /// Gets the process.
        /// </summary>
        public IProcessObject Process { get; private set; }

        /// <summary>
        /// Gets the process steps.
        /// </summary>
        public IList<IProcessStepSuperObject> ProcessSteps { get; private set; }
    }
}