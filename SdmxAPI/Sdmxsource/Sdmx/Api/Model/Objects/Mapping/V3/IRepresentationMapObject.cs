// -----------------------------------------------------------------------
// <copyright file="IRepresentationMapObject.cs" company="EUROSTAT">
//   Date Created : 2013-05-09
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary> 
    ///  Properties as reported in the Diff
    /// </summary>
    public enum RepresentationMapProperties
    {
        [Description("Source References")]
        SourceReferences,

        [Description("Target References")]
        TargetReferences,

        [Description("Mapped Values")]
        MappedValues,
    }

    /// <summary> 
    ///  Represents a SDMX v3.0 representation map, where source and target can be one of the following:  
    /// <ul> 
    ///  <li>Codelist</li> 
    ///  <li>Valuelist</li>  
    ///  <li>Free Text</li>  
    /// </ul> 
    /// <p/> The source and target can be mixed types allowing for Codelists to map to free text for example.<p/>
    ///  SDMX v2.1 and lower only supports Codelist to Codelist mapping (via a structure called the CodelistMap)
    /// </summary> 
    /// 
    public interface IRepresentationMapObject : IMaintainableObject
    {       
        /// <summary>
        /// </summary>
        /// <returns>
        ///  a list of Cross References to either a Codelist or Valuelist, a null response indicates that the source is free text 
        /// </returns> 
        IList<IRepresentationMapRefObject> SourceRef { get; }

        /// <summary>
        /// </summary>
        /// <returns>
        ///  a list of Cross References to either a Codelist or Valuelist, a null response indicates that the target is free text
        /// </returns> 
        IList<IRepresentationMapRefObject> TargetRef { get; }

        /// <summary>
        /// </summary>
        /// <returns>
        ///  immutable list of mapped values, or an empty list if no mapped values exist 
        /// </returns> 
        IList<IMappedRelationshipObject> MappedValues { get; }

        /// <summary>
        ///  Returns a representation of itself in a sdmxObject which can be modified, modifications to the mutable sdmxObject
        ///  are not reflected in the instance of the IMaintainableObject.
        ///  </summary>
        /// <returns>
        /// </returns> 
        //IRepresentationMapMutableObject MutableInstance { get; }

    }

}
