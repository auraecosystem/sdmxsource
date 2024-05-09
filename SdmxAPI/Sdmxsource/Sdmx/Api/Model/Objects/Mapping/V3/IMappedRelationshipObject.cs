// -----------------------------------------------------------------------
// <copyright file="IMappedRelationshipObject.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///  Properties as reported in the Diff 
    /// </summary> 
    public enum MappedRelationshipProperties
    {
        [Description("Source Value")]
        SourceValue,

        [Description("Validity Period")]
        ValidityPeriod,

        [Description("Target Value")]
        TargetValue
    }


    /// <summary>  
    ///  Defines a relationship between one or more source values (in combination) which are the equivalent to one or more  
    ///  target values (in combination)
    /// </summary> 
    public interface IMappedRelationshipObject : IAnnotableObject
    {

          
        /// <summary>   /// Returns the validity period (valid from and to dates) for this mapping, not null (SdmxPeriod for AllPeriods (no start or end date) returned to indicate all periods)   /// </summary>
        /// <returns>
        ///   /// </returns> 
        ISdmxPeriod ValidityPeriod { get; }

        /// <summary>   /// </summary>
        /// <returns>
        /// position in the list of mapped relationships   /// </returns> 
        int Position { get; }

        /// <summary>
        /// Returns true if there is a the validity period
        ///  default ValidityPeriod != null
        /// </summary>
        /// <returns>
        ///  </returns> 
        bool HasValidityPeriod { get; }


        /// <summary>   /// </summary>
        /// <returns>
        /// one or more source values which map to the target, as a matched value can contain rules these are captured in the {@link IMappedValueObject}   /// </returns> 
        IList<IMappedValueObject> SourceValue { get; }

        /// <summary>   /// </summary>
        /// <returns>
        /// one or more output target values mapped from the source, target values are absolute values   /// </returns> 
        IList<string> TargetValue { get; }
    }

}
