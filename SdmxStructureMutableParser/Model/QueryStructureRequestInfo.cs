// -----------------------------------------------------------------------
// <copyright file="QueryStructureRequestInfo.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxStructureMutableParser.
// 
//     SdmxStructureMutableParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxStructureMutableParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureMutableParser.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Estat.Sri.SdmxStructureMutableParser.Model
{
    using System.Collections.Generic;

    /// <summary>
    ///     A class that hold the SDMX v2.0 <c>QueryStructureRequest</c> information
    /// </summary>
    public class QueryStructureRequestInfo : IQueryStructureRequestInfo
    {
        #region Fields

        /// <summary>
        ///     Gets the reference collection
        /// </summary>
        private readonly IList<IReferenceInfo> _references = new List<IReferenceInfo>();

        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryStructureRequestInfo"/> class.
        /// </summary>
        public QueryStructureRequestInfo()
        {
            this.ReturnDetails = true;
        }

        #region Public Properties

        /// <summary>
        ///     Gets the references.
        /// </summary>
        public IList<IReferenceInfo> References
        {
            get
            {
                return this._references;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether references should be resolved.
        /// </summary>
        public bool ResolveReferences { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether the response should return details of the requested artefacts.
        /// </summary>
        public bool ReturnDetails { get; set; }

        #endregion
    }
}