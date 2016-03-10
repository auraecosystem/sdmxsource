// -----------------------------------------------------------------------
// <copyright file="CategorisationCrossReferenceUpdaterEngine.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Reversion
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     TODO: Update
    /// </summary>
    public class CategorisationCrossReferenceUpdaterEngine : ICategorisationCrossReferenceUpdaterEngine
    {
        /// <summary>
        ///     The update references.
        /// </summary>
        /// <param name="maintianable">
        ///     The maintianable.
        /// </param>
        /// <param name="updateReferences">
        ///     The update references.
        /// </param>
        /// <param name="newVersionNumber">
        ///     The new version number.
        /// </param>
        /// <returns>
        ///     The <see cref="ICategorisationObject" />.
        /// </returns>
        public ICategorisationObject UpdateReferences(
            ICategorisationObject maintianable, 
            IDictionary<IStructureReference, IStructureReference> updateReferences, 
            string newVersionNumber)
        {
            ICategorisationMutableObject categorisationMutable = maintianable.MutableInstance;

            IStructureReference target = updateReferences[categorisationMutable.CategoryReference];
            if (target != null)
            {
                categorisationMutable.CategoryReference = target;
            }

            target = updateReferences[categorisationMutable.StructureReference];
            if (target != null)
            {
                categorisationMutable.StructureReference = target;
            }

            return categorisationMutable.ImmutableInstance;
        }
    }
}