// -----------------------------------------------------------------------
// <copyright file="DimensionListMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The dimension list mutable core.
    /// </summary>
    [Serializable]
    public class DimensionListMutableCore : IdentifiableMutableCore, IDimensionListMutableObject
    {
        /// <summary>
        ///     The dimensions.
        /// </summary>
        private IList<IDimensionMutableObject> dimensions;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionListMutableCore" /> class.
        /// </summary>
        public DimensionListMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DimensionDescriptor))
        {
            this.dimensions = new List<IDimensionMutableObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionListMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public DimensionListMutableCore(IDimensionList objTarget)
            : base(objTarget)
        {
            this.dimensions = new List<IDimensionMutableObject>();
            if (objTarget.Dimensions != null)
            {
                foreach (IDimension currentDimension in objTarget.Dimensions)
                {
                    this.dimensions.Add(new DimensionMutableCore(currentDimension));
                }
            }
        }

        /// <summary>
        ///     Gets the dimensions.
        /// </summary>
        public IList<IDimensionMutableObject> Dimensions
        {
            get
            {
                return this.dimensions;
            }
        }

        /// <summary>
        ///     The add dimension.
        /// </summary>
        /// <param name="dimension">
        ///     The dimension.
        /// </param>
        public void AddDimension(IDimensionMutableObject dimension)
        {
            if (this.dimensions == null)
            {
                this.dimensions = new List<IDimensionMutableObject>();
            }

            this.dimensions.Add(dimension);
        }
    }
}