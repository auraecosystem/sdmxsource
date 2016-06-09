// -----------------------------------------------------------------------
// <copyright file="ComponentCrossReferenceUpdater.cs" company="EUROSTAT">
//   Date Created : 2013-03-20
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine.Reversion
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public abstract class ComponentCrossReferenceUpdater : RepresentationCrossReferenceUpdater
    {
        /// <summary>
        /// Updates the component references.
        /// </summary>
        /// <typeparam name="T">The component mutable object type</typeparam>
        /// <param name="components">The components.</param>
        /// <param name="updateReferences">The update references.</param>
        /// <exception cref="ArgumentNullException"><paramref name="components"/> is <see langword="null" />.</exception>
        public void UpdateComponentReferences<T>(
            IEnumerable<T> components, 
            IDictionary<IStructureReference, IStructureReference> updateReferences) where T : IComponentMutableObject
        {
            if (components == null)
            {
                throw new ArgumentNullException("components");
            }

            foreach (T currentComponent in components)
            {
                this.UpdateComponentReferences(currentComponent, updateReferences);
            }
        }

        /// <summary>
        ///     The update component references.
        /// </summary>
        /// <param name="component">
        ///     The component.
        /// </param>
        /// <param name="updateReferences">
        ///     The update references.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="component"/> is <see langword="null" />.</exception>
        public void UpdateComponentReferences(
            IComponentMutableObject component, 
            IDictionary<IStructureReference, IStructureReference> updateReferences)
        {
            if (component == null)
            {
                throw new ArgumentNullException("component");
            }

            if (updateReferences == null)
            {
                throw new ArgumentNullException("updateReferences");
            }

            // Update the concept reference
            IStructureReference mapTo;
            if (updateReferences.TryGetValue(component.ConceptRef, out mapTo))
            {
                component.ConceptRef = mapTo;
            }

            // Update the codelist reference
            this.UpdateRepresentationReference(component.Representation, updateReferences);
        }
    }
}