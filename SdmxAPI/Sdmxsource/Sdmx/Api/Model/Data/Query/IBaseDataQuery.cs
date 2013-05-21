// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IBaseDataQuery.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Base interface for both standard and complex data queries
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    #endregion

    /// <summary>
    /// Base interface for both standard and complex data queries
    /// </summary>
    public interface IBaseDataQuery : IDisposable
    {
        #region Public Methods and Operators

        /// <summary>
        /// Returns the id of the dimension to be attached at the observation level, 
        /// if not specified the returned data will be time series.
        /// </summary>
        /// <returns>
        /// The id
        /// </returns>
        string DimensionAtObservation();

        /// <summary>
        /// Returns true if this query has one or more selection groups on it, false means the query is a query for all.
        /// </summary>
        /// <returns>
        /// The boolean
        /// </returns>
        bool HasSelections();

        /// <summary>
        /// Returns the Key Family (Data Structure Definition) that this query is returning data for.
        /// </summary>
        /// <returns>
        /// The Key Family
        /// </returns>
        IDataStructureObject GetDataStructure();

        /// <summary>
        /// Returns the Dataflow that the query is returning data for.
        /// </summary>
        /// <returns>
        /// The Dataflow
        /// </returns>
        IDataflowObject GetDataflow();

        /// <summary>
        /// Returns the data provider(s) that the query is for, an empty list represents ALL
        /// </summary>
        /// <returns>
        /// The data provider(s)
        /// </returns>
        ISet<IDataProvider> GetDataProvider();

        /// <summary>
        /// Returns the last 'n' observations, for each series key, to return as a result of a data query.
        /// </summary>
        /// <returns>
        /// Last 'n' observations or null if unspecified
        /// </returns>
        int GetLastNObservations();
        
        /// <summary>
        /// Returns the first 'n' observations, for each series key,  to return as a result of a data query.
        /// </summary>
        /// <returns>
        /// First 'n' observations or null if unspecified
        /// </returns>
        int GetFirstNObservations();
        
        /// <summary>
        /// Returns the detail of the query.  The detail specifies whether to return just the series keys, just the data or everything.  
        /// <p/>
        /// Defaults to FULL (everything)
        /// </summary>
        /// <returns>
        /// The detail of the query
        /// </returns>
        DataQueryDetail GetDataQueryDetail();

        #endregion
    }
}
