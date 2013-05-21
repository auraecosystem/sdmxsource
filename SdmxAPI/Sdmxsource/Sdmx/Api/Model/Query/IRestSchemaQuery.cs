// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRestSchemaQuery.cs" company="EUROSTAT">
// TODO
// </copyright>
// <summary>
//   Represents a query for Maintainable Structure(s) and maps to the SDMX REST query
//   @author Matt Nelson
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Query
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    /// Defines a schema query that contains information defined by the RESTful API
    /// </summary>
    public interface IRestSchemaQuery : IDisposable
    {
        #region Public Methods and Operators

        /// <summary>
        /// Returns the reference to the structure the query is for, this can be:
        /// <ul>
        ///  <li>Data Structure</li>
        ///  <li>Dataflow</li>
        ///  <li>Provision Agreement</li>
        /// </summary>
        /// <returns>
        /// The reference
        /// </returns>
        IStructureReference GetReference();

        /// <summary>
        /// Returns the dimension at observation
        /// </summary>
        /// <returns>
        /// The dimension
        /// </returns>
        string GetDimAtObs();

        /// <summary>
        /// For cross-sectional data validation, indicates whether observations are strongly typed
        /// </summary>
        /// <returns>
        /// The boolean
        /// </returns>
        bool IsExplicitMeasure();

        #endregion
    }
}
