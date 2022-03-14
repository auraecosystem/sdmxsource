// -----------------------------------------------------------------------
// <copyright file="MeasureMutableCore.cs" company="EUROSTAT">
//   Date Created : 2021-10-18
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
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The measure list mutable core.
    /// </summary>
    [Serializable]
    public class MeasureMutableCore : ComponentMutableCore, IMeasureMutableObject
    {
        private UsageType? _usage;
        private readonly IList<IStructureReference> _conceptRoles = new List<IStructureReference>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="MeasureListMutableCore" /> class.
        /// </summary>
        public MeasureMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Measure))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MeasureListMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public MeasureMutableCore(IMeasure objTarget)
            : base(objTarget)
        {
            if (objTarget.ConceptRoles != null)
            {
                foreach(var conceptRole in objTarget.ConceptRoles)
                {
                    this._conceptRoles.Add(conceptRole.CreateMutableInstance());
                }
            }
            this._usage = objTarget.Usage;
        }

        /// <inheritdoc/>
        public UsageType? Usage
        {
            get => this._usage;
            set => this._usage = value;
        }

        /// <inheritdoc/>
        public IList<IStructureReference> ConceptRoles => this._conceptRoles;
    }
}