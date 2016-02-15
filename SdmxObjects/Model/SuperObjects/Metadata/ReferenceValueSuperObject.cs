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
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Metadata;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata
{
    /**
     * ReferenceValue contains a value for a target reference object reference.
     * <p/>
     * When this is taken with its sibling elements, they identify the object or
     * objects to which the reported metadata apply.
     * 
     * The content of this will either be a reference to an identifiable object, a
     * data key, a reference to a data set, or a report period.
     */
    class ReferenceValueSuperObject : SuperObject, IReferenceValueSuperObject
    {
        #region Fields

        /// <summary>
        /// The serial version uid
        /// </summary>
        private static long serialVersionUID = 3931084247512860391L;

        /// <summary>
        /// The identifiable reference
        /// </summary>
        private IIdentifiableObject identifiableReference;

        /// <summary>
        /// The content constraint reference
        /// </summary>
        private IContentConstraintObject contentConstraintReference;

        /// <summary>
        /// The built from
        /// </summary>
        private IReferenceValue builtFrom; 

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ReferenceValueSuperObject"/> class.
        /// </summary>
        /// <param name="builtFrom">The built from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        public ReferenceValueSuperObject(IReferenceValue builtFrom,
            IIdentifiableRetrievalManager retrievalManager) :
            base(builtFrom)
        {
            this.builtFrom = builtFrom;
            if (builtFrom.IdentifiableReference != null)
            {
                identifiableReference = retrievalManager.GetIdentifiableObject(builtFrom.IdentifiableReference);
            }
            if (builtFrom.ContentConstraintReference != null)
            {
                contentConstraintReference =
                    retrievalManager.GetIdentifiableObject<IContentConstraintObject>(
                        builtFrom.ContentConstraintReference);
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
        public new IReferenceValue BuiltFrom
        {
            get { return builtFrom; }
        }

        /// <summary>
        /// Gets the content constraint that this structure references, returns null if there is no reference
        /// </summary>
        public IContentConstraintObject ContentConstraintReference
        {
            get { return contentConstraintReference; }
        }

        /// <summary>
        /// Gets a value indicating whether the reference is a content constraint reference, if true getContentConstraintReference() will return a not null value
        /// </summary>
        public bool ContentConstriantReference
        {
            get { return builtFrom.IsContentConstriantReference; }
        }

        /// <summary>
        /// Gets a list of data keys, will return an empty list if isDatasetReference() is false
        /// </summary>
        public IList<IDataKey> DataKeys
        {
            get { return builtFrom.DataKeys; }
        }

        /// <summary>
        /// Gets a value indicating whether the the reference value is a datakey reference, if true getDataKeys() will return 1 or more items
        /// </summary>
        public bool DatakeyReference
        {
            get { return builtFrom.DatakeyReference; }
        }

        /// <summary>
        /// Gets the dataset id.
        /// </summary>
        public string DatasetId
        {
            get { return builtFrom.DatasetId; }
        }

        /// <summary>
        /// Gets a value indicating whether the is a dataset reference, if true GetIdentifiableReference() AND getDatasetId() will NOT be null
        /// </summary>
        public bool DatasetReference
        {
            get { return builtFrom.DatasetReference; }
        }

        /// <summary>
        /// Gets the id of this reference value
        /// </summary>
        public string Id
        {
            get { return builtFrom.Id; }
        }

        /// <summary>
        /// Gets identifiable reference.
        /// </summary>
        public IIdentifiableObject IdentifiableReference
        {
            get { return identifiableReference; }
        }

        /// <summary>
        /// Gets a value indicating whether this is an identifiable structure reference, if true GetIdentifiableReference() will NOT be null
        /// </summary>
        public bool IsIdentifiableReference
        {
            get { return builtFrom.IsIdentifiableReference; }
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
                if (identifiableReference != null)
                {
                    returnSet.Add(identifiableReference.MaintainableParent);
                }
                if (contentConstraintReference != null)
                {
                    returnSet.Add(contentConstraintReference);
                }
                return returnSet;

            }
        } 
        #endregion
    }
}
