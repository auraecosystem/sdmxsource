// -----------------------------------------------------------------------
// <copyright file="IDataSourceMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    using System;

    /// <summary>
    ///     The DataSourceMutableObject interface.
    /// </summary>
    public interface IDataSourceMutableObject : IMutableObject
    {
        /// <summary>
        ///     Gets or sets the data url.
        /// </summary>
        Uri DataUrl { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether rest data source.
        /// </summary>
        bool RESTDatasource { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether simple data source.
        /// </summary>
        bool SimpleDatasource { get; set; }

        /// <summary>
        ///     Gets or sets the WADL url.
        /// </summary>
        Uri WADLUrl { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether web service data source.
        /// </summary>
        bool WebServiceDatasource { get; set; }

        /// <summary>
        ///     Gets or sets the WSDL url.
        /// </summary>
        Uri WSDLUrl { get; set; }
    }
}