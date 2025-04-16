// -----------------------------------------------------------------------
// <copyright file="IReportedMetadataSetMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Refmetadata
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Refmetadata;

    /// <summary> 
    /// Represents a metadata set which is reported aganist a {@link IMetadataProvisionAgreementObject} 
    /// </summary> 
    public interface IReportedMetadataSetMutableObject : IMaintainableMutableObject
    {

        /// <summary> 
        ///  Reference to the provision agreement or dataflow that this metadata set is reported against
        /// </summary>        
        IStructureReference Structure { get; }
        IReportedMetadataSetMutableObject SetStructure(IStructureReference reference);

        /// <summary> 
        ///  Target structures (optionally wildcarded) for which the report is against
        /// </summary>     
        IList<IStructureReference> Targets { get; }
        IReportedMetadataSetMutableObject SetTargets(IList<IStructureReference> targets);
        IReportedMetadataSetMutableObject AddTarget(IStructureReference target);

        /// <summary> 
        ///  List of attributes in the report 
        /// </summary>    
        IList<IReportedMetadataAttributeMutableObject> Attributes { get; }
        IReportedMetadataSetMutableObject SetAttributes(IList<IReportedMetadataAttributeMutableObject> attrs);
        IReportedMetadataSetMutableObject AddAttribute(IReportedMetadataAttributeMutableObject attr);


        /// <summary> 
        ///  Returns a representation of itself in a sdmxObject which can not be modified, modifications to the mutable sdmxObject 
        ///  after this point will not be reflected in the returned instance of the IMaintainableObject. 
        /// </summary>   
        new IReportedMetadataSetObject ImmutableInstance { get; }
    }
}