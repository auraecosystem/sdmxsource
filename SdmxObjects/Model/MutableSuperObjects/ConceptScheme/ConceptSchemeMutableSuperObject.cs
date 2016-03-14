// -----------------------------------------------------------------------
// <copyright file="ConceptSchemeMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.ConceptScheme
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

    /// <summary>
    ///     ConceptSchemeMutableSuperObject class
    /// </summary>
    public class ConceptSchemeMutableSuperObject : MaintainableMutableSuperObject, IConceptSchemeMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptSchemeMutableSuperObject" /> class.
        /// </summary>
        /// <param name="conceptSchemeType">Type of the concept scheme.</param>
        public ConceptSchemeMutableSuperObject(IConceptSchemeSuperObject conceptSchemeType)
            : base(conceptSchemeType)
        {
            if (conceptSchemeType.Concepts != null)
            {
                Concepts = new HashSet<IConceptMutableSuperObject>();
                foreach (var conceptMutableSuperObject in conceptSchemeType.Concepts)
                {
                    Concepts.Add(new ConceptMutableSuperObject(conceptMutableSuperObject));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptSchemeMutableSuperObject" /> class.
        /// </summary>
        public ConceptSchemeMutableSuperObject()
        {
        }

        /// <summary>
        /// Gets the concepts.
        /// </summary>
        public ISet<IConceptMutableSuperObject> Concepts { get; private set; }
    }
}