// -----------------------------------------------------------------------
// <copyright file="MetadataProvisionAgreementMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure
{
    using Io.Sdmx.Im.Mutable.Metadatastructure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.MetadataStructure;


    /// <summary>
    /// MetadataProvisionAgreementMutableCore
    /// </summary>
    public class MetadataProvisionAgreementMutableCore : MetadataTargetIdentifierMutable<IMetadataProvisionAgreement>, IMetadataProvisionAgreementMutable
        {
            private static readonly long serialVersionUID = 1L;
            private IStructureReference metadataflowRef;
            private IStructureReference metadataProviderRef;

            /// <summary>
            /// MetadataProvisionAgreementMutableCore
            /// </summary>
            public MetadataProvisionAgreementMutableCore() : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataProvisionAgreement))
            {
            }

            /// <summary>
            /// MetadataProvisionAgreementMutableCore
            /// </summary>
            /// <param name="dataflowBean"></param>
            /// <param name="dataProviderBean"></param>
            public MetadataProvisionAgreementMutableCore(IMetadataFlow dataflowBean, IMetadataProvider dataProviderBean) : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataProvisionAgreement))
            {
                metadataflowRef = dataflowBean.AsReference;
                metadataProviderRef = dataProviderBean.AsReference;
                AgencyId = dataflowBean.AgencyId;
                Id = dataflowBean.Id + "_" + dataProviderBean.Id;
                Version = "1.0";
                AddName("en", dataProviderBean.Name + " for " + dataflowBean.Name);
            }

            /// <summary>
            /// MetadataProvisionAgreementMutableCore
            /// </summary>
            /// <param name="bean"></param>
            public MetadataProvisionAgreementMutableCore(IMetadataProvisionAgreement bean) : base(bean)
            {
                if (bean.MetadataflowRef != null)
                {
                    metadataflowRef = bean.MetadataflowRef.CreateMutableInstance();
                }

                if (bean.MetadataProviderRef != null)
                {
                    metadataProviderRef = bean.MetadataProviderRef.CreateMutableInstance();
                }
            }

            /// <summary>
            /// <inheritdoc/>
            /// </summary>
            public IStructureReference MetadataflowRef => metadataflowRef;


            /// <summary>
            /// <inheritdoc/>
            /// </summary>
            public IStructureReference MetadataProviderRef => metadataProviderRef;

            /// <summary>
            /// <inheritdoc/>
            /// </summary>
            /// <param name="structureUseage"></param>
            public void SetMetadataflowRef(IStructureReference structureUseage)
            {
                metadataflowRef = structureUseage;
            }

            /// <summary>
            /// <inheritdoc/>
            /// </summary>
            /// <param name="dataproviderRef"></param>
            public void SetMetadataProviderRef(IStructureReference dataproviderRef)
            {
                metadataProviderRef = dataproviderRef;
            }

            /// <summary>
            /// <inheritdoc/>
            /// </summary>
            public override IMetadataProvisionAgreement ImmutableInstance
            {
                get
                {
                    return new MetadataProvisionAgreementCore(this);
                }
            }
        }
    
}

