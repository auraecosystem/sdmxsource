// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StructureQueryDetail.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   For a 2.1 REST structure query, this represents the detail parameter
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    /// <summary>
    ///     For a 2.1 REST structure query, this represents the detail parameter
    /// </summary>
    public enum StructureQueryDetail
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0, 

        /// <summary>
        ///     The full.
        /// </summary>
        Full, 

        /// <summary>
        ///     The all stubs.
        /// </summary>
        AllStubs, 

        /// <summary>
        ///     The referenced stubs.
        /// </summary>
        ReferencedStubs

        // TODODODODODODOD ********
    }
}