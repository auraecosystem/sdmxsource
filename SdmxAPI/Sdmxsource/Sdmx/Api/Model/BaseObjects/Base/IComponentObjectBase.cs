// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IComponentObjectBase.cs" company="EUROSTAT">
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
//   A component is something that can be conceptualised and where the values of the component
//   can also be taken from a Codelist, an example is a Dimensions
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.BaseObjects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     A component is something that can be conceptualised and where the values of the component
    ///     can also be taken from a Codelist, an example is a Dimensions
    /// </summary>
    public interface IComponentObjectBase : IIdentifiableObjectBase
    {
        #region Public Properties

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        new IComponent BuiltFrom { get; }

        /// <summary>
        ///     Gets the concept, this is mandatory and will always return a value
        /// </summary>
        /// <value> </value>
        IConceptObjectBase Concept { get; }

        /// <summary>
        ///     Gets the text format, this may be null if there is none
        /// </summary>
        /// <value> </value>
        ITextFormat TextFormat { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the codelist, this may be null if there is none
        /// </summary>
        /// <param name="useConceptIfRequired">
        /// if the representation is uncoded, but the concept has default representation, then the codelist for the concept will be returned if this parameter is set to true
        /// </param>
        /// <returns>
        /// The <see cref="ICodelistObjectBase"/> .
        /// </returns>
        ICodelistObjectBase GetCodelist(bool useConceptIfRequired);

        #endregion
    }
}