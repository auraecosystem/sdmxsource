// -----------------------------------------------------------------------
// <copyright file="IReportedMetadataSetObject.cs" company="EUROSTAT">
//   Date Created : 2025-04-04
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Refmetadata
{
    using System;
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Refmetadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary> 
    /// Represents a metadata set which is reported against a {@link IMetadataProvisionAgreementObject} 
    /// </summary> 
    public interface IReportedMetadataSetObject : IMaintainableObject
    {

        /// <summary> 
        /// </summary>
        /// <returns>
        /// reference to the provision agreement or dataflow that this metadata set is reported against 
        /// </returns> 
        ICrossReference Structure { get; }

        /// <summary> 
        /// </summary>
        /// <returns>
        /// target structures (optionally wildcarded) for which the report is against 
        /// </returns> 
        IList<IStructureReference> Targets { get; }

        /// <summary> 
        /// </summary>
        /// <returns>
        /// list of attributes in the report 
        /// </returns> 
        IList<IReportedMetadataAttributeObject> Attributes { get; }


        /// <summary> 
        /// Returns a representation of itself in a sdmxObject which can be modified, modifications to the mutable sdmxObject 
        /// are not reflected in the instance of the IMaintainableObject. 
        /// </summary>
        /// <returns>
        /// 
        /// </returns> 
        new IReportedMetadataSetMutableObject MutableInstance { get; }

        //NOTE SDMXSOURCE_SDMXCORE CHANGE: no completeStub parameter in sdmxsource interface
        /// <summary>
        ///   Gets a stub reference of itself.
        ///     <p />
        ///     A stub Object only contains Maintainable and Identifiable Attributes, not the composite Objects that are
        ///     contained within the Maintainable
        /// </summary>
        /// <param name="actualLocation"></param>
        /// <param name="isServiceUrl"></param>
        /// <returns></returns>
        new IReportedMetadataSetObject GetStub(Uri actualLocation, bool isServiceUrl);

    }
}