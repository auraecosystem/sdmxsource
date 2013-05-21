// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRestDataQueryManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//  Executes the data query, and writes the response to the output stream in the format specified
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Rest
{
    #region Using directives

    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    /// Executes the data query, and writes the response to the output stream in the format specified
    /// </summary>
    public interface IRestDataQueryManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Execute the rest query, write the response out to the output stream based on the data format
        /// </summary>
        /// <param name="dataQuery">
        /// The data query
        /// </param>
        /// <param name="dataFormat">
        /// The data format
        /// </param>
        /// <param name="outPutStream">
        /// The output stream
        /// </param>
        void ExecuteQuery(IRestDataQuery dataQuery, IDataFormat dataFormat, Stream outPutStream);

        #endregion
    }
}
