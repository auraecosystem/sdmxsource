// -----------------------------------------------------------------------
// <copyright file="DataSourceMutableCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
    /// <summary>
    ///     The data source mutable core.
    /// </summary>
    [Serializable]
    public class DataSourceMutableCore : MutableCore, IDataSourceMutableObject
    {
        /// <summary>
        ///     The data url.
        /// </summary>
        private Uri _dataUrl;

        /// <summary>
        ///     The is rest datasource.
        /// </summary>
        private bool _isRestDatasource;

        /// <summary>
        ///     The is simple datasource.
        /// </summary>
        private bool _isSimpleDatasource;

        /// <summary>
        ///     The is web service datasource.
        /// </summary>
        private bool _isWebServiceDatasource;

        /// <summary>
        ///     The wadl url.
        /// </summary>
        private Uri _wadlUrl;

        /// <summary>
        ///     The wsdl url.
        /// </summary>
        private Uri _wsdlUrl;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataSourceMutableCore" /> class.
        /// </summary>
        public DataSourceMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Datasource))
        {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM IMMUTABLE OBJECT                 //////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataSourceMutableCore" /> class.
        /// </summary>
        /// <param name="datasource">
        ///     The idatasource.
        /// </param>
        public DataSourceMutableCore(IDataSource datasource)
            : base(datasource)
        {
            if (datasource.DataUrl != null)
            {
                _dataUrl = datasource.DataUrl;
            }

            if (datasource.WsdlUrl != null)
            {
                _wsdlUrl = datasource.WsdlUrl;
            }

            if (datasource.WadlUrl != null)
            {
                _wadlUrl = datasource.WadlUrl;
            }

            _isRestDatasource = datasource.RESTDatasource;
            _isSimpleDatasource = datasource.SimpleDatasource;
            _isWebServiceDatasource = datasource.WebServiceDatasource;
        }

        /// <summary>
        ///     Gets or sets the data url.
        /// </summary>
        public virtual Uri DataUrl
        {
            get
            {
                return _dataUrl;
            }

            set
            {
                _dataUrl = value;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether rest datasource.
        /// </summary>
        public virtual bool RESTDatasource
        {
            get
            {
                return _isRestDatasource;
            }

            set
            {
                _isRestDatasource = value;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether simple datasource.
        /// </summary>
        public virtual bool SimpleDatasource
        {
            get
            {
                return _isSimpleDatasource;
            }

            set
            {
                _isSimpleDatasource = value;
            }
        }

        /// <summary>
        ///     Gets or sets the wadl url.
        /// </summary>
        public virtual Uri WADLUrl
        {
            get
            {
                return _wadlUrl;
            }

            set
            {
                _wadlUrl = value;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether web service datasource.
        /// </summary>
        public virtual bool WebServiceDatasource
        {
            get
            {
                return _isWebServiceDatasource;
            }

            set
            {
                _isWebServiceDatasource = value;
            }
        }

        /// <summary>
        ///     Gets or sets the wsdl url.
        /// </summary>
        public virtual Uri WSDLUrl
        {
            get
            {
                return _wsdlUrl;
            }

            set
            {
                _wsdlUrl = value;
            }
        }
    }
}