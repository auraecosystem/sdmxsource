// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRestSchemaQueryManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//  Queries for and writes the schema in the given format to the output stream
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Rest
{
    #region Using directives

    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    #endregion

    /// <summary>
    /// Queries for and writes the schema in the given format to the output stream
    /// </summary>
    public interface IRestSchemaQueryManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="schemaQuery">
        /// The schema query
        /// </param>
        /// <param name="format">
        /// the format
        /// </param>
        /// <param name="outPutStream">
        /// The output stream
        /// </param>
        void WriteSchema(IRestSchemaQuery schemaQuery, ISchemaFormat format, Stream outPutStream);

        #endregion
    }
}
