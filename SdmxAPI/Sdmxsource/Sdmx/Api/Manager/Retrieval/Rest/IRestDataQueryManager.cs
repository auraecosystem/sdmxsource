// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IRestDataQueryManager.cs" company="EUROSTAT">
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
//  Executes the data query, and writes the response to the output stream in the format specified
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Rest
{
    #region Using directives

    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    #endregion

    /// <summary>
    /// Executes the data query, and writes the response to the output stream in the format specified
    /// </summary>
    public interface IRestDataQueryManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Execute the rest query, write the response out to the output stream based on the data format
        /// </summary>
        /// <param name="dataQuery">
        /// The data query
        /// </param>
        /// <param name="dataFormat">
        /// The data format
        /// </param>
        /// <param name="outPutStream">
        /// The output stream
        /// </param>
        void ExecuteQuery(IRestDataQuery dataQuery, IDataFormat dataFormat, Stream outPutStream);

        #endregion
    }
}
