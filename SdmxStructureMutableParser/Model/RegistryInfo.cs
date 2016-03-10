// -----------------------------------------------------------------------
// <copyright file="RegistryInfo.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Header;

    /// <summary>
    ///     The registry info.
    /// </summary>
    public class RegistryInfo : IRegistryInfo
    {
        /// <summary>
        ///     Gets a value indicating whether the <see cref="IRegistryInfo.QueryStructureRequest" /> is set.
        /// </summary>
        public bool HasQueryStructureRequest
        {
            get
            {
                return this.QueryStructureRequest != null;
            }
        }

        /// <summary>
        ///     Gets  a value indicating whether the <see cref="IRegistryInfo.QueryStructureResponse" /> is set.
        /// </summary>
        public bool HasQueryStructureResponse
        {
            get
            {
                return this.QueryStructureResponse != null;
            }
        }

        /// <summary>
        ///     Gets or sets the header.
        /// </summary>
        public IHeader Header { get; set; }

        /// <summary>
        ///     Gets or sets the query structure request info.
        /// </summary>
        public IQueryStructureRequestInfo QueryStructureRequest { get; set; }

        /// <summary>
        ///     Gets or sets the query structure response info.
        /// </summary>
        public IQueryStructureResponseInfo QueryStructureResponse { get; set; }
    }
}