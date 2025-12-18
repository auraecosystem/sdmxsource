// -----------------------------------------------------------------------
// <copyright file="StaxMetadataProvisionReaderEngineV3.cs" company="EUROSTAT">
//   DateTime Created : 2024-04-15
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
using System.Collections.Generic;
using Io.Sdmx.Api.Singleton;
using Io.Sdmx.Api.Xml;
using Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Util;
using Io.Sdmx.Format.Ml.Util;
using Io.Sdmx.Utils.Core.Application;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
using SdmxCore.IO.Sdmx.Format.Ml.Api.Engine;

namespace SdmxCore.Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Metadata
{
    public class StaxMetadataProvisionReaderEngineV3 : AbstractStaxMaintainableReaderEngine<IMetadataProvisionAgreement>, IFusionSingleton
    {
        private static StaxMetadataProvisionReaderEngineV3 _instance;

        // Private constructor - lazy load instance
        private StaxMetadataProvisionReaderEngineV3() { }

        public static StaxMetadataProvisionReaderEngineV3 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new StaxMetadataProvisionReaderEngineV3();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        public override ISet<IMetadataProvisionAgreement> ProcessSDMX(IStaxReader reader)
        {
            HashSet<IMetadataProvisionAgreement> returnSet = new HashSet<IMetadataProvisionAgreement>();

            string containerElement = reader.ElementName;
            while (reader.MoveNextNode())
            {
                string nodeName = reader.ElementName;
                if (reader.IsStartElement)
                {
                    if (nodeName.Equals("MetadataProvisionAgreement"))
                    {
                        var aBean = ProcessMetadataProvision(reader);
                        if (!returnSet.Add(aBean))
                        {
                            throw new SdmxSemmanticException("Duplicate MetadataFlowBean found in message. AgencyId=" + aBean.AgencyId + " Id=" + aBean.Id + " Version=" + aBean.Version);
                        }
                    }
                    else
                    {
                        StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                    }
                }
                else if (nodeName.Equals(containerElement))
                {
                    break;
                }
            }
            return returnSet;
        }

        private static IMetadataProvisionAgreement ProcessMetadataProvision(IStaxReader reader)
        {
            var provision = new MetadataProvisionAgreementMutableCore();
            StaxMaintainableUtilV3.ProcessObject(provision, reader);

            while (reader.IsStartElement)
            {
                string nodeName = reader.ElementName;
                if (nodeName.Equals("Metadataflow"))
                {
                    provision.SetMetadataflowRef(StaxStructureRefReaderV3.GetStructureReference(reader, SdmxStructureEnumType.MetadataFlow));
                }
                else if (nodeName.Equals("Target"))
                {
                    provision.AddTarget(StaxStructureRefReaderV3.GetStructureReference(reader, SdmxStructureEnumType.Any));
                }
                else if (nodeName.Equals("MetadataProvider"))
                {
                    provision.SetMetadataProviderRef(StaxStructureRefReaderV3.GetStructureReference(reader, SdmxStructureEnumType.MetadataProvider));
                }
                else
                {
                    StaxStructureUtil.ThrowUnexpectedNodeException(reader);
                }
                reader.MoveNextNode();
            }
            return provision.ImmutableInstance;
        }
    }
}
