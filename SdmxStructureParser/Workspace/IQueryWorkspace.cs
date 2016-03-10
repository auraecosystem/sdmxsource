// -----------------------------------------------------------------------
// <copyright file="IQueryWorkspace.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Workspace
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;

    // JAVADOC missing

    /// <summary>
    ///     The QueryWorkspace interface.
    /// </summary>
    public interface IQueryWorkspace
    {
        /// <summary>
        ///     Gets a ComplexStructureQuery
        /// </summary>
        IComplexStructureQuery ComplexStructureQuery { get; }

        /// <summary>
        ///     Gets a list of provision references
        /// </summary>
        IStructureReference ProvisionReferences { get; }

        /// <summary>
        ///     Gets a list of registration references
        /// </summary>
        IStructureReference RegistrationReferences { get; }

        /// <summary>
        ///     Gets a value indicating whether the structure references should be resolved.
        ///     true if structure references should be resolved
        /// </summary>
        bool ResolveReferences { get; }

        /// <summary>
        ///     Gets a list of simple queries, these are queries by agency id, maintainable id version and id.
        ///     <p />
        ///     More complex queries such as query for DSD by dimension concept are not returned from this method call.
        /// </summary>
        IList<IStructureReference> SimpleStructureQueries { get; }

        /// <summary>
        ///     Gets a value indicating whether getProvisionReferences() returns a not null object
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool HasProvisionQueries();

        /// <summary>
        ///     Gets a value indicating whether getRegistrationReferences() returns a not null object
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool HasRegistrationQueries();

        /// <summary>
        ///     Gets a value indicating whether getSimpleStructureQueries() returns a list of 1 or more
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool HasStructureQueries();
    }
}