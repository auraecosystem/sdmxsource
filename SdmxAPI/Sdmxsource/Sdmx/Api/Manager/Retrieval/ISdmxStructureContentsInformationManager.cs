// -----------------------------------------------------------------------
// <copyright file="ISdmxStructureContentsInformationManager.cs" company="EUROSTAT">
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
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;

    /// <summary>
    ///     Provides meta information about the contents of a structure source
    /// </summary>
    public interface ISdmxStructureContentsInformationManager
    {
        /// <summary>
        ///     Gets a List of AgencyMetadata objects containing information about the Agencies in the system
        /// </summary>
        IList<IAgencyMetadata> AllAgencies { get; }

        /// <summary>
        ///     Gets a list of all available languages available at this structure source
        /// </summary>
        IList<string> AllLanguages { get; }

        /// <summary>
        ///     Returns a count of maintainable structures for the given structure type and agency.
        /// </summary>
        /// <param name="agencyId">The agency to count the structures for</param>
        /// <param name="structureType">The maintainable structure type</param>
        /// <returns>A count of the number of maintainables for the given structure type and agency.</returns>
        int GetCountOfMaintainables(string agencyId, SdmxStructureType structureType);
    }
}