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

using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Metadata;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata
{
    /// <summary>
    /// MetadataSuperObject
    /// </summary>
    public class MetadataSuperObject : SuperObject, IMetadataSuperObject
    {
        #region Fields

        /// <summary>
        /// The serial version uid
        /// </summary>
        private static long serialVersionUID = 6910821802418090357L;

        /// <summary>
        /// The metadata set
        /// </summary>
        private IList<IMetadataSetSuperObject> metadataSet = new List<IMetadataSetSuperObject>();

        /// <summary>
        /// The built from
        /// </summary>
        private IMetadata builtFrom;

        #endregion

        #region Constructor and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataSuperObject"/> class.
        /// </summary>
        /// <param name="builtFrom">The built from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        public MetadataSuperObject(IMetadata builtFrom,
                IIdentifiableRetrievalManager retrievalManager)
            : base(builtFrom)
        {
            this.builtFrom = builtFrom;
            foreach (IMetadataSet currentMS in builtFrom.MetadataSet)
            {
                metadataSet.Add(new MetadataSetSuperObject(currentMS, retrievalManager));
            }
        }
        
        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public new IMetadata BuiltFrom
        {
            get { return builtFrom; }
        }

        /// <summary>
        /// Gets the metadata set.
        /// </summary>
        public IList<IMetadataSetSuperObject> MetadataSet
        {
            get { return new List<IMetadataSetSuperObject>(metadataSet); }
        }

        /// <summary>
        /// Gets the composite objects.
        /// </summary>
        /// <value>
        /// The composite objects.
        /// </value>
        public new ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                ISet<IMaintainableObject> returnSet = base.CompositeObjects;
                if (metadataSet != null)
                {
                    foreach (IMetadataSetSuperObject mds in metadataSet)
                    {
                        foreach (IMaintainableObject co in mds.CompositeObjects)
                        {
                            returnSet.Add(co);
                        }
                    }
                }
                return returnSet;
            }
        }
        
        #endregion

    }
}
