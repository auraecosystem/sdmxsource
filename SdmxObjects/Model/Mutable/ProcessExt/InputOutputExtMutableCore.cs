// -----------------------------------------------------------------------
// <copyright file="InputOutputExtMutableCore.cs" company="EUROSTAT">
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
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ProcessExt;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The input output mutable core.
    /// </summary>
    [Serializable]
    public class InputOutputExtMutableCore : AnnotableMutableCore, IInputOutputExtMutableObject
    {
        /// <summary>
        ///     The _local id.
        /// </summary>
        private string _localId;

        
        /// <summary>
        ///     Initializes a new instance of the <see cref="InputOutputExtMutableCore" /> class.
        /// </summary>
        public InputOutputExtMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.InputOutputExt))
        {
            Parameters = new Dictionary<string, object>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="InputOutputExtMutableCore" /> class.
        /// </summary>
        /// <param name="inputOutputObject">
        ///     The inputOutputObject.
        /// </param>
        public InputOutputExtMutableCore(IInputOutputExtObject inputOutputObject)
            : base(inputOutputObject)
        {
            LocalId = inputOutputObject.LocalId;  
            Href = inputOutputObject.Href;
            IsWait = inputOutputObject.IsWait;
            Parameters = new Dictionary<string, object>();
            if (inputOutputObject.Parameters != null) 
            {
                Parameters = inputOutputObject.Parameters;
            }
            
        }

        /// <summary>
        ///     Gets or sets the local id.
        /// </summary>
        public string LocalId
        {
            get
            {
                return _localId;
            }

            set
            {
                _localId = value;
            }
        }
       

        /// <inheritdoc/>
        public string Href { get; set; }
        /// <inheritdoc/>
        public IDictionary<string, object> Parameters { get; set; }

        /// <inheritdoc/>
        public bool IsWait { get; set; }

        public string Type { get; set; }
    }
}