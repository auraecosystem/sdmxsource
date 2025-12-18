// -----------------------------------------------------------------------
// <copyright file="ComputationExtExtMutableCore.cs" company="EUROSTAT">
//   Date Created : 2025-11-24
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.ProcessExt
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ProcessExt;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Process;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The computation mutable core.
    /// </summary>
    [Serializable]
    public class ComputationExtMutableCore : AnnotableMutableCore, IComputationExtMutableObject
    {
        /// <summary>
        ///     The description.
        /// </summary>
        private string _description;

        /// <summary>
        ///     The software package.
        /// </summary>
        private string _softwarePackage;

        /// <summary>
        ///     The software version.
        /// </summary>
        private string _softwareVersion;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComputationExtMutableCore" /> class.
        /// </summary>
        public ComputationExtMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ComputationExt))
        {            
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComputationExtMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public ComputationExtMutableCore(IComputationExtObject objTarget)
            : base(objTarget)
        {
            _description = objTarget.Description;          
            _softwarePackage = objTarget.SoftwarePackage;
            _softwareVersion = objTarget.SoftwareVersion;        
        }

        /// <summary>
        ///     Gets or sets the description.
        /// </summary>
        public string Description
        {
            get 
            {
                return _description;
            } 
            set 
            {
                _description = value;
            }
        }


        /// <summary>
        ///     Gets or sets the software package.
        /// </summary>
        public string SoftwarePackage
        {
            get
            {
                return this._softwarePackage;
            }

            set
            {
                this._softwarePackage = value;
            }
        }

        /// <summary>
        ///     Gets or sets the software version.
        /// </summary>
        public  string SoftwareVersion
        {
            get
            {
                return this._softwareVersion;
            }

            set
            {
                this._softwareVersion = value;
            }
        }
    }
}