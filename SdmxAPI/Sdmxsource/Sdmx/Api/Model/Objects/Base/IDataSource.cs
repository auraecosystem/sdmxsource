// -----------------------------------------------------------------------
// <copyright file="IDataSource.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     Describes the location and type of Data source
    /// </summary>
    public interface IDataSource : ISdmxStructure
    {
        /// <summary>
        /// Gets the Uri of the data source, this can never be null
        /// </summary>
        /// <value>
        /// The data URL.
        /// </value>
        Uri DataUrl { get; }

        /// <summary>
        /// Gets a value indicating whether the the getDataUrl() is pointing at a REST web service
        /// </summary>
        /// <value>
        ///   <c>true</c> if [rest data source]; otherwise, <c>false</c>.
        /// </value>
        bool RESTDatasource { get; }

        /// <summary>
        ///     Gets a value indicating whether the the getDataUrl() is pointing at a file location
        /// </summary>
        /// <value> </value>
        bool SimpleDatasource { get; }

        /// <summary>
        ///     Gets the WADL Uri - will return null if no WADL location has been defined
        /// </summary>
        /// <value> </value>
        Uri WadlUrl { get; }

        /// <summary>
        ///     Gets a value indicating whether the the getDataUrl() is pointing at a SOAP web service
        /// </summary>
        /// <value> </value>
        bool WebServiceDatasource { get; }

        /// <summary>
        ///     Gets the Uri of the WSDL - will return null if no WSDL location has been defined
        /// </summary>
        /// <value> </value>
        Uri WsdlUrl { get; }

        /// <summary>
        ///     Gets a mutable version of this agencySchemeMutableObject instance
        /// </summary>
        /// <returns>
        ///     The <see cref="IDataSourceMutableObject" /> .
        /// </returns>
        IDataSourceMutableObject CreateMutableInstance();
    }
}