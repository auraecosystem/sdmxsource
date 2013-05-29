// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IConceptSuperObject.cs" company="EUROSTAT">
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
//   A concept is a characteristic.  It is the basic building block of data and metadata structures e.g all dimensions, attributes and 
//   dimensions in a data structure must reference a concept.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;

    #endregion


    /// <summary>
    /// A concept is a characteristic.  It is the basic building block of data and metadata structures e.g all dimensions, attributes and 
    /// dimensions in a data structure must reference a concept.
    /// </summary>
    public interface IConceptSuperObject : INameableSuperObject
    {
        #region Public Properties

        /// <summary>
        /// Return the concept object
        /// </summary>
        new IConceptObject BuiltFrom { get; }

        /// <summary>
        /// Returns the representation of this concept - this will return null if hasRepresentation() is false
        /// </summary>
        ICodelistSuperObject CoreRepresentation { get; }

        /// <summary>
        /// Returns the text format, which is typically present for an uncoded component (one which does not reference a codelist).
        /// </p>
        /// Returns null if there is no text format present
        /// </summary>
        ITextFormat TextFormat { get; }

        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// Returns true if this concept has core representation
        /// </summary>
        /// <returns>
        /// The boolean
        /// </returns>
        bool HasRepresentation();

        /// <summary>
        /// Returns true if this concept is a stand alone concept
        /// </summary>
        /// <returns>
        /// The boolean
        /// </returns>
        bool IsStandAloneConcept();

        #endregion

    }
}
