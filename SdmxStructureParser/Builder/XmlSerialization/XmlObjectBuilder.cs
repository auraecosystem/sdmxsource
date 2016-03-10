// -----------------------------------------------------------------------
// <copyright file="XmlObjectBuilder.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------

 /**
 * Adds schema location to response, if there is a schema location
 *
 */

namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing;

    using Xml.Schema.Linq;

    public abstract class XmlObjectBuilder
    {
        private readonly SchemaLocationWriter schemaLocationWriter = new SchemaLocationWriter();

        protected void WriteSchemaLocation(XTypedElement doc, SdmxSchemaEnumType schemaVersion)
        {
            if (schemaLocationWriter != null)
            {
                List<string> schemaUri = new List<string>();
                switch (schemaVersion)
                {
                    case SdmxSchemaEnumType.VersionOne:
                        schemaUri.Add(SdmxConstants.MessageNs10);
                        break;
                    case SdmxSchemaEnumType.VersionTwo:
                        schemaUri.Add(SdmxConstants.MessageNs20);
                        break;
                    case SdmxSchemaEnumType.VersionTwoPointOne:
                        schemaUri.Add(SdmxConstants.MessageNs21);
                        break;
                    default:
                        throw new SdmxNotImplementedException(
                            ExceptionCode.Unsupported, 
                            "Schema Version " + schemaVersion);
                }

                schemaLocationWriter.WriteSchemaLocation(doc, schemaUri.ToArray());
            }
        }
    }

    #endregion
}