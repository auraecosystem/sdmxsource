// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataSource.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   Describes the location and type of DataSsource
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    #endregion

    /// <summary>
    ///     Describes the location and type of DataSsource
    /// </summary>
    public interface IDataSource : ISdmxStructure
    {
        #region Public Properties

        /// <summary>
        ///     Gets the Uri of the datasource, this can never be null
        /// </summary>
        /// <value> </value>
        Uri DataUrl { get; }

        /// <summary>
        ///     Gets a value indicating whether the the getDataUrl() is pointing at a REST web service
        /// </summary>
        /// <value> </value>
        bool RESTDatasource { get; }

        /// <summary>
        ///     Gets a value indicating whether the the getDataUrl() is pointing at a file location
        /// </summary>
        /// <value> </value>
        bool SimpleDatasource { get; }

        /// <summary>
        ///     Gets the Uri of the WSDL - will return null if no WSDL location has been defined
        /// </summary>
        /// <value> </value>
        Uri WsdlUrl { get; }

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

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     Gets a mutable version of this agencySchemeMutableObject instance
        /// </summary>
        /// <returns>
        ///     The <see cref="IDataSourceMutableObject" /> .
        /// </returns>
        IDataSourceMutableObject CreateMutableInstance();

        #endregion
    }
}