// -----------------------------------------------------------------------
// <copyright file="DimensionSuperObject.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     DimensionSuperObject class
    /// </summary>
    public class DimensionSuperObject : ComponentSuperObject, IDimensionSuperObject
    {
        /// <summary>
        ///     The dimension bean
        /// </summary>
        private readonly IDimension dimensionBean;

        /// <summary>
        /// The hierarchical code list
        /// </summary>
        private readonly ISet<IHierarchicalCodelistSuperObject> hcls;

        /// <summary>
        ///     The is frequeny dimension
        /// </summary>
        private readonly bool isFrequenyDimension;

        /// <summary>
        ///     The is measure dimension
        /// </summary>
        private readonly bool isMeasureDimension;

        /// <summary>
        ///     The is time dimension
        /// </summary>
        private readonly bool isTimeDimension;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionSuperObject" /> class.
        /// </summary>
        /// <param name="dimension">The dimension.</param>
        /// <param name="codelist">The codelist.</param>
        /// <param name="concept">The concept.</param>
        public DimensionSuperObject(IDimension dimension, ICodelistSuperObject codelist, IConceptSuperObject concept)
            : this(dimension, codelist, concept, null)
        {
            dimensionBean = dimension;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DimensionSuperObject" /> class.
        /// </summary>
        /// <param name="dimension">The dimension.</param>
        /// <param name="codelist">The codelist.</param>
        /// <param name="concept">The concept.</param>
        /// <param name="hcls">The HCLS.</param>
        /// <exception cref="SdmxSemmanticException">Semantic exception</exception>
        public DimensionSuperObject(
            IDimension dimension, 
            ICodelistSuperObject codelist, 
            IConceptSuperObject concept, 
            ISet<IHierarchicalCodelistSuperObject> hcls)
            : base(dimension, codelist, concept)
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
            {
                // JAVA_REQUIRED_OBJECT_NULL
                throw new SdmxSemmanticException(
                    ExceptionCode.JavaPropertyNotFound, 
                    typeof(IConceptSuperObject).FullName);
            }
        }

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        /// <value>
        ///     The built from.
        /// </value>
        public new IDimension BuiltFrom
        {
            get
            {
                return dimensionBean;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether this <see cref="DimensionSuperObject" /> is frequency.
        /// </summary>
        /// <value>
        ///     <c>true</c> if frequency; otherwise, <c>false</c>.
        /// </value>
        public bool Frequency
        {
            get
            {
                return isFrequenyDimension;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the dimension is the frequency dimension, false otherwise.
        /// </summary>
        public bool FrequencyDimension
        {
            get
            {
                return isFrequenyDimension;
            }
        }

        /// <summary>
        ///     Gets the hierarchical codelists.
        /// </summary>
        /// <value>
        ///     The hierarchical codelists.
        /// </value>
        public ISet<IHierarchicalCodelistSuperObject> HierarchicalCodelists
        {
            get
            {
                return new HashSet<IHierarchicalCodelistSuperObject>(hcls);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the dimension is the measure dimension, false otherwise.
        /// </summary>
        public bool MeasureDimension
        {
            get
            {
                return this.isMeasureDimension;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether time dimension.
        /// </summary>
        public bool TimeDimension
        {
            get
            {
                return isTimeDimension;
            }
        }
    }
}