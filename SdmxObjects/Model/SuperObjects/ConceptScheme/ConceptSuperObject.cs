// -----------------------------------------------------------------------
// <copyright file="ConceptSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.ConceptScheme
{
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     ConceptSuperObject class
    /// </summary>
    public class ConceptSuperObject : NameableSuperObject, IConceptSuperObject
    {
        /// <summary>
        ///     The built from
        /// </summary>
        private readonly IConceptObject builtFrom;

        /// <summary>
        ///     The representation
        /// </summary>
        private readonly ICodelistSuperObject representation;

        /// <summary>
        ///     The text format
        /// </summary>
        private readonly ITextFormat textFormat;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptSuperObject" /> class.
        /// </summary>
        /// <param name="concept">The concept.</param>
        /// <param name="representation">The representation.</param>
        public ConceptSuperObject(IConceptObject concept, ICodelistSuperObject representation)
            : base(concept)
        {
            this.representation = representation;
            if (concept.CoreRepresentation != null)
            {
                textFormat = concept.CoreRepresentation.TextFormat;
            }

            builtFrom = concept;
        }

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        /// <value>
        ///     The built from.
        /// </value>
        public new IConceptObject BuiltFrom
        {
            get
            {
                return builtFrom;
            }
        }

        /// <summary>
        ///     Gets the representation of this concept - this will return null if <see cref="HasRepresentation" /> is false
        /// </summary>
        public ICodelistSuperObject CoreRepresentation
        {
            get
            {
                return representation;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether this concept has core representation
        /// </summary>
        public bool HasRepresentation
        {
            get
            {
                return representation != null;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the concept is a stand alone concept
        /// </summary>
        public bool StandAloneConcept
        {
            get
            {
                return false;
            }
        }

        /// <summary>
        ///     Gets the text format.
        /// </summary>
        public ITextFormat TextFormat
        {
            get
            {
                return textFormat;
            }
        }
    }
}