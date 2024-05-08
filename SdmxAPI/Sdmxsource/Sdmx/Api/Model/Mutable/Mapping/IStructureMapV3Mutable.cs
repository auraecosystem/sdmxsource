// -----------------------------------------------------------------------
// <copyright file="IStructureMapV3Mutable.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-25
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
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Time;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    /// <summary>
    /// Describes a mapping relationship between two Dataflows or data structures (DSDs). 
    /// Ultimately the mapping rules are defined for the DSD, even if the structure map is in the context of a Dataflow.
    /// </summary>
    public interface IStructureMapV3Mutable : IMaintainableMutableObject
    {
        /// <summary>
        /// Returns a representation of itself in a bean which cannot be modified. Modifications to the mutable bean after this point will not be reflected in the returned instance of the MaintainableBean.
        /// </summary>
        /// <returns>Immutable instance of IStructureMapBean</returns>
        new IStructureMapV3Object ImmutableInstance { get; }

        /// <summary>
        /// Reverses the source and target references and components.
        /// </summary>
        /// <returns>Itself</returns>
        IStructureMapV3Mutable ReverseMapping();

        /// <summary>
        /// Gets or sets the fixed output values for each component ID.
        /// </summary>
        Dictionary<string, string> FixedOutputs { get; }
        IStructureMapV3Mutable AddFixedOutput(string componentId, string outputValue);
        void SetFixedOutputs(Dictionary<string, string> outputs);

        /// <summary>
        /// Gets or sets the fixed input values for each component ID.
        /// </summary>
        Dictionary<string, string> FixedInputs { get; }
        IStructureMapV3Mutable AddFixedInput(string componentId, string outputValue);
        void SetFixedInputs(Dictionary<string, string> inputs);

        /// <summary>
        /// Gets or sets the reference to the source DSD or Dataflow.
        /// </summary>
        IStructureReference SourceRef { get; }
        IStructureMapV3Mutable SetSourceRef(IStructureReference sourceRef);

        /// <summary>
        /// Gets or sets the reference to the target DSD or Dataflow.
        /// </summary>
        IStructureReference TargetRef { get; }
        IStructureMapV3Mutable SetTargetRef(IStructureReference targetRef);

        /// <summary>
        /// Gets or sets the list describing the relationship between the source and target components of the DSD.
        /// </summary>
        List<IComponentMapV3MutableObject> ComponentMaps { get; }
        IStructureMapV3Mutable SetComponentMaps(List<IComponentMapV3MutableObject> componentMaps);
        IComponentMapV3MutableObject AddComponentMap();

        /// <summary>
        /// Gets the list describing the relationship between a source component which reads time value corresponding to a pattern, and a target component which expects SDMX Time.
        /// </summary>
        /// <returns>The list describing the relationship between the source and target components</returns>
        ITimePatternMapMutableObject AddTimePatternMap();

        /// <summary>
        /// Gets the list describing the relationship between a source component which reads time value encoded as a numerical value, and a target component which expects SDMX Time.
        /// </summary>
        /// <returns>The list describing the relationship between the source and target components</returns>
        IEpochMapMutableObject AddEpochMap();

        /// <summary>
        /// For Time Based Map rules: The output frequency determines the output date format (if not explicitly set),
        /// but there can be ambiguous situations where there are two ways to format the same frequency.
        /// To support this use case, the Structure Map can optionally reference a Time Format mapping to force explicit rules
        /// on how the output time period is formatted.
        /// A Time format mapping is a reference to a representation map,
        /// the representation map is expected to contain a source frequency identifier, and a target pattern.
        /// For example A->YYYY.
        /// </summary>
        /// <returns>Optional reference to a mapping relationship for time</returns>
        IStructureReference TimeFormatMapping { get; }
        IStructureMapV3Mutable SetTimeFormatMapping(IStructureReference timeFormatMapping);

        /// <summary>
        /// Gets the list describing the relationship between a source component which reads time value encoded as a numerical value, and a target component which expects SDMX Time.
        /// </summary>
        /// <returns>The list describing the relationship between the source and target components</returns>
        List<IEpochMapMutableObject> EpochMap { get; }

        /// <summary>
        /// Gets the list describing the relationship between a source component that reads time values corresponding to a pattern and a target component that expects SDMX Time.
        /// </summary>
        /// <returns>The list describing the relationship between the source and target components</returns>

        List<ITimePatternMapMutableObject> TimePatternMaps { get; }

    }

}
