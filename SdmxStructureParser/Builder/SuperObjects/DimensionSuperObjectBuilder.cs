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

using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;

namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects
{
    /// <summary>
    ///     DimensionSuperObjectBuilder
    /// </summary>
    public class DimensionSuperObjectBuilder : ComponentSuperObjectBuilder<IDimensionSuperObject, IDimension>
    {
        public IDimensionSuperObject Build(IDimension buildFrom,
            ISdmxObjectRetrievalManager retrievalManager,
            ISuperObjects existingBeans)
        {
            if (existingBeans == null)
            {
                existingBeans = new Util.Objects.Container.SuperObjects();
            }
            var concept = GetConcept(buildFrom, retrievalManager, existingBeans);
            if (buildFrom.MeasureDimension)
            {
                //IMPORTANT - THIS NEEDS TO GET THE CONCEPT SCHEME IF IT HAS ONE
                return new DimensionSuperObject(buildFrom, null, concept);
            }
            var codelist = GetCodelist(buildFrom, retrievalManager, existingBeans);
            return new DimensionSuperObject(buildFrom, codelist, concept);
        }
    }
}