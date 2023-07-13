// -----------------------------------------------------------------------
// <copyright file="DimensionMutableCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The dimension mutable core.
    /// </summary>
    [Serializable]
    public class DimensionMutableCore : ComponentMutableCore, IDimensionMutableObject
    {
        /// <summary>
        ///     The concept role.
        /// </summary>
        private readonly IList<IStructureReference> _conceptRole;

        /// <summary>
        ///     The frequency dimension.
        /// </summary>
        private bool _frequencyDimension;

        /// <summary>
        ///     The measure dimension.
        /// </summary>
        private bool _measureDimension;

        /// <summary>
        ///     The time dimension.
        /// </summary>
        private bool _timeDimension;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionMutableCore" /> class.
        /// </summary>
        public DimensionMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dimension))
        {
            this._conceptRole = new List<IStructureReference>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public DimensionMutableCore(IDimension objTarget)
            : base(objTarget)
        {
            this._conceptRole = new List<IStructureReference>();
            this._measureDimension = objTarget.MeasureDimension;
            this._frequencyDimension = objTarget.FrequencyDimension;
            this._timeDimension = objTarget.TimeDimension;
            if (objTarget.ConceptRole != null)
            {
                foreach (ICrossReference currentConceptRole in objTarget.ConceptRole)
                {
                    this._conceptRole.Add(currentConceptRole.CreateMutableInstance());
                }
            }
        }

        /// <summary>
        ///     Gets the concept role.
        /// </summary>
        public IList<IStructureReference> ConceptRole
        {
            get
            {
                return this._conceptRole;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether frequency dimension.
        /// </summary>
        public bool FrequencyDimension
        {
            get
            {
                return this._frequencyDimension;
            }

            set
            {
                this._frequencyDimension = value;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether measure dimension.
        /// </summary>
        public bool MeasureDimension
        {
            get
            {
                return this._measureDimension;
            }

            set
            {
                if (value)
                {
                    this.StructureType = SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MeasureDimension);
                }

                this._measureDimension = value;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether time dimension.
        /// </summary>
        public bool TimeDimension
        {
            get
            {
                return this._timeDimension;
            }

            set
            {
                if (value)
                {
                    this.StructureType = SdmxStructureType.GetFromEnum(SdmxStructureEnumType.TimeDimension);
                }

                this._timeDimension = value;
            }
        }
        /// <inheritdoc/>

        public override bool Mandatory => false;

        /// <summary>
        /// Adds a concept Role to the existing list of concept roles
        /// </summary>
        /// <param name="structureReference"></param>
        public override void AddConceptRole(IStructureReference structureReference)
        {
            _conceptRole.Add(structureReference);
        }
        /// <inheritdoc/>

        public override IComponentMutableObject SetMandatory(bool assignmentStatus)
        {
            // AssignmentStatus is always mandatory so cannot be set
            return this;
        }
    }
}