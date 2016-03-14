// -----------------------------------------------------------------------
// <copyright file="DataStructureMutableSuperObject.cs" company="EUROSTAT">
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
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

    /// <summary>
    ///     DataStructureMutableSuperObject class
    /// </summary>
    public class DataStructureMutableSuperObject : MaintainableMutableSuperObject, IDataStructureMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DataStructureMutableSuperObject" /> class.
        /// </summary>
        /// <param name="keyFamily">The key family.</param>
        public DataStructureMutableSuperObject(IDataStructureSuperObject keyFamily)
            : base(keyFamily)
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

        /// <summary>
        /// Gets the attributes.
        /// </summary>
        public IList<IAttributeMutableSuperObject> Attributes { get; private set; }

        /// <summary>
        /// Gets the dimensions.
        /// </summary>
        public IList<IDimensionMutableSuperObject> Dimensions { get; private set; }

        /// <summary>
        /// Gets the groups.
        /// </summary>
        public IList<IGroupMutableSuperObject> Groups { get; private set; }

        /// <summary>
        /// Gets or sets the primary measure.
        /// </summary>
        public IPrimaryMeasureMutableSuperObject PrimaryMeasure { get; set; }
    }
}