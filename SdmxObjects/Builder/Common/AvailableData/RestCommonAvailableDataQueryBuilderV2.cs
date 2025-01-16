// -----------------------------------------------------------------------
// <copyright file="RestCommonAvailableDataQueryBuilderV2.cs" company="EUROSTAT">
//   Date Created : 2025-01-09
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Sdmxobjects.Builder.Common.Availabledata
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using log4net;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.Sdmxobjects.Model.Objects.Reference.Common;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common.Data;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Util;

    /// <summary> 
    /// Data query builder for Rest V2 api. For V1 use {@link RestCommonDataQueryBuilder} instead 
    /// </summary> 
    public class RestCommonAvailableDataQueryBuilderV2
    {//: CommonDataQueryBuilder<RestDataQueryParamsV2> {

        private readonly static string ReferencesQueryParameter = "references";
        private readonly static string ModeQueryParameter = "mode";

        private static readonly string All = "all";
        private static readonly string Wildcard = "*";

        private readonly ILog logger = LogManager.GetLogger(typeof(RestCommonAvailableDataQueryBuilderV2));

        public RestCommonAvailableDataQueryBuilderV2()
        {
        }


        ////@Override
        public IRestAvailabilityQuery BuildCommonAvailableDataQuery(RestAvailableDataQueryParamsV2 parameters)
        {
            RestCommonDataQueryBuilderV2 dataQueryBuilderV2 = new RestCommonDataQueryBuilderV2();
            RestDataRequestParams restDataRequestParams = new RestDataRequestParams(RestApiVersion.V2,
                    parameters.Context, parameters.AgencyID, parameters.ResourceID, parameters.Version,
                    null, parameters.Key, null, parameters.QueryParameters);//flowRef and providerRef not used in V2
            RestDataQueryParamsV2 restDataQueryParamsV2 = new RestDataQueryParamsV2(restDataRequestParams, parameters.ObjectRetrievalManager, DataType.GetFromEnum(DataEnumType.Other), false);
            ICommonDataQuery commonDataQuery = dataQueryBuilderV2.BuildCommonDataQuery(restDataQueryParamsV2);

            IList<IDataflowObject> dataflow = commonDataQuery.Dataflows;
            IList<IDataStructureObject> dataStructure = commonDataQuery.DataStructures;

            CommonAvailableDataQueryCore.CommonAvailableDataQueryBuilder commonAvailableDataQueryBuilder = new CommonAvailableDataQueryCore.CommonAvailableDataQueryBuilder(
                    dataStructure.First(), dataflow.First());

            //TODO getRestQuery needed ?
            //TODO No startPeriod, endPeriod in V2 queries as query param. Will be used via c param

            if (ObjectUtil.ValidCollection(commonDataQuery.LastUpdatedDateTimeRange))
            {
                commonAvailableDataQueryBuilder.UpdatedAfter(commonDataQuery.LastUpdatedDateTimeRange[0].StartDate);
            }

            string referencesValue = GetReferenceValue(parameters.QueryParameters);
            SdmxStructureType specificStructure = ParseReference(referencesValue);

            commonAvailableDataQueryBuilder
                    .References(specificStructure)
                    .Context(SdmxStructureType.ParseClass(parameters.Context))
                    .SelectionsFromKey(GetSelectionsList(parameters.Key))
                    .ComponentIds(ProcessComponents(parameters.ComponentIds))
                    .Mode(GetMode(parameters.QueryParameters))
                    .ComponentFilters(commonDataQuery.ComponentFilters)
                    .SetTimeFilters(commonDataQuery.TimeFilters);


            //like for the data query, any TIME_PERIOD in the c param is currently passed to startPeriod and endPeriod values (but this means that only ge and le operators will be used, gt and lt will be ignored)
            PopulateStartEndPeriod(commonAvailableDataQueryBuilder, commonDataQuery);

            return commonAvailableDataQueryBuilder.Build();
        }

        private static void PopulateStartEndPeriod(CommonAvailableDataQueryCore.CommonAvailableDataQueryBuilder builder, ICommonDataQuery commonDataQuery)
        {
            IComplexDataQuerySelectionGroup selectionGroup = commonDataQuery.SelectionGroups.FirstOrDefault();
            if (selectionGroup != null) 
            {
                builder.startPeriod = selectionGroup.DateFrom;
                builder.endPeriod = selectionGroup.DateTo;
            }          
        }

        private static string GetReferenceValue(IDictionary<string, string> queryParameters)
        {
            string referenceValue = null;
            if (queryParameters.ContainsKey(ReferencesQueryParameter))
            {
                referenceValue = queryParameters[ReferencesQueryParameter];
                queryParameters.Remove(ReferencesQueryParameter);
            }

            return referenceValue;
        }

        private SdmxStructureType ParseReference(string referenceValue)
        {

            if (referenceValue == null || referenceValue.Trim().Length == 0)
            {
                return null;
            }

            if (Wildcard.Equals(referenceValue, System.StringComparison.OrdinalIgnoreCase))
            {
                return SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any);
            }

            return SdmxStructureType.ParseClass(referenceValue);
        }


        private static AvailableConstraintQueryMode GetMode(IDictionary<string, string> queryParameters)
        {
            string mode = null;
            if (queryParameters.ContainsKey(ModeQueryParameter))
            {
                mode = queryParameters[ModeQueryParameter];
                queryParameters.Remove(ModeQueryParameter);
            }
         
            foreach (AvailableConstraintQueryMode modeType in Enum.GetValues(typeof(AvailableConstraintQueryMode)))
            {
                if (string.Equals(modeType.ToString(), mode, StringComparison.OrdinalIgnoreCase))
                {
                    return modeType;
                }
            }

            return AvailableConstraintQueryMode.Exact;
        }

        //TODO availability : if we keep this, then extract in util class this method which is similar code to RestCommonDataQueryBuilderV2.getSelectionsList
        private IList<ISet<string>> GetSelectionsList(string key)
        {
            IList<ISet<string>> queryList = new List<ISet<string>>();
            if (!key.Equals(All, StringComparison.OrdinalIgnoreCase) && !key.Equals(Wildcard))
            {
                string[] split = Regex.Split(key, "\\.");
                foreach (string currentKey in split)
                {
                    ISet<string> selectionsList = new HashSet<string>();
                    queryList.Add(selectionsList);

                    if (!ObjectUtil.ValidString(currentKey))
                    {
                        throw new SdmxSemmanticException("empty dimension selection is not allowed inside the key. Use * to indicate that all values should be selected for a dimension");
                    }
                    if (!currentKey.Equals(Wildcard))
                    {
                        selectionsList.Add(currentKey);
                    }
                }
            }

            return queryList;
        }

        private IList<string> ProcessComponents(string componentIdsString)
        {

            if (componentIdsString == null || componentIdsString.Trim().Length == 0)
            {
                return [];
            }

            if (!Wildcard.Equals(componentIdsString, StringComparison.OrdinalIgnoreCase))
            {
                return new List<string>(componentIdsString.Split(','));
            }
            else
            {
                return [];
            }
        }
    }

}