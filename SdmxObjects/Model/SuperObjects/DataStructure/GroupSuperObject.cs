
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
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure
{
    public class GroupSuperObject : IdentifiableSuperObject, IGroupSuperObject
    {
        #region Fields

        /// <summary>
        /// The serial version uid
        /// </summary>
        private static long serialVersionUID = 1L;

        /// <summary>
        /// The attachment constraint reference
        /// </summary>
        private ICrossReference attachmentConstraintRef;

        /// <summary>
        /// The dimension
        /// </summary>
        private IList<IDimensionSuperObject> dimension = new List<IDimensionSuperObject>();

        /// <summary>
        /// The dimension map
        /// </summary>
        private IDictionary<string, IDimensionSuperObject> dimensionMap = new Dictionary<string, IDimensionSuperObject>();

        /// <summary>
        /// The identifier
        /// </summary>
        private string id; 

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupSuperObject"/> class.
        /// </summary>
        /// <param name="group">The group.</param>
        /// <param name="keyFamily">The key family.</param>
        public GroupSuperObject(IGroup group, IDataStructureSuperObject keyFamily)
            : base(group)
        {
            attachmentConstraintRef = group.AttachmentConstraintRef;
            foreach (string conceptId in group.DimensionRefs)
            {
                IDimensionSuperObject dim = keyFamily.GetDimensionById(conceptId);
                dimension.Add(dim);
                dimensionMap.Add(conceptId, dim);
            }
            id = group.Id;
        } 

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the attachment constraint ref.
        /// </summary>
        public ICrossReference AttachmentConstraintRef
        {
            get { return attachmentConstraintRef; }
        }

        /// <summary>
        /// Gets the dimension.
        /// </summary>
        public IList<IDimensionSuperObject> Dimensions
        {
            get { return new List<IDimensionSuperObject>(dimension); }
        }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public new string Id
        {
            get { return id; }
        } 

        #endregion

        #region Public Methods

        /// <summary>
        /// The get dimension by id.
        /// </summary>
        /// <param name="conceptId">The concept id.</param>
        /// <returns>
        /// The <see cref="IDimensionSuperObject" /> .
        /// </returns>
        public IDimensionSuperObject GetDimensionById(string conceptId)
        {
            return dimensionMap[conceptId];
        } 

        #endregion
    }
}
