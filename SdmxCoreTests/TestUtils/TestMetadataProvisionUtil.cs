// -----------------------------------------------------------------------
// <copyright file="TestMetadataProvisionUtil.cs" company="EUROSTAT">
//   Date Created : 2025-07-07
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
namespace SdmxCoreTests.TestUtils
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    public class TestMetadataProvisionUtil
    {


        /// <summary> 
        /// Generates a metadata provision  of version 1.0.0  and id flowId_providerId 
        /// </summary>
        /// <param name=" agencyId"> provision agency 
        /// </param>
        /// <param name=" flowId"> id of metadata flow, same agency as provision 
        /// </param>
        /// <param name=" providerId"> provider id, same agency as provision 
        /// </param>
        /// <returns>
        ///   <see cref="IMetadataProvisionAgreement"/>
        /// </returns> 
        public static IMetadataProvisionAgreement GenerateProvision(string agencyId, string flowId, string providerId, params IStructureReference[] targets)
        {
            IMetadataProvisionAgreementMutable pa = new MetadataProvisionAgreementMutableCore();
            TestMaintainableUtil.SetMaintainableProperties(pa, agencyId, flowId + "_" + providerId, "1.0.0");
            pa.SetMetadataflowRef(new StructureReferenceImpl(agencyId, flowId, "1.0.0", SdmxStructureEnumType.MetadataFlow));
            pa.SetMetadataProviderRef(new StructureReferenceImpl(agencyId, "METADATA_PROVIDERS", "1.0", SdmxStructureEnumType.MetadataProvider, providerId));
            if (targets != null)
            {
                foreach (IStructureReference target in targets)
                {
                    pa.AddTarget(target);
                }
            }
            return pa.ImmutableInstance;
        }

    }

}