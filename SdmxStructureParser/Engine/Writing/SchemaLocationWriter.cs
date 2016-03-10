// -----------------------------------------------------------------------
// <copyright file="SchemaLocationWriter.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing
{
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Linq;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    using Xml.Schema.Linq;

    public class SchemaLocationWriter
    {
        private static readonly Dictionary<SdmxSchema, string> schemaLocationMap = new Dictionary<SdmxSchema, string>();

        public string GetSchemaLocation(SdmxSchema schemaVersion)
        {
            return schemaLocationMap[schemaVersion];
        }

        /**
	     * Writes the schema location(s) to the XML Document
	     * @param doc the XML document to write the schema location(s) to
	     * @param schemaVersion the version of the schema to write in
	     * @param namespaceUri the URI of the namespace to write
	     */
        public void WriteSchemaLocation(XTypedElement doc, string[] namespaceUri)
        {
            if (namespaceUri == null)
            {
                return;
            }

            SdmxSchema schemaVersion;
            StringBuilder schemaLocation = new StringBuilder();

            string concat = string.Empty;
            foreach (string currentNamespaceUri in namespaceUri)
            {
                schemaVersion = SdmxConstants.GetSchemaVersion(currentNamespaceUri);

                // Base location of schema for version e.g. http://www.sss.sss/schema/
                string schemaBaseLocation = GetSchemaLocation(schemaVersion);
                string schemaName = SdmxConstants.GetSchemaName(currentNamespaceUri);
                schemaLocation.Append(concat + currentNamespaceUri + " " + concat + schemaBaseLocation + schemaName);
                concat = "\r\n"; // System.getProperty("line.separator");
            }

            doc.Untyped.SetAttributeValue(
                XName.Get("http://www.w3.org/2001/XMLSchema-instance", "schemaLocation"), 
                schemaLocation.ToString());
        }

        // IDictionary<string, string> propsMap = PropertiesToMap.createMap(properties);
        // {

        // public void SetSchemaLocationProperties(Properties properties) 
        // foreach (string schemaVersion in propsMap.Keys) 
        // {
        // schemaLocationMap.Add(SdmxSchema.valueOf(schemaVersion), propsMap[schemaVersion]);
        // }
        // }
    }
}