// -----------------------------------------------------------------------
// <copyright file="IReportedMetadataAttributeMutableObject.cs" company="EUROSTAT">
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

    /// <summary> 
    /// represents a metadata attribute which has been reproted against a metadata set 
    /// </summary> 
    public interface IReportedMetadataAttributeMutableObject : IIdentifiableMutableObject
    {

        /// <summary> 
        ///   nullable - list of simple values, mutually exclusive with get structured value 
        /// </summary>      
        string Value { get; }
        IReportedMetadataAttributeMutableObject SetValue(string value);

        /// <summary> 
        ///   nullable - list of structured values, mutually exclusive with get value 
        /// </summary>      
        ITextTypeMutableObject StructuredValues { get; }
        IReportedMetadataAttributeMutableObject SetStructuredValues(ITextTypeMutableObject values);
        IReportedMetadataAttributeMutableObject AddStructuredValue(string locale, string text);


        /// <summary> 
        ///   not null - any child attributes of this attribute 
        /// </summary>     
        IList<IReportedMetadataAttributeMutableObject> Attributes { get; }
        IReportedMetadataAttributeMutableObject SetAttributes(IList<IReportedMetadataAttributeMutableObject> attributes);
        IReportedMetadataAttributeMutableObject AddAttribute(IReportedMetadataAttributeMutableObject attribute);

    }
}