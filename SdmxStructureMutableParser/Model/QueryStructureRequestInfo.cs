// -----------------------------------------------------------------------
// <copyright file="QueryStructureRequestInfo.cs" company="EUROSTAT">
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
namespace Estat.Sri.SdmxStructureMutableParser.Model
{
    using System.Collections.Generic;

    /// <summary>
    ///     A class that hold the SDMX v2.0 <c>QueryStructureRequest</c> information
    /// </summary>
    public class QueryStructureRequestInfo : IQueryStructureRequestInfo
    {
        /// <summary>
        ///     Gets the reference collection
        /// </summary>
        private readonly IList<IReferenceInfo> _references = new List<IReferenceInfo>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="QueryStructureRequestInfo" /> class.
        /// </summary>
        public QueryStructureRequestInfo()
        {
            this.ReturnDetails = true;
        }

        /// <summary>
        ///     Gets the references.
        /// </summary>
        public IList<IReferenceInfo> References
        {
            get
            {
                return this._references;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether references should be resolved.
        /// </summary>
        public bool ResolveReferences { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether the response should return details of the requested artefacts.
        /// </summary>
        public bool ReturnDetails { get; set; }
    }
}