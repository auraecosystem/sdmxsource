// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ResolveCrossReferences.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Flag options for handling Cross References
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model
{
    /// <summary>
    ///     Flag options for handling Cross References
    /// </summary>
    public enum ResolveCrossReferences
    {
        /// <summary>
        ///     DO NOT RESOLVE CROSS REFERENCES
        /// </summary>
        DoNotResolve, 

        /// <summary>
        ///     RESOLVE CROSS REFERENCES INCLUDING AGENCIES
        /// </summary>
        ResolveAll, 

        /// <summary>
        ///     RESOLVE CROSS REFERENCES EXCLUDING AGENCIES
        /// </summary>
        ResolveExcludeAgencies
    }
}