// -----------------------------------------------------------------------
// <copyright file="IReportedAttributeSuperObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Metadata
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    #endregion

    /// <summary>
    ///     The ReportedAttributeBase interface.
    /// </summary>
    public interface IReportedAttributeSuperObject : ISuperObject
    {
        /// <summary>
        ///     Gets the IReferenceValue that was used to build this Base object - Override from parent
        /// </summary>
        new IReportedAttributeObject BuiltFrom { get; }

        /// <summary>
        ///     Gets the codelist.
        /// </summary>
        ICodelistObject Codelist { get; }

        /// <summary>
        ///     Gets the concept.
        /// </summary>
        IConceptObject Concept { get; }

        /// <summary>
        ///     Gets a value indicating whether this is the coded representation.
        /// </summary>
        bool HasCodedRepresentation { get; }

        /// <summary>
        /// Gets a value indicating whether the IReportedAttributeObject has a simple value, in which case getSimpleValue will
        /// return a not null value
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has simple value; otherwise, <c>false</c>.
        /// </value>
        bool HasSimpleValue { get; }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        string Id { get; }

        /// <summary>
        ///     Gets the metadata text.
        /// </summary>
        /// <returns>a list of structured texts for this component - will return an empty list if no Texts exist.</returns>
        IList<ITextTypeWrapper> MetadataText { get; }

        /// <summary>
        ///     Gets a value indicating whether the getMetadataText returns an empty list
        /// </summary>
        /// <value> </value>
        bool Presentational { get; }

        /// <summary>
        ///     Gets the reported attributes.
        /// </summary>
        /// <returns>child attributes</returns>
        IList<IReportedAttributeSuperObject> ReportedAttributes { get; }

        /// <summary>
        ///     Gets a simple value for this attribute, returns null if there is no simple value
        /// </summary>
        /// <value> </value>
        string SimpleValue { get; }
    }
}