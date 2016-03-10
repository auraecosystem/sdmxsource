// -----------------------------------------------------------------------
// <copyright file="IQueryParsingManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing
{
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Structureparser.Workspace;

    /// <summary>
    ///     The QueryParsingManager interface.
    /// </summary>
    /// <example>
    ///     A sample implementation in C# of <see cref="IQueryParsingManager" />.
    ///     <code source="..\ReUsingExamples\StructureQuery\ReUsingQueryParsingManager.cs" lang="cs" />
    /// </example>
    public interface IQueryParsingManager
    {
        /// <summary>
        ///     Processes the SDMX at the given URI and returns a workspace containing the information on what was being queried.
        ///     <p />
        ///     The Query parsing manager processes queries that are in a RegistryInterface document, this includes queries for
        ///     Provisions, Registrations and Structures.  It also processes Queries that are in a QueryMessage document
        /// </summary>
        /// <param name="dataLocation">
        ///     The SDMX URI
        /// </param>
        /// <returns>
        ///     The <see cref="IQueryWorkspace" />.
        /// </returns>
        IQueryWorkspace ParseQueries(IReadableDataLocation dataLocation);
    }
}