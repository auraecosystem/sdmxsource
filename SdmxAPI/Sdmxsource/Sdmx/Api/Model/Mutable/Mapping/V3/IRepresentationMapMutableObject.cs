// -----------------------------------------------------------------------
// <copyright file="IRepresentationMapMutableObject.cs" company="EUROSTAT">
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

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping.V3
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping.V3;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    /// <summary> 
    ///  Represents a SDMX v3.0 representation map, where source and target can be one of the following:
    ///  <ul>  
    ///   <li>Codelist</li> 
    ///   <li>Valuelist</li> 
    ///   <li>Free Text</li>
    ///  </ul>
    ///  <p/> 
    ///   The source and target can be mixed types allowing for Csodelists to map to free text for example.<p/>
    ///   SDMX v2.1 and lower only supports Codelist to Codelist mapping (via a structure called the CodelistMap)
    ///  </summary> 
    public interface IRepresentationMapMutableObject : IMaintainableMutableObject
    {

        /// <summary>
        ///  Reverses the source and target references and mapped codes<br/> 
        ///  <p>A set of valid targets should be provided if the representation map contains regular expressions, or substring matches as the only way to know what the
        ///  matched targets are when reversing the rule, is to know what all the possible targets can be.  </p><br/>
        ///  <p><b>For Example:</b> </p>  
        ///  A rule that states that the source code starts with 'UK' maps to GB can not be reversed, as GB does not map to UK.
        ///  Knowing that valid inputs are UK1, UK2 and UK3 allows the rule to be re-written as 3 distinct rules, GB=>UK1, GB=>UK2, GB-UK3.</summary>
        /// <param name=" validSources"> - optional and only required for mappings whose source code defines a substring or regular expression match.</param>
        /// <returns>
        /// </returns>  
        IRepresentationMapMutableObject ReverseMapping(ISet<string> validSources);

        /// <summary>
        ///  Returns a representation of itself in a sdmxObject which can not be modified, modifications to the mutable sdmxObject
        ///  after this point will not be reflected in the returned instance of the IMaintainableObject. 
        ///  </summary>
        /// <returns>
        /// </returns> 
        new IRepresentationMapObject ImmutableInstance { get; }

        /// <summary>
        /// </summary>
        /// <returns>
        ///  a Cross Reference to either a Codelist or Valuelist, a null response indicates that the source is free text
        /// </returns> 
        IList<IRepresentationMapRefMutableObject> SourceRef { get; }
        IRepresentationMapMutableObject SetSourceRef(IList<IRepresentationMapRefMutableObject> reference);
        IRepresentationMapMutableObject AddSourceRef(IStructureReference reference);
        IRepresentationMapMutableObject AddSourceRef(TextType reference);

        /// <summary>
        /// </summary>
        /// <returns>
        ///  a Cross Reference to either a Codelist or Valuelist, a null response indicates that the target is free text
        /// </returns> 
        IList<IRepresentationMapRefMutableObject> TargetRef { get; }
        IRepresentationMapMutableObject SetTargetRef(IList<IRepresentationMapRefMutableObject> reference);
        IRepresentationMapMutableObject AddTargetRef(IStructureReference reference);
        IRepresentationMapMutableObject AddTargetRef(TextType reference);

        /// <summary>
        /// </summary>
        /// <returns>
        ///  immutable list of mapped values, or an empty list if no mapped values exist
        /// </returns> 
        IList<IMappedRelationshipMutableObject> MappedValues { get; }

        IRepresentationMapMutableObject SetMappedValues(IList<IMappedRelationshipMutableObject> values);

        /// <summary>
        ///  Creates, adds, and returns a new IMappedRelationshipMutableObject
        /// </summary>
        /// <returns>
        /// </returns> 
        IMappedRelationshipMutableObject AddMappedRelationship();

    }

}