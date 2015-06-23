// -----------------------------------------------------------------------
// <copyright file="IComplexNameableReference.cs" company="EUROSTAT">
//   Date Created : 2013-02-20
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxAPI.
// 
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion


    /// <summary>
    /// Represents a complex namable reference
    /// </summary>
    public interface IComplexNameableReference
    {
        #region Public Properties

        /// <summary>
        /// Gets the structure type that is being referenced, this can not be null
        /// </summary>
        SdmxStructureType ReferencedStructureType { get; }

        /// <summary>
        /// Gets an annotation reference
        /// </summary>
        IComplexAnnotationReference AnnotationReference { get; }

        /// <summary>
        /// Gets a name reference
        /// </summary>
        /// <returns></returns>
        IComplexTextReference NameReference { get; }

        /// <summary>
        /// Gets a description reference for a NameableObject
        /// </summary>
        IComplexTextReference DescriptionReference { get; }

        #endregion
    }
}
