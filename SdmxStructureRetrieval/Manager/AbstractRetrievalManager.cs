// -----------------------------------------------------------------------
// <copyright file="AbstractRetrievalManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.StructureRetrieval.Manager
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;

    /// <summary>
    ///     The abstract retrieval manager.
    /// </summary>
    public abstract class AbstractRetrievalManager
    {
        /// <summary>
        ///     The _sdmx object retrieval manager.
        /// </summary>
        private readonly ISdmxObjectRetrievalManager _sdmxObjectRetrievalManager;

        /// <summary>
        ///     Initializes a new instance of the <see cref="AbstractRetrievalManager" /> class.
        /// </summary>
        /// <param name="sdmxObjectRetrievalManager">
        ///     The sdmx object retrieval manager.
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="sdmxObjectRetrievalManager" /> is null
        /// </exception>
        protected AbstractRetrievalManager(ISdmxObjectRetrievalManager sdmxObjectRetrievalManager)
        {
            if (sdmxObjectRetrievalManager == null)
            {
                throw new ArgumentNullException("sdmxObjectRetrievalManager");
            }

            this._sdmxObjectRetrievalManager = sdmxObjectRetrievalManager;
        }

        /// <summary>
        ///     Gets the sdmx object retrieval manager.
        /// </summary>
        public ISdmxObjectRetrievalManager SdmxObjectRetrievalManager
        {
            get
            {
                return this._sdmxObjectRetrievalManager;
            }
        }
    }
}