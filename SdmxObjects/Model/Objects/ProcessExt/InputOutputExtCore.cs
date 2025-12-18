// -----------------------------------------------------------------------
// <copyright file="InputOutputExtCore.cs" company="EUROSTAT">
//   Date Created : 2025-11-25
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.ProcessExt
{
    using System;
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ProcessExt;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The input output core.
    /// </summary>
    public class InputOutputExtCore : AnnotableCore, IInputOutputExtObject
    {
   
        private readonly string _localId;  
        private readonly bool _isWait;
        private readonly string _href;
        private readonly IDictionary<string, object> _parameters = new Dictionary<string, object>();
     
        /// <summary>
        ///     Initializes a new instance of the <see cref="InputOutputExtCore" /> class.
        /// </summary>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="mutableObject">
        ///     The mutable object.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="mutableObject"/> is <see langword="null" />.</exception>
        public InputOutputExtCore(IIdentifiableObject parent, IInputOutputExtMutableObject mutableObject)
            : base(mutableObject, parent)
        {
            if (mutableObject == null)
            {
                throw new ArgumentNullException("mutableObject");
            }

            _localId = mutableObject.LocalId;    
            _href = mutableObject.Href;
            _isWait = mutableObject.IsWait;
     
            if (mutableObject.Parameters != null)
            {
                _parameters = mutableObject.Parameters;
            }
            
        }
  
        /// <summary>
        ///     Gets the local id.
        /// </summary>
        public string LocalId => _localId;
       
        /// <inheritdoc/>
        public bool IsWait => _isWait;
        
        /// <inheritdoc/>
        public string Type => IsWait ? "wait" : string.Empty;

        /// <inheritdoc/>
        public string Href => _href;

        /// <inheritdoc/>
        public IDictionary<string, object> Parameters => _parameters;

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                var that = (IInputOutputExtObject)sdmxObject;            
                if (!ObjectUtil.Equivalent(this._localId, that.LocalId))
                {
                    return false;
                }

                return this.DeepEqualsInternalAnnotable(that, includeFinalProperties);
            }

            return false;
        }

    }
}