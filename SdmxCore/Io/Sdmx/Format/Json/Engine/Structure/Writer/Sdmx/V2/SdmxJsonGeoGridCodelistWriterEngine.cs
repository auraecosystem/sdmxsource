// -----------------------------------------------------------------------
// <copyright file="SdmxJsonGeoGridCodelistWriterEngine.cs" company="EUROSTAT">
//   Date Created : 2024-08-25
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
using System;
using System.Collections.Generic;
using System.Text;
using Io.Sdmx.Api.Singleton;
using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
using Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2;
using Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2.Util;
using Io.Sdmx.Utils.Core.Application;
using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Writer.Sdmx.V2
{
    /**
     * Codelist output as following JSON:
     *
     * {
     *   "type" : "Codelist",
     *   "id" : "CL_FREQ",
     *   "urn" : "urn:sdmx:org.sdmx.infomodel.codelist.Codelist=BIS_IMF:CL_FREQ(1.0)",
     *   "name" : "Code list for Frequency (FREQ)",
     *   "agency" : "BIS and IMF (joint exercise)",
     *   "uri" : "http://localhost:8080/FusionRegistry/ws/registry/ws/registry/view/codelist/BIS_IMF/CL_FREQ/1.0",
     *   "agencyUrl" : "http://localhost:8080/FusionRegistry/ws/registry/ws/registry/view/agencyscheme/SDMX/AGENCIES/1.0",
     *   "resourceUrl" : "http://localhost:8080/FusionRegistry/ws/registry/ws/rest/codelist/BIS_IMF/CL_FREQ/1.0",
     *   "agencyId" : "BIS_IMF",
     *   "version" : "1.0",
     *   "ispartial" : false,
     *   "items" : [{
     *       "type" : "Code",
     *       "id" : "A",
     *       "urn" : "urn:sdmx:org.sdmx.infomodel.codelist.Code=BIS_IMF:CL_FREQ(1.0).A",
     *       "name" : "Annual",
     *       "parentCode" : null
     *     },
     *     ...
     *     ]
     * }
     *
     */

    public class SdmxJsonGeoGridCodelistWriterEngine : SdmxJsonItemSchemeWriterEngineV2<IGeoGridCode, IGeoGridCodelistObject>, IFusionSingleton
    {
        private static SdmxJsonGeoGridCodelistWriterEngine _instance;

        public static SdmxJsonGeoGridCodelistWriterEngine Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new SdmxJsonGeoGridCodelistWriterEngine();
                    IFusionObjectStore.RegisterInstance(_instance);
                }
                return _instance;
            }
        }

        public void DestroyInstance()
        {
            _instance = null;
        }

        private SdmxJsonGeoGridCodelistWriterEngine()
           : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.GeoGridCodeList))
        {

        }

        protected override void WriteStructureInternal(JsonGenerator jsonGenerator, IExternalMaintainableLinks externalLinks, IGeoGridCodelistObject maint)
        {
            SdmxJsonCodelistWriterUtilV2.WriteInheritence(jsonGenerator, maint);
            jsonGenerator.WritePropertyName("gridDefinition");
            jsonGenerator.WriteValue(maint.GridDefinition);
            base.WriteStructureInternal(jsonGenerator, externalLinks, maint);
        }

        protected override void WriteItemDetails(JsonGenerator jsonGenerator, IExternalMaintainableLinks externalLinks, IGeoGridCode item)
        {
            IGeoGridCode code = item;
            if (code.ParentCode != null)
            {
                jsonGenerator.WritePropertyName("parentCode");
                jsonGenerator.WriteValue(code.ParentCode);
            }
            //if (code.IsInherited)
            //{
            //    jsonGenerator.WritePropertyName("isInherited");
            //    jsonGenerator.WriteValue(code.IsInherited());
            //}
            if (code.GeoCell != null)
            {
                jsonGenerator.WritePropertyName("geoCell");
                jsonGenerator.WriteValue(code.GeoCell);
            }
        }

        protected override string ItemName => "items";
    }

}
