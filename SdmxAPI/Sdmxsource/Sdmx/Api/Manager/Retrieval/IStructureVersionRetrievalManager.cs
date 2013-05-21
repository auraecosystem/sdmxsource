// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureVersionRetrievalManager.cs" company="EUROSTAT">
// TODO
// </copyright>
// <summary>
// Provides methods for retrieving beans where version information is the key criteria
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    /// Provides methods for retrieving beans where version information is the key criteria
    /// </summary>
    public interface IStructureVersionRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Returns the latest version of the maintainable for the given maintainable input
        /// </summary>
        /// <param name="maintainableBean">
        /// The maintainable
        /// </param>
        /// <returns>
        /// The latest version of the maintainable
        /// </returns>
        IMaintainableObject GetLatest(IMaintainableObject maintainableBean);

        #endregion
    }
}
