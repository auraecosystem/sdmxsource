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

using System;
using System.Collections.Generic;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme
{
    /// <summary>
    /// ConceptSchemeSuperObject
    /// </summary>
    public class ConceptSchemeSuperObject :  MaintainableSuperObject, IConceptSchemeSuperObject
    {
        #region Fields

        /// <summary>
        /// The serial version uid
        /// </summary>
        private static long serialVersionUID = 1L;

	    /// <summary>
	    /// The concepts
	    /// </summary>
	    private ISet<IConceptSuperObject> concepts;

	    /// <summary>
	    /// The concept scheme bean
	    /// </summary>
	    private IConceptSchemeObject conceptSchemeBean;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ConceptSchemeSuperObject"/> class.
        /// </summary>
        /// <param name="conceptSchemeType">Type of the concept scheme.</param>
        /// <param name="representations">The representations.</param>
        /// <exception cref="SdmxSemmanticException"></exception>
        
		public ConceptSchemeSuperObject(IConceptSchemeObject conceptSchemeType,
            IDictionary<IConceptObject, ICodelistSuperObject> representations)
            : base(conceptSchemeType)
        {
            if (conceptSchemeType == null)
            {
                throw new ArgumentException(//.JAVA_REQUIRED_OBJECT_NULL,
                    typeof (IConceptSchemeObject).FullName);
            }
            conceptSchemeBean = conceptSchemeType;
            concepts = new HashSet<IConceptSuperObject>();
            if (conceptSchemeType.Items != null)
            {
                foreach (IConceptObject currentConcept in conceptSchemeType.Items)
                {
                    ICodelistSuperObject codelistSuperObject;
                    representations.TryGetValue(currentConcept, out codelistSuperObject);
                    IConceptSuperObject concept = new ConceptSuperObject(currentConcept,codelistSuperObject);
                    concepts.Add(concept);
                }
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
        public new IConceptSchemeObject BuiltFrom
        {
            get { return conceptSchemeBean; }
        }

        /// <summary>
        /// Gets the concepts.
        /// </summary>
        /// <value>
        /// The concepts.
        /// </value>
        public ISet<IConceptSuperObject> Concepts
        {
            get { return new HashSet<IConceptSuperObject>(concepts); }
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
		        returnSet.Add(conceptSchemeBean);
                foreach (IConceptSuperObject concept in concepts) 
                {
                    foreach (IMaintainableObject obConcept in concept.CompositeObjects)
                    {
                        returnSet.Add(obConcept);
                    }
                }
		        return returnSet; 
            }
        } 

	    #endregion
    }
}
