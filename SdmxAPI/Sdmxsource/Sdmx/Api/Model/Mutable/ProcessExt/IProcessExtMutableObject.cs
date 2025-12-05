// -----------------------------------------------------------------------
// <copyright file="IProcessExtMutableObject.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ProcessExt;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// The Process Ext Mutable Object Interface.
    /// </summary>
    public interface IProcessExtMutableObject : IMaintainableMutableObject
    {
        /// <summary>
        ///     Gets a representation of itself in a @object which can not be modified, modifications to the mutable @object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new IProcessExtObject ImmutableInstance { get; }

        /// <summary>
        ///     Gets the process steps.
        /// </summary>
        IList<IProcessStepExtMutableObject> ProcessStepsExt { get; }

        /// <summary>
        ///     The add process step.
        /// </summary>
        /// <param name="processExtStep">
        ///     The process step.
        /// </param>
        void AddProcessExtStep(IProcessStepExtMutableObject processExtStep);

        /// <summary>
        /// Gets or sets the listen dictionary.
        /// </summary>
        IDictionary<string, string> Listen { get; set; }

        /// <summary>
        /// Gets or sets the variables dictionary.
        /// </summary>
        IDictionary<string, string> Variables { get; set; }

        /// <summary>
        /// Gets or sets the associations list.
        /// </summary>
        IList<IStructureReference> Associations { get; set; }

        /// <summary>
        /// Gets or sets the technical error step.
        /// </summary>
        string TechnicalErrorStep { get; set; }

    }
}
