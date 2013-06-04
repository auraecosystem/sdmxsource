// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IInputOutputObject.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   An InputOutputObject defines an input OR an output to a ProcessStep.
//   <p />
//   The InputOutputObject has a local id, and references any SDMX Identifiable Structure
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Process
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     An InputOutputObject defines an input OR an output to a ProcessStep.
    ///     <p />
    ///     The InputOutputObject has a local id, and references any SDMX Identifiable Structure
    /// </summary>
    /// <seealso cref="T:Org.Sdmxsource.Sdmx.Api.Model.Objects.Process.IProcessStepObject" />
    public interface IInputOutputObject : IAnnotableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets the localID attribute is an optional identification for the input or output within the process.
        /// </summary>
        /// <value> </value>
        string LocalId { get; }

        /// <summary>
        ///     Gets the reference to the input / output structure.  This can refernece any identifiable structure and will not be null.
        /// </summary>
        /// <value> </value>
        ICrossReference StructureReference { get; }

        #endregion
    }
}