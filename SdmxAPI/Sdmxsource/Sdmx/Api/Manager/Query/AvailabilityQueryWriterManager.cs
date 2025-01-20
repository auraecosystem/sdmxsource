// -----------------------------------------------------------------------
// <copyright file="IAvailabilityQueryWriterManager.cs" company="EUROSTAT">
//   Date Created : 2025-01-08
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Query.Common
{

    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    public interface IAvailabilityQueryWriterManager
    {

        /// <summary> 
        /// Builds an availability query in the requested format      
        /// </summary>
        /// <typeparam name="T"> The type of writer to use. E.g. a StringBuilder or URL Builder for REST and XmlWriter for SOAP </typeparam>
        /// <param name=" availableConstraintQuery">  The query to build a representation of </param>
        /// <param name="availabilityQueryFormat">  The required format </param> 
        void WriteAvailabilityQuery<T>(IAvailableConstraintQueryWithComponentFilters availableConstraintQuery, IAvailabilityQueryWithWriterFormat<T> availabilityQueryFormat);
    }

}