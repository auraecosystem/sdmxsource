// -----------------------------------------------------------------------
// <copyright file="IMappedRelationshipMutableObject.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    /// <summary>
    ///  Defines a relationship between one or more source values (in combination) which are the equivalent to one or more
    ///  target values (in combination)
    /// </summary> 
    public interface IMappedRelationshipMutableObject : IAnnotableMutableObject
    {

        /// <summary>
        ///  Reverses the source and target references and mapped codes
        ///  <br/>
        ///  <p>A set of valid targets should be provided if the representation map contains regular expressions, or substring matches as the only way to know what the
        ///  matched targets are when reversing the rule, is to know what all the possible targets can be. </p><br/>
        ///  <p><b>For Example:</b> </p>
        ///  A rule that states that the source code starts with 'UK' maps to GB can not be reversed, as GB does not map to UK.
        ///  Knowing that valid inputs are UK1, UK2 and UK3 allows the rule to be re-written as 3 distinct rules, GB=>UK1, GB=>UK2, GB-UK3.
        /// </summary>
        /// <param name=" validSources"> - optional and only required for mappings whose source code defines a substring or regular expression match.</param>  
        void ReverseMapping(ISet<string> validSources);

        /// <summary></summary>
        /// <returns>
        ///  when this mapping is valid from or null if not defined
        /// </returns> 
        string ValidFrom { get; }
        IMappedRelationshipMutableObject SetValidFrom(string period);

        /// <summary></summary>
        /// <returns>
        /// when this mapping is valid to or null if not defined   /// </returns> 
        string ValidTo { get; }
        IMappedRelationshipMutableObject SetValidTo(string period);

        /// <summary></summary>
        /// <returns>
        ///  one or more source values which map to the target, as a matched value can contain rules these are captured in the {@link IMappedValueMutableObject}
        /// </returns> 
        IList<IMappedValueMutableObject> SourceValue { get; }
        IMappedRelationshipMutableObject SetSourceValue(IList<IMappedValueMutableObject> values);

        /// <summary>
        ///  Creates, adds, and returns a new IMappedValueMutableObject
        /// </summary>
        /// <returns>
        /// </returns> 
        IMappedValueMutableObject AddSourceValue();

        /// <summary></summary>
        /// <returns>
        ///  one or more output target values mapped from the source, target values are absolute values 
        /// </returns> 
        IList<string> TargetValue { get; }

        IMappedRelationshipMutableObject SetTargetValue(IList<string> values);

        IMappedRelationshipMutableObject AddTargetValue(string value);
    }

}