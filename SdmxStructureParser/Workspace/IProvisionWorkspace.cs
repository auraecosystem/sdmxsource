// -----------------------------------------------------------------------
// <copyright file="IProvisionWorkspace.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    /// <summary>
    ///     The provision workspace holds reference to provision agreements, and can also contain the cross referenced
    ///     structures.
    /// </summary>
    public interface IProvisionWorkspace
    {
        /// <summary>
        ///     Gets a list of provision agreements in the workspace
        /// </summary>
        /// <value></value>
        IList<IProvisionAgreementObject> Provisions { get; }

        /// <summary>
        ///     Gets a value indicating whether this workspace was built with all the cross references
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        bool ContainsCrossReferences();

        /// <summary>
        ///     Gets the flow references for the provision
        /// </summary>
        /// <param name="provision">
        ///     The provision.
        /// </param>
        /// <returns>
        ///     The <see cref="IMaintainableObject" />.
        /// </returns>
        IMaintainableObject GetFlowReference(IProvisionAgreementObject provision);

        /// <summary>
        ///     Gets the data provider references for the provision
        /// </summary>
        /// <param name="provision">
        ///     The provision.
        /// </param>
        /// <returns>
        ///     The <see cref="IDataProvider" />.
        /// </returns>
        IDataProvider GetProviderReference(IProvisionAgreementObject provision);
    }
}