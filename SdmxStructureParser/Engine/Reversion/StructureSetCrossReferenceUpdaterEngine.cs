// -----------------------------------------------------------------------
// <copyright file="StructureSetCrossReferenceUpdaterEngine.cs" company="EUROSTAT">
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
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public class StructureSetCrossReferenceUpdaterEngine : IStructureSetCrossReferenceUpdaterEngine
    {
        public IStructureSetObject UpdateReferences(
            IStructureSetObject maintianable, 
            IDictionary<IStructureReference, IStructureReference> updateReferences, 
            string newVersionNumber)
        {
            IStructureSetMutableObject ss = maintianable.MutableInstance;
            ss.Version = newVersionNumber;

            this.UpdateSchemeMap(ss.CategorySchemeMapList, updateReferences);
            this.UpdateSchemeMap(ss.CodelistMapList, updateReferences);
            this.UpdateSchemeMap(ss.ConceptSchemeMapList, updateReferences);
            this.UpdateSchemeMap(ss.OrganisationSchemeMapList, updateReferences);
            this.UpdateSchemeMap(ss.StructureMapList, updateReferences);

            if (ss.RelatedStructures != null)
            {
                IRelatedStructuresMutableObject relatedStructures = ss.RelatedStructures;
                relatedStructures.CategorySchemeRef = this.UpdateRelatedStructures(
                    relatedStructures.CategorySchemeRef, 
                    updateReferences);
                relatedStructures.ConceptSchemeRef = this.UpdateRelatedStructures(
                    relatedStructures.ConceptSchemeRef, 
                    updateReferences);
                relatedStructures.HierCodelistRef = this.UpdateRelatedStructures(
                    relatedStructures.HierCodelistRef, 
                    updateReferences);
                relatedStructures.DataStructureRef = this.UpdateRelatedStructures(
                    relatedStructures.DataStructureRef, 
                    updateReferences);
                relatedStructures.MetadataStructureRef =
                    this.UpdateRelatedStructures(relatedStructures.MetadataStructureRef, updateReferences);
                relatedStructures.OrgSchemeRef = this.UpdateRelatedStructures(
                    relatedStructures.OrgSchemeRef, 
                    updateReferences);
            }

            return ss.ImmutableInstance;
        }

        private IList<IStructureReference> UpdateRelatedStructures(
            IList<IStructureReference> sRefList, 
            IDictionary<IStructureReference, IStructureReference> updateReferences)
        {
            IList<IStructureReference> newReferences = new List<IStructureReference>();
            if (sRefList != null)
            {
                foreach (IStructureReference currentSRef in sRefList)
                {
                    IStructureReference updatedRef;
                    if (updateReferences.TryGetValue(currentSRef, out updatedRef))
                    {
                        newReferences.Add(updatedRef);
                    }
                    else
                    {
                        newReferences.Add(currentSRef);
                    }
                }
            }

            return newReferences;
        }

        private void UpdateSchemeMap<T>(
            IList<T> schemeMaps, 
            IDictionary<IStructureReference, IStructureReference> updateReferences)
            where T : class, ISchemeMapMutableObject
        {
            if (schemeMaps != null)
            {
                foreach (T currentMap in schemeMaps)
                {
                    IStructureReference newTarget;
                    if (updateReferences.TryGetValue(currentMap.SourceRef, out newTarget))
                    {
                        currentMap.SourceRef = newTarget;
                    }

                    if (updateReferences.TryGetValue(currentMap.TargetRef, out newTarget))
                    {
                        currentMap.TargetRef = newTarget;
                    }
                }
            }
        }
    }
}