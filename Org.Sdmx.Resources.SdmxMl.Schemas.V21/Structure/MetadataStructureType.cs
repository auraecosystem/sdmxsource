// -----------------------------------------------------------------------
// <copyright file="MetadataStructureType.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of Org.Sdmx.Resources.SdmxMl.Schemas.V21.
//     Org.Sdmx.Resources.SdmxMl.Schemas.V21 is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     Org.Sdmx.Resources.SdmxMl.Schemas.V21 is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with Org.Sdmx.Resources.SdmxMl.Schemas.V21.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure
{
    /// <summary>
    ///     <para>
    ///         MetadataStructureType is used to describe a metadata structure definition, which is defined as a collection of
    ///         metadata concepts, their structure and usage when used to collect or disseminate reference metadata.
    ///     </para>
    /// </summary>
    public partial class MetadataStructureType
    {
        /// <summary>
        ///     Gets or sets the MetadataStructureComponents. MetadataStructureComponents defines the grouping of the sets of the
        ///     components that make up the metadata structure definition. All components and component list (target identifiers,
        ///     identifier components, report structures, and metadata attributes) in the structure definition must have a unique
        ///     identification.
        /// </summary>
        public MetadataStructureComponents MetadataStructureComponents
        {
            get
            {
                return (MetadataStructureComponents)this.Grouping;
            }

            set 
            {
                this.Grouping = value; 
            }
        }
    }
}