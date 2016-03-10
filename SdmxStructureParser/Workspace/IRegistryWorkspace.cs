// -----------------------------------------------------------------------
// <copyright file="IRegistryWorkspace.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model;

    /// <summary>
    ///     The structure workspace holds reference to a SubmitRegistryRequest document,
    ///     the contents of this document can be Structures, Registrations or Provisions
    /// </summary>
    public interface IRegistryWorkspace
    {
        /// <summary>
        ///     Gets the provision workspace for this workspace
        /// </summary>
        IProvisionWorkspace ProvisionWorkspace { get; }

        /// <summary>
        ///     Gets the registration workspace for this workspace
        /// </summary>
        IRegistrationWorkspace RegistrationWorkspace { get; }

        /// <summary>
        ///     Gets the structure workspace for this workspace
        /// </summary>
        IStructureWorkspace StructureWorkspace { get; }

        /// <summary>
        ///     Returns true if getProvisionWorkspace() returns a not null object
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool HasProvisionWorkspace();

        /// <summary>
        ///     Returns true if getRegistrationWorkspace() returns a not null object
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool HasRegitrationWorkspace();

        /// <summary>
        ///     Returns true if getStructureWorkspace() returns a not null object
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool HasStructureWorkspace();
    }
}