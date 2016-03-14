// -----------------------------------------------------------------------
// <copyright file="DimensionMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.DataStructure
{
    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

    /// <summary>
    ///     DimensionMutableSuperObject class
    /// </summary>
    public class DimensionMutableSuperObject : ComponentMutableSuperObject, IDimensionMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionMutableSuperObject" /> class.
        /// </summary>
        /// <param name="dimension">The dimension.</param>
        public DimensionMutableSuperObject(IDimensionSuperObject dimension)
            : base(dimension)
        {
            FrequencyDimension = dimension.FrequencyDimension;
            MeasureDimension = dimension.MeasureDimension;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionMutableSuperObject" /> class.
        /// </summary>
        public DimensionMutableSuperObject()
        {
        }

        /// <summary>
        ///     Gets or sets a value indicating whether [count dimension].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [count dimension]; otherwise, <c>false</c>.
        /// </value>
        public bool CountDimension { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether [entity dimension].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [entity dimension]; otherwise, <c>false</c>.
        /// </value>
        public bool EntityDimension { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether [frequency dimension].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [frequency dimension]; otherwise, <c>false</c>.
        /// </value>
        public bool FrequencyDimension { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether [identity dimension].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [identity dimension]; otherwise, <c>false</c>.
        /// </value>
        public bool IdentityDimension { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether [measure dimension].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [measure dimension]; otherwise, <c>false</c>.
        /// </value>
        public bool MeasureDimension { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether [non observation time dimension].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [non observation time dimension]; otherwise, <c>false</c>.
        /// </value>
        public bool NonObservationTimeDimension { get; set; }
    }
}