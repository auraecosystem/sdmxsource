// -----------------------------------------------------------------------
// <copyright file="IMetadataProvisionAgreementMutable.cs" company="EUROSTAT">
//   DateTime Created : 2023-04-15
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
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure
{
    /// <summary>
    ///  Represents an SDMX Provision Agreement mutable
    /// </summary>
    public interface IMetadataProvisionAgreementMutable: IMetadataTargetIdentifiableMutable
    {
        /// <summary>
        /// SGet Metadata Dataflow Reference
        /// </summary>
        IStructureReference MetadataflowRef { get; }
        /// <summary>
        /// Get Metadata Provider Reference
        /// </summary>
        IStructureReference MetadataProviderRef { get; }
        /// <summary>
        /// Set Metadata Dataflow Reference
        /// </summary>
        /// <param name="structureUsage"></param>
        void SetMetadataflowRef(IStructureReference structureUsage);
        /// <summary>
        /// Set Metadata Provider Reference
        /// </summary>
        /// <param name="dataProviderRef"></param>
        void SetMetadataProviderRef(IStructureReference dataProviderRef);
        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        new IMetadataProvisionAgreement ImmutableInstance { get; }
    }
}
