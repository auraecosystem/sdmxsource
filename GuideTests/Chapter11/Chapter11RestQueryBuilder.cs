// -----------------------------------------------------------------------
// <copyright file="Chapter11RestQueryBuilder.cs" company="EUROSTAT">
//   Date Created : 2015-04-08
//   Copyright (c) 2015 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace GuideTests.Chapter11
{
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Factory;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Manager;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Model;

    public class Chapter11RestQueryBuilder
    {
        public string BuildRestDataQuery(IDataQuery query)
        {
            IDataQueryFormat<string> dataQueryFormat = new RestQueryFormat();
            IDataQueryFactory dataQueryFactory = new DataQueryFactory();
            IDataQueryBuilderManager dataQueryBuilderManager = new DataQueryBuilderManager(dataQueryFactory);
            string restDataRequest = dataQueryBuilderManager.BuildDataQuery(query, dataQueryFormat);
            return restDataRequest;
        }

        public string BuildRestStructureQuery(IRestStructureQuery query)
        {
            IStructureQueryFormat<string> structureQueryFormat = new RestQueryFormat();
            IStructureQueryFactory structureQueryFactory = new RestStructureQueryFactory();
            IStructureQueryBuilderManager structureQueryBuilderManager = new StructureQueryBuilderManager(structureQueryFactory);
            string restStructureRequest = structureQueryBuilderManager.BuildStructureQuery(query, structureQueryFormat);
            return restStructureRequest;
        }
    }
}