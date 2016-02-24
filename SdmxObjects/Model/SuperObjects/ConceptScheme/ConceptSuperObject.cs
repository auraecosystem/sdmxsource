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
 * 
 */
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme
{
    /// <summary>
    /// ConceptSuperObject
    /// </summary>
    public class ConceptSuperObject : NameableSuperBeanImpl, IConceptSuperObject
    {
        #region Fields

        /// <summary>
        /// The serial version uid
        /// </summary>
        private static long serialVersionUID = 1L;

        /// <summary>
        /// The representation
        /// </summary>
        private ICodelistSuperObject representation;

        /// <summary>
        /// The text format
        /// </summary>
        private ITextFormat textFormat;

        /// <summary>
        /// The built from
        /// </summary>
        private IConceptObject builtFrom; 

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ConceptSuperObject"/> class.
        /// </summary>
        /// <param name="concept">The concept.</param>
        /// <param name="representation">The representation.</param>
        public ConceptSuperObject(IConceptObject concept, ICodelistSuperObject representation)
            : base(concept)
        {
            this.representation = representation;
            if (concept.CoreRepresentation != null)
            {
                textFormat = concept.CoreRepresentation.TextFormat;
            }
            builtFrom = concept;
        } 

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the representation of this concept - this will return null if <see cref="HasRepresentation" /> is false
        /// </summary>
        public ICodelistSuperObject CoreRepresentation
        {
            get { return representation; }
        }

        /// <summary>
        /// Gets a value indicating whether this concept has core representation
        /// </summary>
        public bool HasRepresentation
        {
            get { return representation != null; }
        }

        /// <summary>
        /// Gets a value indicating whether the concept is a stand alone concept
        /// </summary>
        public bool StandAloneConcept
        {
            get { return false; }
        }

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public new IConceptObject BuiltFrom
        {
            get { return builtFrom; }
        }

        /// <summary>
        /// Gets the text format.
        /// </summary>
        public ITextFormat TextFormat
        {
            get { return textFormat; }
        } 

        #endregion
    }
}
