// -----------------------------------------------------------------------
// <copyright file="IOrganisationRetrievalManager.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     Used to retrieve Organizations
    /// </summary>
    public interface IOrganisationRetrievalManager
    {
        /// <summary>
        ///     Gets the agency with the given id
        /// </summary>
        /// <param name="agencyId">
        ///     a period separated agency id, where the periods are used to define sub Agencies
        /// </param>
        /// <returns>
        ///     DataProvider, or null if one can not be found with the given reference parameters
        /// </returns>
        IAgency GetAgency(string agencyId);

        /// <summary>
        ///     Gets the data consumer belonging to the given agency, with the given id
        /// </summary>
        /// <param name="agencyId">
        ///     a period separated agency id, where the periods are used to define sub Agencies
        /// </param>
        /// <param name="id">
        ///     id of the data provider to return
        /// </param>
        /// <returns>
        ///     DataProvider, or null if one can not be found with the given reference parameters
        /// </returns>
        IDataConsumer GetDataConsumerObject(string agencyId, string id);

        /// <summary>
        ///     Gets the data provider belonging to the given agency, with the given id
        /// </summary>
        /// <param name="agencyId">
        ///     a period separated agency id, where the periods are used to define sub Agencies
        /// </param>
        /// <param name="id">
        ///     id of the data provider to return
        /// </param>
        /// <returns>
        ///     DataProvider, or null if one can not be found with the given reference parameters
        /// </returns>
        IDataProvider GetDataProvider(string agencyId, string id);
    }
}