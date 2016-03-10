// -----------------------------------------------------------------------
// <copyright file="ComponentCrossReferenceUpdater.cs" company="EUROSTAT">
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

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public abstract class ComponentCrossReferenceUpdater : RepresentationCrossReferenceUpdater
    {
        /// <summary>
        ///     The update component referneces.
        /// </summary>
        /// <typeparam name="T">
        /// </typeparam>
        /// <param name="components">
        ///     The components.
        /// </param>
        /// <param name="updateReferences">
        ///     The update references.
        /// </param>
        public void UpdateComponentReferneces<T>(
            IEnumerable<T> components, 
            IDictionary<IStructureReference, IStructureReference> updateReferences) where T : IComponentMutableObject
        {
            foreach (T currentComponent in components)
            {
                UpdateComponentReferneces(currentComponent, updateReferences);
            }
        }

        /// <summary>
        ///     The update component referneces.
        /// </summary>
        /// <param name="component">
        ///     The component.
        /// </param>
        /// <param name="updateReferences">
        ///     The update references.
        /// </param>
        public void UpdateComponentReferneces(
            IComponentMutableObject component, 
            IDictionary<IStructureReference, IStructureReference> updateReferences)
        {
            // Update the concept reference
            IStructureReference mapTo = updateReferences[component.ConceptRef];
            if (mapTo != null)
            {
                component.ConceptRef = mapTo;
            }

            // Update the codelist reference
            UpdateRepresentationReference(component.Representation, updateReferences);
        }
    }
}