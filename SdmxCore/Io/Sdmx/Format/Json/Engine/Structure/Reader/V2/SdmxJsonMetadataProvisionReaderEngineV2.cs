// -----------------------------------------------------------------------
// <copyright file="SdmxJsonMetadataProvisionReaderEngineV2.cs" company="EUROSTAT">
//   Date Created : 2025-07-04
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
namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2
{
    using global::Io.Sdmx.Api.Singleton;
    using global::Io.Sdmx.Utils.Core.Application;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util;

    public class SdmxJsonMetadataProvisionReaderEngineV2 : SdmxJsonMaintainableBeanReaderEngineV2<IMaintainableObject>, IFusionSingleton
    {
        private static SdmxJsonMetadataProvisionReaderEngineV2 _instance;

        public static SdmxJsonMetadataProvisionReaderEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonMetadataProvisionReaderEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }


        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonMetadataProvisionReaderEngineV2() :
                base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataProvisionAgreement))
        {
        }

       
        protected override IMaintainableObject Build(JsonReader jReader, ISdmxObjectRetrievalManager objectRetrievalManager)
        {
            IMetadataProvisionAgreementMutable df = new MetadataProvisionAgreementMutableCore();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                if (SdmxJsonMaintainableUtil.ProcessBean(df, jReader))
                {
                    continue;
                }
                string fieldName = jReader.GetCurrentFieldName();
                switch (fieldName)
                {
                    case "metadataProvider":
                        df.SetMetadataProviderRef(new StructureReferenceImpl(jReader.GetValueAsString()));
                        break;
                    case "metadataflow":
                        df.SetMetadataflowRef(new StructureReferenceImpl(jReader.GetValueAsString()));
                        break;
                    case "targets":
                        df.Targets = GenericJsonReaderUtil.ReadRefArray(jReader);
                        break;

                }
            }
            return df.ImmutableInstance;
        }
    
    }

}