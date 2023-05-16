// -----------------------------------------------------------------------
// <copyright file="StructureWriterUtil.cs" company="EUROSTAT">
//   Date Created : 2023-05-10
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

namespace Io.Sdmx.Core.Sdmx.Util
{
    using System.Collections.Generic;
    using System.IO;
    using Io.Sdmx.Core.Sdmx.Api.Engine.Structure;
    using Io.Sdmx.Core.Sdmx.Api.Model.Structure;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    public class StructureWriterUtil
    {
        /// <summary> 
        /// Default implementation of writeStructure, which passes the request on the writeStructures method 
        /// </summary>
        /// <param name=" swe"> 
        /// </param>
        /// <param name=" sdmxObject"> 
        /// </param>
        /// <param name=" additionalLinks"> 
        /// </param>
        /// <param name=" out"> 
        /// </param> 
        public static void WriteStructure(IStructureWriterEngine swe, IMaintainableObject sdmxObject, IExternalMaintainableLinks additionalLinks, Stream outStream)
        {
            if (!swe.IsSupportedType(sdmxObject))
            {
                throw new SdmxNotImplementedException("Unsupported Format for structure '" + sdmxObject.Urn + "'");
            }
            ISdmxObjects objects = new SdmxObjectsImpl();
            objects.AddIdentifiable(sdmxObject);
            IDictionary<string, IExternalMaintainableLinks> additionalLinksIDictionary = null;
            if (additionalLinks != null)
            {
                additionalLinksIDictionary = new Dictionary<string, IExternalMaintainableLinks>(1)
                {
                    { additionalLinks.MaintainableUrn, additionalLinks }
                };
            }
            swe.WriteStructures(objects, additionalLinksIDictionary, outStream);
        }
    }
}