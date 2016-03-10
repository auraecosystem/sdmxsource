// -----------------------------------------------------------------------
// <copyright file="DimensionSuperObjectBuilder.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    /// <summary>
    ///     DimensionSuperObjectBuilder
    /// </summary>
    public class DimensionSuperObjectBuilder : ComponentSuperObjectBuilder<IDimensionSuperObject, IDimension>
    {
        public IDimensionSuperObject Build(
            IDimension buildFrom, 
            ISdmxObjectRetrievalManager retrievalManager, 
            ISuperObjects existingBeans)
        {
            if (existingBeans == null)
            {
                existingBeans = new SuperObjects();
            }

            var concept = GetConcept(buildFrom, retrievalManager, existingBeans);
            if (buildFrom.MeasureDimension)
            {
                // IMPORTANT - THIS NEEDS TO GET THE CONCEPT SCHEME IF IT HAS ONE
                return new DimensionSuperObject(buildFrom, null, concept);
            }

            var codelist = GetCodelist(buildFrom, retrievalManager, existingBeans);
            return new DimensionSuperObject(buildFrom, codelist, concept);
        }
    }
}