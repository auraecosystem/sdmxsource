// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataSourceMutableObject.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The DataSourceMutableObject interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    using System;

    /// <summary>
    ///     The DataSourceMutableObject interface.
    /// </summary>
    public interface IDataSourceMutableObject : IMutableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets or sets the data url.
        /// </summary>
         Uri DataUrl { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether rest datasource.
        /// </summary>
        bool RESTDatasource { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether simple datasource.
        /// </summary>
        bool SimpleDatasource { get; set; }

        /// <summary>
        ///     Gets or sets the wadl url.
        /// </summary>
         Uri WADLUrl { get; set; }

        /// <summary>
        ///     Gets or sets the wsdl url.
        /// </summary>
         Uri WSDLUrl { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether web service datasource.
        /// </summary>
        bool WebServiceDatasource { get; set; }

        #endregion
    }
}