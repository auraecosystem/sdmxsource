// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRestStructureQueryManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//  TODO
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
    /// TODO
    /// </summary>
    public interface IRestStructureQueryManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="query">
        /// The query
        /// </param>
        /// <param name="outPutStream">
        /// The output stream
        /// </param>
        /// <param name="outputFormat">
        /// The output format
        /// </param>
        void GetStructures(IRestStructureQuery query, Stream outPutStream, IStructureFormat outputFormat);

        #endregion
    }
}
