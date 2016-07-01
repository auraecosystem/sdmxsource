// -----------------------------------------------------------------------
// <copyright file="DataWriterFactory.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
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
    using Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Structureparser.Engine.Writing;
    using SdmxObjects.Model;
    /// <summary>
    ///     The data writer factory.
    /// </summary>
    public class SdmxJsonStructureWriterFactory : IStructureWriterFactory
    {
        IStructureWriterEngine IStructureWriterFactory.GetStructureWriterEngine(IStructureFormat structureFormat, Stream streamWriter)
        {
            if (structureFormat == null)
            {
                throw new ArgumentNullException("structureFormat");
            }

            /*
                SdmxStructureJsonFormat sdmxStructureJsonFormat = structureFormat as SdmxStructureJsonFormat;

                return sdmxStructureJsonFormat != null
                    ? new StructureWriterEngineJson(streamWriter, sdmxStructureJsonFormat.Translator, sdmxStructureJsonFormat.Encoding)
                    : null;
            */

            if (structureFormat.SdmxOutputFormat != null && structureFormat.SdmxOutputFormat.EnumType == StructureOutputFormatEnumType.Json)
            {
                SdmxStructureJsonFormat sdmxStructureJsonFormat = structureFormat as SdmxStructureJsonFormat;

                return sdmxStructureJsonFormat != null
                    ? new StructureWriterEngineJson(streamWriter, sdmxStructureJsonFormat.Translator, sdmxStructureJsonFormat.Encoding)
                    : null;
            }
                //return new StructureWriterEngineJson(streamWriter);
            else
                return null;
        }
    }
}