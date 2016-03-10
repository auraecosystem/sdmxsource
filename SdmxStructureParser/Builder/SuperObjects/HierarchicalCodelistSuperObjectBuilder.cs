// -----------------------------------------------------------------------
// <copyright file="HierarchicalCodelistSuperObjectBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.SuperObjects
{
    using System.Collections.Generic;
    using System.Linq;

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.StructureRetrieval.Engine;

    /// <summary>
    ///     HierarchicalCodelistSuperObjectBuilder
    /// </summary>
    public class HierarchicalCodelistSuperObjectBuilder
    {
        public IHierarchicalCodelistSuperObject Build(
            IHierarchicalCodelistObject buildFrom, 
            IIdentifiableRetrievalManager retrievalManager)
        {
            var resolverEngine = new CrossReferenceResolverEngineCore();
            var identifiables = resolverEngine.ResolveReferences(buildFrom, false, 1, retrievalManager);

            var referencedCodelists = new List<ICodelistObject>();
            foreach (var identifiableObject in identifiables)
            {
                var maint = identifiableObject.MaintainableParent;

                if (!referencedCodelists.Contains(maint))
                {
                    var codelistObject = maint as ICodelistObject;
                    if (codelistObject != null)
                    {
                        referencedCodelists.Add(codelistObject);
                    }
                }
            }

            return new HierarchicalCodelistSuperObject(buildFrom, referencedCodelists);
        }
    }
}