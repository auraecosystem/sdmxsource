// -----------------------------------------------------------------------
// <copyright file="ConceptSchemeMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.ConceptScheme
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.ConceptScheme;

    /// <summary>
    ///     The concept scheme mutable core.
    /// </summary>
    [Serializable]
    public class ConceptSchemeMutableCore :
        ItemSchemeMutableCore<IConceptMutableObject, IConceptObject, IConceptSchemeObject>, 
        IConceptSchemeMutableObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptSchemeMutableCore" /> class.
        /// </summary>
        public ConceptSchemeMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ConceptScheme))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ConceptSchemeMutableCore" /> class.
        /// </summary>
        /// <param name="conceptSchemeObject">
        ///     The conceptSchemeObject.
        /// </param>
        public ConceptSchemeMutableCore(IConceptSchemeObject conceptSchemeObject)
            : base(conceptSchemeObject)
        {
            if (conceptSchemeObject.Items != null)
            {
                foreach (IConceptObject icurrent in conceptSchemeObject.Items)
                {
                    this.AddItem(new ConceptMutableCore(icurrent));
                }
            }
        }

        /// <summary>
        ///     Gets the immutable instance.
        /// </summary>
        public override IConceptSchemeObject ImmutableInstance
        {
            get
            {
                return new ConceptSchemeObjectCore(this);
            }
        }

        /// <summary>
        /// Creates an item and adds it to the scheme
        /// </summary>
        /// <param name="id">The id to set</param>
        /// <param name="name">The name to set in the 'en' lang</param>
        /// <returns>
        /// The created item
        /// </returns>
        public override IConceptMutableObject CreateItem(string id, string name)
        {
            IConceptMutableObject concept = new ConceptMutableCore();
            concept.Id = id;
            concept.AddName("en", name);
            AddItem(concept);
            return concept;
        }
    }
}