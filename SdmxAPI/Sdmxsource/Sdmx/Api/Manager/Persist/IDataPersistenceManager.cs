// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataPersistenceManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Manages the persistence of data obtained from a DataReaderEngine
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Persist
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Engine;

    #endregion

    /// <summary>
    ///     Manages the persistence of data obtained from a DataReaderEngine
    /// </summary>
    public interface IDataPersistenceManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Persists the data obtainable from the DataReaderEngine
        /// </summary>
        /// <param name="dataReader">
        /// - the reader to read the data in
        /// </param>
        void Persist(IDataReaderEngine dataReader);

        #endregion
    }
}