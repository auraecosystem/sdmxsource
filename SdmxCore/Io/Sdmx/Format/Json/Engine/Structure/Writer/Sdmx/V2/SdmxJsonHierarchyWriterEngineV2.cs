// -----------------------------------------------------------------------
// <copyright file="SdmxJsonHierarchyWriterEngineV2.cs" company="EUROSTAT">
//   Date Created : 2026-04-06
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
using System.Linq;
using Io.Sdmx.Api.Singleton;
using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
using Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2;
using Io.Sdmx.Format.Json.Util;
using Io.Sdmx.Utils.Core.Application;
using Newtonsoft.Json;
using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2
{
    public class SdmxJsonHierarchyWriterEngineV2 : SdmxJsonMaintainableStructureWriterEngineV2<IHierarchyV30>, IFusionSingleton
    {
        private static SdmxJsonHierarchyWriterEngineV2 _instance;

        public static SdmxJsonHierarchyWriterEngineV2 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonHierarchyWriterEngineV2();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }

        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonHierarchyWriterEngineV2()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.HierarchyV30))
        {
        }

        protected override void WriteStructureInternal(
        JsonGenerator jsonGenerator,
        IExternalMaintainableLinks externalLinks,
        IHierarchyV30 hierarchyBean)
        {
            WriteHierarchies(jsonGenerator, externalLinks, hierarchyBean);
        }

        private void WriteHierarchies(
            JsonGenerator jsonGenerator,
            IExternalMaintainableLinks externalLinks,
            IHierarchyV30 hierarchyBean)
        {
            if (hierarchyBean == null)
            {
                return;
            }

            jsonGenerator.WritePropertyName("hasFormalLevels");
            jsonGenerator.WriteValue(hierarchyBean.HasFormalLevels());

            IList<IHierarchicalCode> hierarchicalCodeBeans = hierarchyBean.HierarchicalCodeObjects;
            if (hierarchicalCodeBeans != null && hierarchicalCodeBeans.Count > 0)
            {
                WriteHierarchicalCodeBeans(jsonGenerator, externalLinks, hierarchicalCodeBeans);
            }

            if (hierarchyBean.Level != null)
            {
                WriteLevel(hierarchyBean.Level, externalLinks, jsonGenerator);
            }
        }

        private void WriteLevel(
            ILevelObject level,
            IExternalMaintainableLinks externalLinks,
            JsonGenerator jsonGenerator)
        {
            jsonGenerator.WritePropertyName("level");
            jsonGenerator.WriteStartObject();

            WriteNameable(jsonGenerator, level, externalLinks);
            SdmxJsonStaticHelper.WriteTextFormat(jsonGenerator, level.CodingFormat, "codingFormat");

            if (level.ChildLevel != null)
            {
                WriteLevel(level.ChildLevel, externalLinks, jsonGenerator);
            }

            jsonGenerator.WriteEndObject();
        }

        private void WriteHierarchicalCodeBeans(
            JsonGenerator jsonGenerator,
            IExternalMaintainableLinks externalLinks,
            IList<IHierarchicalCode> hierarchicalCodeBeans)
        {
            jsonGenerator.WritePropertyName("hierarchicalCodes");
            jsonGenerator.WriteStartArray();

            foreach (IHierarchicalCode hierarchicalCodeBean in hierarchicalCodeBeans)
            {
                jsonGenerator.WriteStartObject();

                WriteIdentifiable(jsonGenerator, hierarchicalCodeBean, externalLinks);
                WriteValidityDate(jsonGenerator, "validFrom", hierarchicalCodeBean.ValidFrom);
                WriteValidityDate(jsonGenerator, "validTo", hierarchicalCodeBean.ValidTo);

                if (hierarchicalCodeBean.CodeReference != null)
                {
                    SdmxJsonStaticHelper.WriteNonNullString(
                        jsonGenerator,
                        "code",
                        hierarchicalCodeBean.CodeReference.TargetUrn.ToString());
                }

                if (hierarchicalCodeBean.CodeRefs.Any())
                {
                    WriteHierarchicalCodeBeans(jsonGenerator, externalLinks, hierarchicalCodeBean.CodeRefs);
                }

                if (hierarchicalCodeBean.GetLevel(false) != null)
                {
                    SdmxJsonStaticHelper.WriteNonNullString(
                        jsonGenerator,
                        "level",
                        hierarchicalCodeBean.GetLevel(false).Urn.ToString());
                }

                jsonGenerator.WriteEndObject();
            }

            jsonGenerator.WriteEndArray();
        }

        private void WriteValidityDate(JsonWriter jsonWriter, string fieldName, ISdmxDate date)
        {
            if (date == null)
            {
                return;
            }

            jsonWriter.WritePropertyName(fieldName);
            jsonWriter.WriteValue(date.DateInSdmxFormat);
        }
    }
}
