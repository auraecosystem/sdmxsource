// -----------------------------------------------------------------------
// <copyright file="ConceptSchemeSuperObject.cs" company="EUROSTAT">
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
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     ConceptSchemeSuperObject
    /// </summary>
    public class ConceptSchemeSuperObject : MaintainableSuperObject, IConceptSchemeSuperObject
    {
        /// <summary>
        ///     The concepts
        /// </summary>
        private readonly ISet<IConceptSuperObject> concepts;

        /// <summary>
        ///     The concept scheme bean
        /// </summary>
        private readonly IConceptSchemeObject conceptSchemeBean;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptSchemeSuperObject" /> class.
        /// </summary>
        /// <param name="conceptSchemeType">Type of the concept scheme.</param>
        /// <param name="representations">The representations.</param>
        /// <exception cref="SdmxSemmanticException"></exception>
        public ConceptSchemeSuperObject(
            IConceptSchemeObject conceptSchemeType, 
            IDictionary<IConceptObject, ICodelistSuperObject> representations)
            : base(conceptSchemeType)
        {
            if (conceptSchemeType == null)
            {
                throw new ArgumentException(

                    // .JAVA_REQUIRED_OBJECT_NULL,
                    typeof(IConceptSchemeObject).FullName);
            }

            conceptSchemeBean = conceptSchemeType;
            concepts = new HashSet<IConceptSuperObject>();
            if (conceptSchemeType.Items != null)
            {
                foreach (IConceptObject currentConcept in conceptSchemeType.Items)
                {
                    ICodelistSuperObject codelistSuperObject;
                    representations.TryGetValue(currentConcept, out codelistSuperObject);
                    IConceptSuperObject concept = new ConceptSuperObject(currentConcept, codelistSuperObject);
                    concepts.Add(concept);
                }
            }
        }

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        /// <value>
        ///     The built from.
        /// </value>
        public new IConceptSchemeObject BuiltFrom
        {
            get
            {
                return conceptSchemeBean;
            }
        }

        /// <summary>
        ///     Gets the composite objects.
        /// </summary>
        /// <value>
        ///     The composite objects.
        /// </value>
        public new ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                ISet<IMaintainableObject> returnSet = base.CompositeObjects;
                returnSet.Add(conceptSchemeBean);
                foreach (IConceptSuperObject concept in concepts)
                {
                    foreach (IMaintainableObject obConcept in concept.CompositeObjects)
                    {
                        returnSet.Add(obConcept);
                    }
                }

                return returnSet;
            }
        }

        /// <summary>
        ///     Gets the concepts.
        /// </summary>
        /// <value>
        ///     The concepts.
        /// </value>
        public ISet<IConceptSuperObject> Concepts
        {
            get
            {
                return new HashSet<IConceptSuperObject>(concepts);
            }
        }
    }
}