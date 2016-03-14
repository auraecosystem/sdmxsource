// -----------------------------------------------------------------------
// <copyright file="SuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     SuperObject class
    /// </summary>
    public abstract class SuperObject : ISuperObject
    {
        /// <summary>
        /// The _built from
        /// </summary>
        private readonly ISdmxObject _builtFrom;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SuperObject" /> class.
        /// </summary>
        /// <param name="builtFrom">The built from.</param>
        /// <exception cref="SdmxSemmanticException">Super Bean missing the required SDMXBean that it is built from</exception>
        public SuperObject(ISdmxObject builtFrom)
        {
            if (builtFrom == null)
            {
                throw new SdmxSemmanticException("Super Bean missing the required SDMXBean that it is built from");
            }

            this._builtFrom = builtFrom;
        }

        /// <summary>
        /// Gets the object that was used to build this object base.
        /// </summary>
        public ISdmxObject BuiltFrom
        {
            get
            {
                return this._builtFrom;
            }
        }

        /// <summary>
        /// Gets the composite objects that were used to build this object base.
        /// </summary>
        /// <value>
        /// The composite objects.
        /// </value>
        public virtual ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                return new HashSet<IMaintainableObject>();
            }
        }

        /// <summary>
        ///     Adds to set.
        /// </summary>
        /// <typeparam name="TV">The type of the v.</typeparam>
        /// <param name="returnSet">The return set.</param>
        /// <param name="superBeans">The super beans.</param>
        protected void AddToSet<TV>(ISet<IMaintainableObject> returnSet, List<TV> superBeans) where TV : ISuperObject
        {
            if (superBeans != null)
            {
                foreach (var superBean in superBeans)
                {
                    returnSet.AddAll(superBean.CompositeObjects);
                }
            }
        }
    }
}