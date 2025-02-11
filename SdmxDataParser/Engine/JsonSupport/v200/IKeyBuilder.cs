// -----------------------------------------------------------------------
// <copyright file="IKeyBuilder.cs" company="EUROSTAT">
//   Date Created : 2025-01-20
//   Copyright (c) 2012, 2025 by the European Union.
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxDataParser.
// 
//     SdmxDataParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxDataParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxDataParser.  If not, see <http://www.gnu.org/licenses/>.
// 
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using Org.Sdmxsource.Sdmx.Api.Model.Data;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

/// <summary>
/// Interface for building <see cref="IKeyable"/>
/// </summary>
internal interface IKeyBuilder
{
    /// <summary>
    /// The dimension id and value
    /// </summary>
    /// <param name="dimensionKeyValue"></param>
    IKeyBuilder WithKeyValue(IKeyValue dimensionKeyValue);
    IKeyBuilder WithAttributeValue(IKeyValue attributeKeyValue);
    IKeyBuilder WithMeasureValue(IKeyValue measureValueKey);
    IKeyBuilder WithAnnotations(params IAnnotation[] annotations);
    IKeyBuilder WithDataflow(IDataflowObject dataflowObject);
    IKeyBuilder WithDataStructure(IDataStructureObject dataStructureObject);
    JsonKeyEntry Build();
}