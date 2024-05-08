// -----------------------------------------------------------------------
// <copyright file="IStructureMapV3Object.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-24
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
using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Time;

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping
{
    /// <summary>
    /// Describes a mapping relationship between two Dataflows or data structures(DSDs). 
    /// Ultimatley the mapping rules defined for the DSD, even if the structure map is in the context of a Dataflow.
    /// </summary>
    public interface IStructureMapV3Object : IMaintainableObject
    {

        /// <summary>
        /// Gets an immutable map of component ID to fixed output values which are true for every mapping.
        /// </summary>
        /// <returns>Immutable map of component ID to fixed output values</returns>
        Dictionary<string, string> FixedOutputs { get; }

        /// <summary>
        /// Gets an immutable map of component ID to fixed input values. 
        /// A fixed input value describes expected inputs for a mapping to be true.
        /// </summary>
        /// <returns>Immutable map of component ID to fixed input values</returns>
        Dictionary<string, string> FixedInputs { get; }

        /// <summary>
        /// Gets an immutable list describing the relationship between the source and target components of the DSD.
        /// </summary>
        /// <returns>Immutable list of IComponentMapBean describing the relationship between the source and target components</returns>
        List<IComponentMapV3Object> ComponentMaps { get; }

        /// <summary>
        /// Gets an immutable list describing the relationship between a source component 
        /// which reads a time value corresponding to a pattern, and a target component which expects SDMX Time.
        /// </summary>
        /// <returns>Immutable list of ITimePatternMapBean describing the relationship between source and target components</returns>
        List<ITimePatternMapObject> TimePatternMaps { get; }

        /// <summary>
        /// Gets an immutable list describing the relationship between a source component 
        /// which reads a time value encoded as a numerical value, and a target component which expects SDMX Time.
        /// </summary>
        /// <returns>Immutable list of IEpochMapBean describing the relationship between source and target components</returns>
        List<IEpochMapObject> EpochMap { get; }

        /// <summary>
        /// Gets an optional reference to a mapping relationship for time.
        /// </summary>
        /// <returns>CrossReferenceBean representing an optional reference to a mapping relationship for time</returns>
        ICrossReference TimeFormatMapping { get; }

        /// <summary>
        /// Returns a representation of itself in a bean which can be modified. 
        /// Modifications to the mutable bean are not reflected in the instance of the MaintainableBean.
        /// </summary>
        /// <returns>IStructureMapMutableBean representing a mutable instance of the structure map</returns>
        new IStructureMapV3Mutable MutableInstance { get; }

        /// <summary>
        /// Gets the reference to the source DSD or Dataflow.
        /// </summary>
        /// <returns>The reference to the source DSD or Dataflow.</returns>
        ICrossReference SourceRef { get; }

        /// <summary>
        /// Gets the reference to the target DSD or Dataflow.
        /// </summary>
        /// <returns>The reference to the target DSD or Dataflow.</returns>
        ICrossReference TargetRef { get; }
    }
}

