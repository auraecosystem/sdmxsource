// -----------------------------------------------------------------------
// <copyright file="IConceptSuperObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;

    #endregion

    /// <summary>
    ///     A concept is a characteristic.  It is the basic building block of data and metadata structures e.g all dimensions,
    ///     attributes and
    ///     dimensions in a data structure must reference a concept.
    /// </summary>
    public interface IConceptSuperObject : INameableSuperObject
    {
        /// <summary>
        ///     Gets the built from.
        /// </summary>
        new IConceptObject BuiltFrom { get; }

        /// <summary>
        ///     Gets the representation of this concept - this will return null if <see cref="HasRepresentation" /> is false
        /// </summary>
        /// <value> </value>
        ICodelistSuperObject CoreRepresentation { get; }

        /// <summary>
        ///     Gets a value indicating whether this concept has core representation
        /// </summary>
        bool HasRepresentation { get; }

        /// <summary>
        ///     Gets a value indicating whether the concept is a stand alone concept
        /// </summary>
        /// <value> </value>
        bool StandAloneConcept { get; }

        /// <summary>
        ///     Gets the text format.
        /// </summary>
        ITextFormat TextFormat { get; }
    }
}