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

using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.DataStructure
{
    /// <summary>
    ///     DataStructureMutableSuperObject
    /// </summary>
    public class DataStructureMutableSuperObject : MaintainableMutableSuperObject, IDataStructureMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DataStructureMutableSuperObject" /> class.
        /// </summary>
        /// <param name="keyFamily">The key family.</param>
        public DataStructureMutableSuperObject(IDataStructureSuperObject keyFamily) : base(keyFamily)
        {
            if (keyFamily.Dimensions != null)
            {
                Dimensions = new List<IDimensionMutableSuperObject>();
                foreach (var dimensionSuperObject in keyFamily.Dimensions)
                {
                    Dimensions.Add(new DimensionMutableSuperObject(dimensionSuperObject));
                }
            }
            if (keyFamily.Attributes != null)
            {
                Attributes = new List<IAttributeMutableSuperObject>();
                foreach (var attributeSuperObject in keyFamily.Attributes)
                {
                    Attributes.Add(new AttributeMutableSuperObject(attributeSuperObject));
                }
            }
            if (keyFamily.Groups != null)
            {
                Groups = new List<IGroupMutableSuperObject>();
                foreach (var group in keyFamily.Groups)
                {
                    Groups.Add(new GroupMutableSuperObject(group));
                }
            }


            if (keyFamily.PrimaryMeasure != null)
            {
                PrimaryMeasure = new PrimaryMeasureMutableSuperObject(keyFamily.PrimaryMeasure);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataStructureMutableSuperObject" /> class.
        /// </summary>
        public DataStructureMutableSuperObject()
        {
        }

        public IList<IAttributeMutableSuperObject> Attributes { get; private set; }
        public IList<IDimensionMutableSuperObject> Dimensions { get; private set; }
        public IList<IGroupMutableSuperObject> Groups { get; private set; }
        public IPrimaryMeasureMutableSuperObject PrimaryMeasure { get; set; }
    }
}