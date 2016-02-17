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

using System;
using System.Collections.Generic;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure
{
    /// <summary>
    /// DimensionSuperObject
    /// </summary>
    public class DimensionSuperObject : ComponentSuperObject, IDimensionSuperObject
    {
        #region Fields

        /// <summary>
        /// The serial version uid
        /// </summary>
        private static long serialVersionUID = 1L;

        /// <summary>
        /// </summary>
        private ISet<IHierarchicalCodelistSuperObject> hcls;

        /// <summary>
        /// The is frequeny dimension
        /// </summary>
        private bool isFrequenyDimension;

        /// <summary>
        /// The is measure dimension
        /// </summary>
        private bool isMeasureDimension;

        /// <summary>
        /// The is time dimension
        /// </summary>
        private bool isTimeDimension;

        /// <summary>
        /// The dimension bean
        /// </summary>
        private IDimension dimensionBean; 

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DimensionSuperObject"/> class.
        /// </summary>
        /// <param name="dimension">The dimension.</param>
        /// <param name="codelist">The codelist.</param>
        /// <param name="concept">The concept.</param>
        public DimensionSuperObject(IDimension dimension, ICodelistSuperObject codelist, 
            IConceptSuperObject concept)
            : this(dimension, codelist, concept, null)
        {
		    dimensionBean = dimension;
	    }

        /// <summary>
        /// Initializes a new instance of the <see cref="DimensionSuperObject"/> class.
        /// </summary>
        /// <param name="dimension">The dimension.</param>
        /// <param name="codelist">The codelist.</param>
        /// <param name="concept">The concept.</param>
        /// <param name="hcls">The HCLS.</param>
        /// <exception cref="SdmxSemmanticException"></exception>
	    public DimensionSuperObject(IDimension dimension,
			    ICodelistSuperObject codelist, IConceptSuperObject concept,
			    ISet<IHierarchicalCodelistSuperObject> hcls) :
            base (dimension, codelist, concept)
        {
		    dimensionBean = dimension;
		    isFrequenyDimension = dimension.FrequencyDimension;
		    isMeasureDimension = dimension.MeasureDimension;
		    isTimeDimension = dimension.TimeDimension;

		    this.hcls = hcls;
		    if (hcls == null) 
            {
			    this.hcls = new HashSet<IHierarchicalCodelistSuperObject>();
		    }
		    if (concept == null) 
            {//JAVA_REQUIRED_OBJECT_NULL
			    throw new SdmxSemmanticException(
					    ExceptionCode.JavaPropertyNotFound, typeof(IConceptSuperObject).FullName);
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
        public new IDimension BuiltFrom
        {
            get { return dimensionBean; }
        }

        /// <summary>
        /// Gets a value indicating whether this <see cref="DimensionSuperObject"/> is frequency.
        /// </summary>
        /// <value>
        ///   <c>true</c> if frequency; otherwise, <c>false</c>.
        /// </value>
        public bool Frequency
        {
            get { return isFrequenyDimension; }
        }

        /// <summary>
        /// Gets a value indicating whether the dimension is the frequency dimension, false otherwise.
        /// </summary>
        public bool FrequencyDimension
        {
            get { return isFrequenyDimension; }
        }

        /// <summary>
        /// Gets a value indicating whether the dimension is the measure dimension, false otherwise.
        /// </summary>
        public bool MeasureDimension
        {
            get { return this.isMeasureDimension; }
        }

        /// <summary>
        /// Gets a value indicating whether time dimension.
        /// </summary>
        public bool TimeDimension
        {
            get { return isTimeDimension; }
        }

        /// <summary>
        /// Gets the hierarchical codelists.
        /// </summary>
        /// <value>
        /// The hierarchical codelists.
        /// </value>
        public ISet<IHierarchicalCodelistSuperObject> HierarchicalCodelists
        {
            get { return new HashSet<IHierarchicalCodelistSuperObject>(hcls); }
        }

        #endregion
    }
}
