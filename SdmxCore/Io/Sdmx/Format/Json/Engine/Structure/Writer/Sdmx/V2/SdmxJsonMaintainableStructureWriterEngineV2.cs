// -----------------------------------------------------------------------
// <copyright file="SdmxJsonMaintainableStructureWriterEngineV2.cs" company="EUROSTAT">
//   Date Created : 2023-05-11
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
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
    using Org.Sdmxsource.Json;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
    using Org.Sdmxsource.Sdmx.Util.Sdmx;
    using Org.Sdmxsource.Util.Io;
    using SdmxCore.Io.Sdmx.Parsers;
    using System.Drawing;
    using System.Text;
    using Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3;
    using System.Linq;
    using Org.Sdmxsource.Util.Xml;

    public abstract class SdmxJsonMaintainableStructureWriterEngineV2<T> : SdmxJsonNameableStructureWriterEngineV2<T>, ISdmxJsonMaintainableStructureWriterEngine<T>
        where T : IMaintainableObject
    {
        private readonly SdmxStructureType _supportedType;
        private string template = @"<?xml version='1.0' encoding='UTF-8'?>
<mes:Structure xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xml=""http://www.w3.org/XML/1998/namespace"" 
xmlns:mes=""http://www.sdmx.org/resources/sdmxml/schemas/v3_0/message"" xmlns:str=""http://www.sdmx.org/resources/sdmxml/schemas/v3_0/structure"" 
xmlns:com=""http://www.sdmx.org/resources/sdmxml/schemas/v3_0/common"" xsi:schemaLocation=""http://www.sdmx.org/resources/sdmxml/schemas/v3_0/message 
../../schemas/SDMXMessage.xsd"">
<mes:Header></mes:Header>
<mes:Structures><mes:DataConstraints>maintanable</mes:DataConstraints></mes:Structures>
</mes:Structure>";

        protected SdmxJsonMaintainableStructureWriterEngineV2(SdmxStructureType sypportedType)
        {
            this._supportedType = sypportedType;
        }

        public void WriteStructure(JsonGenerator jsonGenerator, IExternalMaintainableLinks externalLinks, T maintainable)
        {
            if (!string.IsNullOrEmpty(maintainable.RawString))
            {
                if (SdmxMessageUtil.IsJson(maintainable.RawString))
                {
                    jsonGenerator.WriteRaw(maintainable.RawString);
                }
                else
                {

                    var rawStringWithNamespaces = template.Replace("maintanable",maintainable.RawString);
                    var readableLocation = new MemoryReadableLocation(Encoding.UTF8.GetBytes(XmlUtil.FormatXml(rawStringWithNamespaces)));
                    var t =(T)StaxStructureReaderEngineV3.Instance.GetSdmxObjects(readableLocation).GetAllMaintainables().First();
                    WriteOriginalOrTransformed(jsonGenerator, externalLinks, t);
                }
                return;
            }
            WriteOriginalOrTransformed(jsonGenerator, externalLinks, maintainable);
        }

        private void WriteOriginalOrTransformed(JsonGenerator jsonGenerator, IExternalMaintainableLinks externalLinks, T maintainable)
        {
            jsonGenerator.WriteStartObject();
            base.WriteNameable(jsonGenerator, maintainable, externalLinks);
            jsonGenerator.WriteStringField("version", maintainable.Version);
            jsonGenerator.WriteStringField("agencyID", maintainable.AgencyId);

            //NOTE SDMXSOURCE_SDMXCORE CHANGE
            jsonGenerator.WriteBooleanField("isExternalReference", maintainable.IsExternalReference.IsTrue);
            if (maintainable.StartDate != null)
            {
                WriteDate(jsonGenerator, "validFrom", maintainable.StartDate);
            }
            if (maintainable.EndDate != null)
            {
                WriteDate(jsonGenerator, "validTo", maintainable.EndDate);
            }

            WriteStructureInternal(jsonGenerator, externalLinks, maintainable);
            jsonGenerator.WriteEndObject();
        }

        private void WriteDate(JsonGenerator jsonGenerator, string fieldName, ISdmxDate aDate)
        {
            if (aDate == null)
            {
                return;
            }
            string date = aDate.DateInSdmxFormat;
            jsonGenerator.WriteStringField(fieldName, date);
        }

        public SdmxStructureType SupportedType => this._supportedType;
    }
}