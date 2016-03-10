// -----------------------------------------------------------------------
// <copyright file="IProvisionRetrievalManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     Manages the retrieval of provision agreements using simple reference of structures that directly reference a
    ///     provision
    /// </summary>
    public interface IProvisionRetrievalManager
    {
        /// <summary>
        ///     Gets the provision agreement that the registration is referencing
        /// </summary>
        /// <param name="registration">
        ///     The Registration Object
        /// </param>
        /// <returns>
        ///     The <see cref="IProvisionAgreementObject" /> .
        /// </returns>
        IProvisionAgreementObject GetProvision(IRegistrationObject registration);

        /// <summary>
        ///     Gets a list of provisions that match the structure reference.
        ///     <p />
        ///     The structure reference can either be referencing a Provision structure, a Data or MetadataFlow, or a DataProvider.
        /// </summary>
        /// <param name="provisionRef">
        ///     The provision Ref.
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{IProvisionAgreementObject}" /> .
        /// </returns>
        ISet<IProvisionAgreementObject> GetProvisions(IStructureReference provisionRef);

        /// <summary>
        ///     Gets all the provision Agreements that are referencing the given dataflow
        /// </summary>
        /// <param name="dataflow">
        ///     Dataflow Object
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{IProvisionAgreementObject}" /> .
        /// </returns>
        ISet<IProvisionAgreementObject> GetProvisions(IDataflowObject dataflow);

        /// <summary>
        ///     Gets all the provision Agreements that are referencing the given metadataflow
        /// </summary>
        /// <param name="metadataflow">
        ///     The metadataflow.
        /// </param>
        /// <returns>
        ///     The <see cref="ISet{IProvisionAgreementObject}" /> .
        /// </returns>
        ISet<IProvisionAgreementObject> GetProvisions(IMetadataFlow metadataflow);
    }
}