// -----------------------------------------------------------------------
// <copyright file="IInputOutputExtObject.cs" company="EUROSTAT">
//   Date Created : 2025-11-24
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt
{
    using System.Collections.Generic;
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     An InputOutputObject defines an input OR an output to a ProcessStep.
    ///     <p />
    ///     The InputOutputObject has a local id, and references any SDMX Identifiable Structure
    /// </summary>  
    /// <seealso cref="IProcessStepExtObject" />
    public interface IInputOutputExtObject : IAnnotableObject
    {
        /// <summary>
        ///     Gets the localID attribute is an optional identification for the input or output within the process.
        /// </summary>
        /// <value> </value>
        string LocalId { get; }
     
        /// <summary>
        ///    Gets the href
        /// </summary>
        string Href { get; }

        /// <summary>
        ///   Check if is type wait
        /// </summary>
        bool IsWait { get; }

        /// <summary>
        ///   Get the Type
        /// </summary>
        public string Type { get; }

        /// <summary>
        ///    Gets or sets the parameters
        /// </summary>
        public IDictionary<string, object> Parameters { get; }
    }
}