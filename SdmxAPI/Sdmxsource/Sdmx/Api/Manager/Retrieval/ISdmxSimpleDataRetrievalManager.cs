// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ISdmxSimpleDataRetrievalManager.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The SdmxSimpleDataRetrievalManager interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;

    #endregion

    /// <summary>
    ///     The SdmxSimpleDataRetrievalManager interface.
    /// </summary>
    public interface ISdmxSimpleDataRetrievalManager
    {
        /**
         * Gets a human readable identifier for this retrieval manager
         * @return
         */

        // string getName();
        #region Public Methods and Operators

        /// <summary>
        /// Runs the query given by the DataQuery - and writes the response to the DataWriterEngine
        /// </summary>
        /// <param name="dataQuery">
        /// the data query to execute
        /// </param>
        /// <param name="dataWriterEngine">
        /// to write the result of the query
        /// </param>
        void GetData(IDataQuery dataQuery, IDataWriterEngine dataWriterEngine);

        #endregion

        /**
         * Gets a constraint for the dataflow if there is one
         * @param dataflow
         * @return
         */

        // IContentConstraintObject getConstraint(IDataflowObject dataflow);

        /**
         * Gets the dataflows that this retrieval manager is hosting data for
         * @return
         */

        // Set<IDataflowObject> getFlows();
    }
}