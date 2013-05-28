// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataQuery.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   A DataQuery is a Schema independent representation of a DataWhere/REST query
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

    #endregion

    /// <summary>
    ///     A DataQuery is a Schema independent representation of a DataWhere/REST query
    /// </summary>
    /// <example>
    ///     A sample implementation in C# of <see cref="IDataQuery" />
    ///     <code source="..\ReUsingExamples\DataQuery\ReUsingDataQueryParsingManager.cs" lang="cs" />
    /// </example>
    public interface IDataQuery
    {
        #region Public Properties

        /// <summary>
        ///     Gets the data provider(s) that the query is for, an empty list represents ALL
        /// </summary>
        /// <value> </value>
        ISet<IDataProvider> DataProvider { get; }

        /// <summary>
        ///     Gets the detail of the query.  The detail specified whether to return just the series keys/just the data
        ///     or everything.
        ///     <p />
        ///     Defaults to FULL (everything)
        /// </summary>
        /// <value> </value>
        DataQueryDetail DataQueryDetail { get; }

        /// <summary>
        ///     Gets the Key Family (Data Structure Definition) that this query is returning data for
        /// </summary>
        /// <value> </value>
        IDataStructureObject DataStructure { get; }

        /// <summary>
        ///     Gets the Dataflow that the query is returning data for
        /// </summary>
        /// <value> </value>
        IDataflowObject Dataflow { get; }

        /// <summary>
        ///     Gets last updated date is a filter on the data meaning 'only return data that was updated after this time'
        ///     <p />
        ///     If this attribute is used, the returned message should
        ///     only include the latest version of what has changed in the database since that point in time (updates and revisions).
        ///     <p />
        ///     This should include:
        ///     <ul>
        ///         <li>Observations that have been added since the last time the query was performed (INSERT)</li>
        ///         <li>Observations that have been revised since the last time the query was performed (UPDATE)</li>
        ///         <li>Observations that have been revised since the last time the query was performed (UPDATE)</li>
        ///         <li>Observations that have been deleted since the last time the query was performed (DELETE)</li>
        ///     </ul>
        ///     If no offset is specified, default to local
        ///     <p />
        ///     Gets null if unspecified
        /// </summary>
        /// <value> </value>
        ISdmxDate LastUpdatedDate { get; }

        /// <summary>
        /// Gets the last 'n' observations, for each series key, to return as a result of a data query.  
        /// Last 'n' observations or null if unspecified
        /// </summary>
        int LastNObservations { get; }

        /// <summary>
        /// Gets the first 'n' observations, for each series key,  to return as a result of a data query.
        /// First 'n' observations or null if unspecified
        /// </summary>
        int FirstNObservations { get; }

        /// <summary>
        ///     Gets a copy of all the selection groups
        /// </summary>
        /// <value> </value>
        IList<IDataQuerySelectionGroup> SelectionGroups { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     Gets the id of the dimension to be attached at the observation level,
        ///     if not specified the returned data will be time series
        /// </summary>
        /// <returns>
        ///     The <see cref="string" /> .
        /// </returns>
        string DimensionAtObservation();

        /// <summary>
        ///     Gets a value indicating whether the query has one or more selection groups on it, false means the query is a query for all
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        bool HasSelections();

        #endregion
    }
}












































//// --------------------------------------------------------------------------------------------------------------------
//// <copyright file="IDataQuery.cs" company="EUROSTAT">
////   TODO
//// </copyright>
//// <summary>
////   A DataQuery is a Schema independent representation of a DataWhere/REST query
//// </summary>
//// --------------------------------------------------------------------------------------------------------------------

//namespace Org.Sdmxsource.Sdmx.Api.Model.Data.Query
//{
//    #region Using directives

//    using System.Collections.Generic;

//    using Org.Sdmxsource.Sdmx.Api.Model.Base;

//    #endregion

//    /// <summary>
//    ///     A DataQuery is a Schema independent representation of a DataWhere/REST query
//    /// </summary>
//    /// <example>
//    ///     A sample implementation in C# of <see cref="IDataQuery" />
//    ///     <code source="..\ReUsingExamples\DataQuery\ReUsingDataQueryParsingManager.cs" lang="cs" />
//    /// </example>
//    public interface IDataQuery
//    {
//        #region Public Properties

//        /// <summary>
//        ///     Gets last updated date is a filter on the data meaning 'only return data that was updated after this time'
//        ///     <p />
//        ///     If this attribute is used, the returned message should
//        ///     only include the latest version of what has changed in the database since that point in time (updates and revisions).
//        ///     <p />
//        ///     This should include:
//        ///     <ul>
//        ///         <li>Observations that have been added since the last time the query was performed (INSERT)</li>
//        ///         <li>Observations that have been revised since the last time the query was performed (UPDATE)</li>
//        ///         <li>Observations that have been revised since the last time the query was performed (UPDATE)</li>
//        ///         <li>Observations that have been deleted since the last time the query was performed (DELETE)</li>
//        ///     </ul>
//        ///     If no offset is specified, default to local
//        ///     <p />
//        ///     Gets null if unspecified
//        /// </summary>
//        /// <value> </value>
//        ISdmxDate LastUpdatedDate { get; }

//        /// <summary>
//        ///     Gets a copy of all the selection groups
//        /// </summary>
//        /// <value> </value>
//        IList<IDataQuerySelectionGroup> SelectionGroups { get; }

//        #endregion
//    }
//}