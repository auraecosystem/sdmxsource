/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/
/**
 * This class provides access to the structuralMetadataManager allowing classes extending this class
 * access to structures that they cross reference
 * @param <K>
 * @param <V>
 */

using System;
using Org.Sdmxsource.Sdmx.Api.Builder;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects
{
    /// <summary>
    /// StructureBuilder
    /// </summary>
    /// <typeparam name="TK">The type of the k.</typeparam>
    /// <typeparam name="TV">The type of the v.</typeparam>
    public abstract class StructureBuilder<TK, TV> : ISuperObjectBuilder<TK, TV> where TK : ISuperObject
        where TV : ISdmxObject
    {
        public TK Build(TV buildFrom, ISdmxObjectRetrievalManager objectRetrievalManager, ISuperObjects exitingObjects)
        {
            throw new NotImplementedException();
        }
    }
}