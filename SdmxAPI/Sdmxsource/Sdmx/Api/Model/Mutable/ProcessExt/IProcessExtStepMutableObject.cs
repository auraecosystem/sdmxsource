// -----------------------------------------------------------------------
// <copyright file="IProcessExtStepMutableObject.cs" company="EUROSTAT">
//   Date Created : 2025-11-23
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.ProcessExt
{
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;

    /// <summary>
    /// The Process Ext Step Mutable Object Interface.
    /// </summary>
    public interface IProcessStepExtMutableObject : INameableMutableObject
    {
     
        /// <summary>
        ///   Gets or sets the name
        /// </summary>
        string Name { get; set; }

        /// <summary>
        ///     Gets or sets the computation.
        /// </summary>
        IComputationExtMutableObject Computation { get; set; }

        /// <summary>
        ///     Gets the input.
        /// </summary>
        IList<IInputOutputExtMutableObject> Input { get; }

        /// <summary>
        ///     Gets the output.
        /// </summary>
        IList<IInputOutputExtMutableObject> Output { get; }

        /// <summary>
        /// Gets the required
        /// </summary>
        IList<string> Required {  get; }
       
        /// <summary>
        ///    The add input 
        /// </summary>
        /// <param name="input"></param>
        void AddInput(IInputOutputExtMutableObject input);

        /// <summary>
        ///   The add output
        /// </summary>
        /// <param name="output"></param>
        void AddOutput(IInputOutputExtMutableObject output);
    }
}
