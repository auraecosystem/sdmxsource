// -----------------------------------------------------------------------
// <copyright file="ISdmxStructureContentsInformationManager.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;

    /// <summary>
    /// Provides meta information about the contents of a structure source
    /// </summary>
    public interface ISdmxStructureContentsInformationManager
    {
        /// <summary>
        /// Returns a count of maintainable structures for the given structure type and agency.
        /// </summary>
        /// <param name="agencyId">The agency to count the structures for</param>
        /// <param name="structureType">The maintainable structure type</param>
        /// <returns>A count of the number of maintainables for the given structure type and agency.</returns>
        int GetCountOfMaintainables(String agencyId, SdmxStructureType structureType);

        /// <summary>
        /// Gets a list of all available languages available at this structure source
        /// </summary>
        IList<string> Alllanguages { get; }
        
        /// <summary>
        /// Gets a List of AgencyMetadata objects containing information about the Agencies in the system
        /// </summary>
        IList<IAgencyMetadata> AllAgencies { get; }
    }
}
