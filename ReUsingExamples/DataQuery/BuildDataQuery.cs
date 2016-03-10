// -----------------------------------------------------------------------
// <copyright file="BuildDataQuery.cs" company="EUROSTAT">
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
namespace ReUsingExamples.DataQuery
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;

    /// <summary>
    /// The build data query class
    /// </summary>
    public class BuildDataQuery
    {
        /// <summary>
        /// Builds the specified DSD.
        /// </summary>
        /// <param name="dsd">The DSD.</param>
        /// <param name="dataflowObject">The dataflow object.</param>
        /// <returns>The data query</returns>
        public IDataQuery Build(IDataStructureObject dsd, IDataflowObject dataflowObject)
        {
            IDataQuerySelection dataQuerySelection = new DataQueryDimensionSelectionImpl("FREQ", "M", "A");
            IDataQuerySelectionGroup dataQuerySelectionGroup =
                new DataQuerySelectionGroupImpl(
                    new HashSet<IDataQuerySelection> { dataQuerySelection }, 
                    new SdmxDateCore("2000-01"), 
                    new SdmxDateCore("2005-03"));
            return new DataQueryImpl(
                dsd, 
                null, 
                DataQueryDetail.GetFromEnum(DataQueryDetailEnumType.Full), 
                null, 
                null, 
                null, 
                dataflowObject, 
                "TIME_PERIOD", 
                new[] { dataQuerySelectionGroup });
        }
    }
}