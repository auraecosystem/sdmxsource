// -----------------------------------------------------------------------
// <copyright file="SdmxJsonHierarchyAssociationWriterEngineV2.cs" company="EUROSTAT">
//   Date Created : 2026-05-05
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
namespace Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2
{
    using Org.Sdmxsource.Json;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Io.Sdmx.Api.Singleton;
    using Utils.Core.Application;
    using Io.Sdmx.Core.Sdmx.Api.Model.Structure;

    public class SdmxJsonHierarchyAssociationWriterEngineV2 : SdmxJsonMaintainableStructureWriterEngineV2<IHierarchyAssociation>, IFusionSingleton
    {
        private static SdmxJsonHierarchyAssociationWriterEngineV2 _instance;

        private SdmxJsonHierarchyAssociationWriterEngineV2()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchyAssociation))
        {
        }

        public static SdmxJsonHierarchyAssociationWriterEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonHierarchyAssociationWriterEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }

        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        protected override void WriteStructureInternal(JsonGenerator jsonGenerator, IExternalMaintainableLinks externalLinks, IHierarchyAssociation hCodelist)
        {
            if (hCodelist.HierarchyRef != null)
            {
                jsonGenerator.WriteStringField("linkedHierarchy", hCodelist.HierarchyRef.GetTargetUrn(true));
            }
            if (hCodelist.LinkedStructureRef != null)
            {
                jsonGenerator.WriteStringField("linkedObject", hCodelist.LinkedStructureRef.GetTargetUrn(true));
            }
            if (hCodelist.ContextStructureRef != null)
            {
                jsonGenerator.WriteStringField("contextObject", hCodelist.ContextStructureRef.GetTargetUrn(true));
            }
        }
    }

}