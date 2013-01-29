// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISdmxDataRetrievalManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Manages the retrieval of data based on data queries
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;

    #endregion

    /// <summary>
    ///     Manages the retrieval of data based on data queries
    /// </summary>
    public interface ISdmxDataRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Writes the data to the output stream in the specified format
        /// </summary>
        /// <param name="dataQuery">Data query
        /// </param>
        /// <param name="responseFormat">Data type
        /// </param>
        /// <param name="xout">
        /// The xout.
        /// </param>
        void GetData(IDataQuery dataQuery, DataType responseFormat, Stream xout);

        /// <summary>
        /// Queries for data and returns a DataReaderEngine to read the data
        /// </summary>
        /// <param name="dataQuery">>Data query
        /// </param>
        /// <returns>
        /// The <see cref="IDataReaderEngine"/> .
        /// </returns>
        IDataReaderEngine GetData(IDataQuery dataQuery);

        #endregion
    }
}