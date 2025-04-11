// -----------------------------------------------------------------------
// <copyright file="IReferenceMetadataContainer.cs" company="EUROSTAT">
//   Date Created : 2025-04-07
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
namespace Io.Sdmx.Api.Sdmx.Model.Objects
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Refmetadata;

    /// <summary> 
    /// A container for 0 to many reference metadata reports 
    /// </summary> 
    public interface IReferenceMetadataContainer : IMetadataContainer
    {

        /// <summary> 
        /// </summary>
        /// <returns>
        /// the number of reports 
        /// </returns> 
        int ReportCount();
        //{
        //    return ReferenceMetadata.Count;
        //}

        /// <summary> 
        /// </summary>
        /// <returns>
        /// the metadata sets in this container 
        /// </returns> 
        ISet<IReportedMetadataSetObject> ReferenceMetadata { get; }

        /// <summary> 
        /// Add a metadata _set into thihs container 
        /// </summary>
        /// <param name=" metadataSet"> 
        /// </param> 
        void AddReferenceMetadata(IReportedMetadataSetObject metadataSet);

        /// <summary> 
        /// Merge the metadata sets from the given container into this one 
        /// </summary>
        /// <param name=" container"> 
        /// </param> 
        void Merge(IReferenceMetadataContainer container);
        //{
        //    if (container != null)
        //    {
        //        foreach (IReportedMetadataSetObject set in container.ReferenceMetadata)
        //        {
        //            AddReferenceMetadata(set);
        //        }
        //    }
        //}
    }

}