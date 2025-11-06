// -----------------------------------------------------------------------
// <copyright file="SdmxJsonStructureParserFactoryV1WS.cs" company="EUROSTAT">
//   Date Created : 2018-10-01
//   Copyright (c) 2012, 2018 by the European Union. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxStructureParser.
// 
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.IO;
using System.Security;
using System.Xml;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Factory;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Util;

using Org.Sdmxsource.Sdmx.Structureparser.Builder.SdmxObjects;

using log4net;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.Sdmxsource.Sdmx.StructureRetrieval.Manager;
using SdmxCore.Io.Sdmx.Parsers;
using Org.Sdmxsource.Sdmx.Util.Sdmx;

namespace Org.Sdmxsource.Sdmx.Structureparser.Factory
{
    /// <inheritdoc />
    /// <summary>
    /// </summary>
    /// <seealso cref="T:Org.Sdmxsource.Sdmx.Api.Factory.IStructureParserFactory" />
    internal class SdmxJsonStructureParserFactoryV1V2 : IStructureParserFactory

    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(SdmxJsonStructureParserFactoryV1V2));

        /// <summary>
        ///     The sdmx objects builder.
        /// </summary>
        private readonly SdmxObjectsJsonV1Builder _sdmxBeansJsonBuilder;

        /// <summary>
        ///     If set to a value other than <see cref="SdmxSchemaEnumType.Null" />, this SDMX schema will be assumed for all input
        /// </summary>
        private readonly SdmxSchemaEnumType _sdmxSchema;

        ///// <summary>
        /////     Initializes a new instance of the <see cref="SdmxJsonStructureParserFactory" /> class.
        ///// </summary>
        //public SdmxJsonStructureParserFactory()
        //    : this(null, null)
        //{
        //}

        /// <inheritdoc />
        /// <summary>
        ///     Initializes a new instance of the <see cref="T:Org.Sdmxsource.Sdmx.Structureparser.Factory.SdmxJsonStructureParserFactory`1" /> class.
        /// </summary>
        public SdmxJsonStructureParserFactoryV1V2()
        {
            this._sdmxBeansJsonBuilder = new SdmxObjectsJsonV1Builder();
        }

        /// <summary>
        /// Returns the <see cref="ISdmxObjects" />.
        /// </summary>
        /// <param name="dataLocation">The data location.</param>
        /// <returns>The <see cref="ISdmxObjects" />.</returns>
        /// <exception cref="SdmxException">
        /// Error while attempting to process SDMX-Json Structure file
        /// </exception>
        /// <exception cref="ArgumentNullException"><paramref name="dataLocation"/> is <see langword="null" />.</exception>
        /// <exception cref="SecurityException">The <see cref="T:System.Xml.XmlReader" /> does not have sufficient permissions to access the location of the XML data.</exception>
        /// <exception cref="SdmxSyntaxException">Can not get Scheme Version from SDMX message.  Unable to determine structure type from Namespaces- please ensure this is a valid SDMX document</exception>
        /// <exception cref="XmlException">An error occurred while parsing the XML. </exception>
        /// <exception cref="SdmxException">
        /// Error while attempting to process SDMX-Json Structure file
        /// or
        /// Error while attempting to process SDMX-Json Structure file
        /// </exception>
        public ISdmxObjects GetSdmxObjects(IReadableDataLocation dataLocation)
        {
            if (dataLocation == null)
            {
                throw new ArgumentNullException("dataLocation");
            }

            var schemaVersion = SdmxSchema.GetFromEnum(SdmxMessageUtil.GetSchemaVersion(dataLocation));

            _log.Debug("Schema Version : " + schemaVersion.EnumType);

            if (schemaVersion.EnumType == SdmxSchemaEnumType.Edi)
            {
                return null;
            }

            if (schemaVersion.EnumType == SdmxSchemaEnumType.Json)
            {
                try
                {
                    using (var sr = new StreamReader(dataLocation.InputStream))
                    using (var reader = new JsonTextReader(sr))
                    {
                        return this._sdmxBeansJsonBuilder.Build((JObject)JToken.ReadFrom(reader)).UpdateSdmxStandard(schemaVersion.SdmxStandard);
                    }
                }
                catch (JsonException e)
                {
                    throw new SdmxException("Error while attempting to process SDMX-Json Structure file", e);
                }
                catch (IOException e)
                {
                    throw new SdmxException("Error while attempting to process SDMX-Json Structure file", e);
                }
            }

            if (schemaVersion.EnumType == SdmxSchemaEnumType.JsonV20)
            {
                try
                {
                   return SdmxJsonStructureReaderManagerV2.Instance.ReadJson(dataLocation, new InMemoryRetrievalManager()).UpdateSdmxStandard(schemaVersion.SdmxStandard);
                }
                catch (JsonException e)
                {
                    throw new SdmxException("Error while attempting to process SDMX-Json Structure file", e);
                }
                catch (IOException e)
                {
                    throw new SdmxException("Error while attempting to process SDMX-Json Structure file", e);
                }
            }

            return null;
        }

        /// <summary>
        /// Parses the SDMX json structure message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <returns>The <see cref="ISdmxObjects"/></returns>
        private ISdmxObjects ParseSdmxJsonStructureMessage(JObject message)
        {
            return this._sdmxBeansJsonBuilder.Build(message);
        }
    }
}