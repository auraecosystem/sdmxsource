// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructurePersistenceManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Manages the persistence of structures
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Persist
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects;

    #endregion

    /// <summary>
    ///     Manages the persistence of structures
    /// </summary>
    public interface IStructurePersistenceManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Deletes the maintainable structures in the supplied sdmxObjects
        /// </summary>
        /// <param name="sdmxObjects">SDMX objects
        /// </param>
        void DeleteStructures(ISdmxObjects sdmxObjects);

        /// <summary>
        /// Saves the maintainable structures in the supplied sdmxObjects
        /// </summary>
        /// <param name="sdmxObjects"> SDMX objects
        /// </param>
        void SaveStructures(ISdmxObjects sdmxObjects);

        #endregion
    }
}