// -----------------------------------------------------------------------
// <copyright file="IComponentMapV3MutableObject.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-23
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// Maps one or more source components to one or more target components between two DSDs referenced by the <see cref="IStructureMapV3Mutable"/>.
    /// </summary>
    public interface IComponentMapV3MutableObject : IAnnotableMutableObject
    {
        /// <summary>
        /// Reverses the source and target components.
        /// </summary>
        void ReverseMapping();

        /// <summary>
        /// Gets or sets the source components, whose combined values are used to derive the output value(s) for the target components.
        /// </summary>
        /// <returns>A list of Component IDs from the source DSD</returns>
        List<string> SourceComponents { get; }
        IComponentMapV3MutableObject SetSourceComponents(List<string> compId);
        IComponentMapV3MutableObject AddSourceComponent(string compId);

        /// <summary>
        /// Gets or sets the target components the source components map to.
        /// </summary>
        /// <returns>A list of Component IDs to the target DSD</returns>
        List<string> TargetComponents { get; }
        IComponentMapV3MutableObject SetTargetComponents(List<string> compId);
        IComponentMapV3MutableObject AddTargetComponent(string compId);

        /// <summary>
        /// Gets or sets a reference to the representation map which is used to describe the relationship between the reported values
        /// of the source to target component. A null response indicates the values are copied from source to target unmapped, in this 
        /// case there should only be 1 source component and 1 target component.
        /// </summary>
        /// <returns>A reference to the representation map</returns>
        IStructureReference RepresentationMapRef { get; }
        IComponentMapV3MutableObject SetRepresentationMapRef(IStructureReference reference);
    }

}
