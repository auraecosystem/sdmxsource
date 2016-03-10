// -----------------------------------------------------------------------
// <copyright file="IComplexNameableReference.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     Represents a complex namable reference
    /// </summary>
    public interface IComplexNameableReference
    {
        /// <summary>
        ///     Gets an annotation reference
        /// </summary>
        IComplexAnnotationReference AnnotationReference { get; }

        /// <summary>
        ///     Gets a description reference for a NameableObject
        /// </summary>
        IComplexTextReference DescriptionReference { get; }

        /// <summary>
        ///     Gets a name reference
        /// </summary>
        /// <returns></returns>
        IComplexTextReference NameReference { get; }

        /// <summary>
        ///     Gets the structure type that is being referenced, this can not be null
        /// </summary>
        SdmxStructureType ReferencedStructureType { get; }
    }
}