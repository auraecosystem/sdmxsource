// -----------------------------------------------------------------------
// <copyright file="SdmxJsonStructureWriterFactory.cs" company="EUROSTAT">
//   Date Created : 2016-07-21
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxDataParser.
//     SdmxDataParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxDataParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxDataParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Factory
{
    using System;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model;
    using Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing;
    using Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing.Json.V2;

    /// <summary>
    ///     The Json data writer factory.
    /// </summary>
    public class SdmxJsonStructureWriterFactory : IStructureWriterFactory
    {
        /// <summary>
        /// Obtains a StructureWritingEngine engine for the given output format
        /// </summary>
        /// <param name="structureFormat">An implementation of the StructureFormat to describe the output format for the structures
        /// (required)</param>
        /// <param name="streamWriter">The output stream to write to (can be null if it is not required)</param>
        /// <returns>
        /// Null if this factory is not capable of creating a data writer engine in the requested format
        /// </returns>
        /// <exception cref="System.ArgumentNullException">structureFormat is null</exception>
        public IStructureWriterEngine GetStructureWriterEngine(IStructureFormat structureFormat, Stream streamWriter)
        {
            if (structureFormat == null)
            {
                throw new ArgumentNullException("structureFormat");
            }

            if (structureFormat.SdmxOutputFormat != null)
            {
                SdmxStructureJsonFormat sdmxStructureJsonFormat = structureFormat as SdmxStructureJsonFormat;

                if (structureFormat.SdmxOutputFormat.EnumType == StructureOutputFormatEnumType.Json)
                {
                    return sdmxStructureJsonFormat != null
                    ? new StructureWriterEngineJson(streamWriter, sdmxStructureJsonFormat)
                    : null;
                }
               else if (structureFormat.SdmxOutputFormat.EnumType == StructureOutputFormatEnumType.JsonV10)
                {
                    return sdmxStructureJsonFormat != null
                    ? new StructureWriterEngineJsonV1(streamWriter, sdmxStructureJsonFormat)
                    : null;
                }
                else if(structureFormat.SdmxOutputFormat.EnumType == StructureOutputFormatEnumType.JsonV20)
                {
                    return sdmxStructureJsonFormat != null
                    ? new JsonV2StructureWriterEngineSdmxCoreAdapter(streamWriter, sdmxStructureJsonFormat)
                    : null;
                }
            }

            return null;
        }
    }
}