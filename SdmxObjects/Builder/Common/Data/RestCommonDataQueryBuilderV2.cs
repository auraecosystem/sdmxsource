// -----------------------------------------------------------------------
// <copyright file="RestAbstractCommonStructureQueryBuilder.cs" company="EUROSTAT">
//   Date Created :2024-12-02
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
// -----------------------------------------------------------------------ions under the Licence. 

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using Org.Sdmxsource.Sdmx.Api.Builder.Common;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Complex;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference.Common;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary> 
    /// Data query builder for Rest V2 api. For V1 use {@link RestCommonDataQueryBuilder} instead 
    /// </summary> 
    public class RestCommonDataQueryBuilderV2 : ICommonDataQueryBuilder<RestDataQueryParamsV2>
    {

        private static readonly string All = "all";
        private static readonly string Wildcard = "*";


        public RestCommonDataQueryBuilderV2()
        {
        }
  
        public ICommonDataQuery BuildCommonDataQuery(RestDataQueryParamsV2 queryParams)
        {

            QueryParametersParser queryParametersParser = new QueryParametersParser(queryParams.QueryParameters.QueryParameters);

            Context context = GetContext(queryParams);
            IDataflowObject dataflow = context.Dataflows[0];
            IDataStructureObject dataStructure = context.DataStructures[0];

            string dimensionAtObservation = GetDimensionAtObservation(queryParametersParser.GetDimensionAtObservation(), dataStructure);
            IList<ISet<string>> selectionsList = GetSelectionsList(queryParams.QueryParameters.Key);
            IList<IComplexDataQuerySelectionGroup> complexDataQuerySelectionGroups = ComplexDataQuerySelectionGroupParser.GetComplexDataQuerySelectionGroups(dataStructure,
                    selectionsList,
                    null, null);

            //TODO this could be a mechanism done somewhere in nsiws, not here
            if (queryParams.IsApplyContentConstraints && dataflow != null)
            {//TODO currently this does not apply if we don't have a dataflow
                ComplexDataQuerySelectionGroupParser.ApplyContentConstraints(complexDataQuerySelectionGroups, queryParams, dataflow.AsReference);
            }

            // backwards compatibility
            if (queryParametersParser.GetCommonTimePeriodFilters().Any()
            && (queryParametersParser.GetStartPeriod() != null || queryParametersParser.GetEndPeriod() != null))
            {
                ICommonTimePeriodFilter filter = CommonTimePeriodFilter
                        .Create(LogicalOperator.None)
                        .StartsAt(queryParametersParser.GetStartPeriod())
                        .WithStartPeriodOperator(RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.GreaterThanOrEqualTo))
                        .EndsAt(queryParametersParser.GetEndPeriod())
                        .WithEndPeriodOperator(RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.LessThanOrEqualTo))
                        .Build();
                queryParametersParser.GetCommonTimePeriodFilters().Add(filter);
            }

            CommonDataQuery.CommonDataQueryBuilder commonDataQueryBuilder = new CommonDataQuery.CommonDataQueryBuilder(CommonDataQueryType.Rest, queryParams.DataType,
                    context.DataStructures, context.Dataflows)
                    .SetIncludeHistory(queryParametersParser.IncludeHistory())
                    .SetDimensionAtObservation(dimensionAtObservation)
                    .SetLastUpdatedDateTimeRange(queryParametersParser.GetLastUpdated())
                    .SetFirstNObservations(queryParametersParser.GetFirstNObservations())
                    .SetLastNObservations(queryParametersParser.GetlastNObservations())
                    .SetSelectionGroups(complexDataQuerySelectionGroups)
                    .ComponentFilters(queryParametersParser.GetComponentFilters())
                    .TimeFilters(queryParametersParser.GetCommonTimePeriodFilters())
                    .SetAttributes(queryParametersParser.GetAttributes())
                    .SetMeasures(queryParametersParser.GetMeasures())
                    .SetAnnotationsRequested(queryParametersParser.IsAnnotationsRequested());
            return commonDataQueryBuilder.Build();
        }

        private Context GetContext(RestDataQueryParamsV2 queryParams)
        {

            IDataflowObject dataflow;
            IDataStructureObject dataStructure;

            IList<IDataflowObject> dataflows = null;
            IList<IDataStructureObject> dataStructures = null;
            string context = queryParams.QueryParameters.Context;
            switch (context)
            {

                case "provisionagreement":
                    IStructureReference provisionAgreementReference = new StructureReferenceImpl(
                            queryParams.QueryParameters.AgencyID,
                            queryParams.QueryParameters.ResourceID,
                            queryParams.QueryParameters.Version,
                            SdmxStructureEnumType.ProvisionAgreement);

                    IProvisionAgreementObject provisionAgreement = queryParams.IgetObjectRetrievalManager.GetMaintainableObject<IProvisionAgreementObject>(provisionAgreementReference.MaintainableReference);
                    if (provisionAgreement == null)
                    {
                        throw new SdmxNoResultsException("No ProvisionAgreement exists matching : " + provisionAgreementReference);
                    }
                    dataflow = queryParams.IgetObjectRetrievalManager.GetMaintainableObject<IDataflowObject>(provisionAgreement.StructureUseage.MaintainableReference);
                    if (dataflow == null)
                    {
                        throw new SdmxNoResultsException("No Dataflow exists for provision agreement : " + provisionAgreementReference);
                    }
                    dataStructure = queryParams.IgetObjectRetrievalManager.GetMaintainableObject<IDataStructureObject>(dataflow.DataStructureRef.MaintainableReference);
                    if (dataStructure == null)
                    {
                        throw new SdmxSemmanticException("DSD could not be found from provision agreement's dataflow : " + dataflow.Urn);
                    }
                    break;
                case "dataflow":
                    IStructureReference dataflowReference = new StructureReferenceImpl(
                            queryParams.QueryParameters.AgencyID,
                            queryParams.QueryParameters.ResourceID,
                            queryParams.QueryParameters.Version,
                            SdmxStructureEnumType.Dataflow);

                    dataflows = new List<IDataflowObject>(queryParams.IgetObjectRetrievalManager.GetMaintainableObjects<IDataflowObject>(dataflowReference.MaintainableReference));

                    if (!dataflows.Any())
                    {
                        throw new SdmxNoResultsException("No Dataflow exists matching : " + dataflowReference);
                    }
                    else
                    {
                        dataStructures = new List<IDataStructureObject>();
                    }

                    foreach (IDataflowObject df in dataflows)
                    {
                        IDataStructureObject ds = queryParams.IgetObjectRetrievalManager.GetMaintainableObject<IDataStructureObject>(df.DataStructureRef.MaintainableReference);
                        if (ds == null)
                        {
                            throw new SdmxSemmanticException("DSD could not be found from dataflow : " + dataflowReference);
                        }
                        dataStructures.Add(ds);

                    }
                    if (dataStructures == null || !dataStructures.Any())
                    {
                        throw new SdmxSemmanticException("DSD could not be found from dataflow : " + dataflowReference);
                    }
                    break;
                case "datastructure":
                    dataflow = null;//we cannot get a dataflow having only a datastructure
                    IStructureReference dsdReference = new StructureReferenceImpl(
                            queryParams.QueryParameters.AgencyID,
                            queryParams.QueryParameters.ResourceID,
                            queryParams.QueryParameters.Version,
                            SdmxStructureEnumType.Dsd);
                    dataStructure = queryParams.IgetObjectRetrievalManager.GetMaintainableObject<IDataStructureObject>(dsdReference.MaintainableReference);
                    if (dataStructure == null)
                    {
                        throw new SdmxSemmanticException("DSD could not be found : " + dsdReference);
                    }
                    break;
                default:
                    {
                        throw new ArgumentException("not valid value for context param");
                    }
            }

            return new Context(dataflows, dataStructures);
        }

        private string GetDimensionAtObservation(string dimensionAtObservationParam, IDataStructureObject dataStructure)
        {
            string dimensionAtObservation = null;
            if (ObjectUtil.ValidString(dimensionAtObservationParam))
            {
                dimensionAtObservation = dimensionAtObservationParam;
            }
            if (dimensionAtObservation == null)
            {
                if (dataStructure.TimeDimension != null)
                {
                    dimensionAtObservation = dataStructure.TimeDimension.Id;
                }
                else if (dataStructure.GetDimensions(SdmxStructureEnumType.MeasureDimension).Count > 0)
                {
                    dimensionAtObservation = dataStructure.GetDimensions(SdmxStructureEnumType.MeasureDimension)[0].Id;
                }
                else
                {
                    dimensionAtObservation = DimensionAtObservation.GetFromEnum(DimensionAtObservationEnumType.All).Value;
                }
            }
            else if (!dimensionAtObservation.Equals(DimensionAtObservation.GetFromEnum(DimensionAtObservationEnumType.All).Value))
            {
                IDimension dimension = dataStructure.GetDimension(dimensionAtObservation);
                if (dimension == null)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (IDimension dim in dataStructure.GetDimensions(SdmxStructureEnumType.Dimension, SdmxStructureEnumType.MeasureDimension, SdmxStructureEnumType.TimeDimension))
                    {
                        sb.Append(dim.Id).Append(Environment.NewLine);
                    }
                    throw new ArgumentException("Can not create DataQuery, The dimension at observation '" + dimensionAtObservation + "' is not included in the Dimension list of the Dsd.  Allowed values are " + sb.ToString());
                }
            }

            return dimensionAtObservation;
        }

        private IList<ISet<string>> GetSelectionsList(string key)
        {
            IList<ISet<string>> queryList = new List<ISet<string>>();
            if (!key.Equals(All, StringComparison.OrdinalIgnoreCase) && !key.Equals(Wildcard))
            {
                string[] split = key.Split(new char[] { '.' }, StringSplitOptions.None);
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
                    //Plus (+) sign was a valid operator at rest v1 api but not at v2. We can use it as a normal character unless we are requested to change it in the future
                    //https://github.com/sdmx-twg/sdmx-rest/blob/v1.5.0/v2_1/ws/rest/docs/4_4_data_queries.md
                    //https://github.com/sdmx-twg/sdmx-rest/blob/master/doc/data.md
                    /*                foreach (string currentSelection in currentKey.Split('+')) {
                                        if(ObjectUtil.ValidString(currentSelection) && !currentSelection.Equals(Wildcard)) {
                                            selectionsList.Add(currentSelection);
                                        }
                                    }*/
                }
            }

            return queryList;
        }

        /// <summary> 
        /// Helper class that parses data request parameters based on only needed code from old RESTDataQueryImpl 
        /// </summary> 
        internal class QueryParametersParser
        {
            private ISdmxDate startPeriod;
            private ISdmxDate endPeriod;
            private IList<ITimeRange> lastUpdated;
            private int firstNObs;
            private int lastNObs;
            private string dimensionAtObservation;

            private bool includeHistory = false;

            private bool annotationsRequested = false;

            private IList<ComponentFilter> componentFilters = new List<ComponentFilter>();

            private static readonly Regex cParamRegex = new Regex("(?<=c\\[)\\w+(?=\\])", RegexOptions.Compiled);

            private static readonly string TimeRangeAttribute = "TIME_PERIOD";
            private string attributes;
            private string measures;

            private readonly IRestComponentFilterParser componentFilterParser = new RESTComponentFilterParserV2();
            private IList<ICommonTimePeriodFilter> commonTimePeriodFilters = new List<ICommonTimePeriodFilter>();

            internal QueryParametersParser(IDictionary<string, string> parameters)
            {
                if (parameters != null)
                {
                    foreach (string key in parameters.Keys)
                    {
                        if (key.Equals("startPeriod", StringComparison.OrdinalIgnoreCase))
                        {// doesn't exist in REST 2.0.0
                            SetStartPeriod(parameters[key]);
                        }
                        else if (key.Equals("endPeriod", StringComparison.OrdinalIgnoreCase))
                        {// doesn't exist in REST 2.0.0
                            SetEndPeriod(parameters[key]);
                        }
                        else if (key.Equals("updatedAfter", StringComparison.OrdinalIgnoreCase))
                        {
                            SetUpdatedAfterDate(parameters[key]);
                        }
                        else if (key.Equals("firstNObservations", StringComparison.OrdinalIgnoreCase))
                        {
                            SetFirstXObs(parameters[key]);
                        }
                        else if (key.Equals("lastNObservations", StringComparison.OrdinalIgnoreCase))
                        {
                            SetLastXObs(parameters[key]);
                        }
                        else if (key.Equals("dimensionAtObservation", StringComparison.OrdinalIgnoreCase))
                        {
                            SetDimensionAtObservation(parameters[key]);
                        }
                        else if (key.Equals("detail", StringComparison.OrdinalIgnoreCase))
                        {
                            throw new SdmxSemmanticException("detail query parameter not supported any more in rest api v2. It has been replaced with attributes and measure");
                        }
                        else if (key.Equals("includeHistory"))
                        {
                            SetIncludeHistory(parameters[key]);
                        }
                        else if (key.Equals("annotations"))
                        {
                            SetAnnotationsRequested(parameters[key]);
                        }
                        else if (cParamRegex.Match(key).Success)
                        {
                            Match matcher = cParamRegex.Match(key);
                            if (matcher.Success)
                            {
                                string component = matcher.Value;
                                SetComponentValue(component, parameters[key]);
                            }
                        }
                        else if (key.Equals("attributes", StringComparison.OrdinalIgnoreCase))
                        {
                            SetAttributes(parameters[key]);
                        }
                        else if (key.Equals("measures", StringComparison.OrdinalIgnoreCase))
                        {
                            SetMeasures(parameters[key]);
                        }
                    }
                }
            }

            private void SetComponentValue(string component, string value)
            {
                if (componentFilters.FirstOrDefault(filter => filter.ComponentName.Equals(component)) != null)
                {
                    throw new SdmxSemmanticException(string.Format("Duplicate component found: '%1$s'. Parameter 'c' can only be used once per component.", component));
                }

                bool isTimeRange = component.Equals(TimeRangeAttribute, StringComparison.OrdinalIgnoreCase);

                ComponentFilter filter = componentFilterParser.Parse(component, value, isTimeRange);
                componentFilters.Add(filter);

                // do special cases
                if (isTimeRange)
                {
                    IList<ICommonTimePeriodFilter> commonTimePeriodFilters = new ComponentFilterParserUtils().ParseTime(value);
                    this.commonTimePeriodFilters = commonTimePeriodFilters;
                }
            }

            private void SetCommonTimePeriodFilters(IList<CommonTimePeriodFilter> commonTimePeriodFilters)
            {
                this.commonTimePeriodFilters.AddAll(commonTimePeriodFilters);
            }

            // Deprecated
            private void SetStartPeriod(string startPeriod)
            {
                try
                {
                    this.startPeriod = new SdmxDateCore(startPeriod);
                }
                catch (FormatException)
                {
                    throw new SdmxSemmanticException("Could not format 'startPeriod' value " + startPeriod + " as a date");
                }
            }

            //@Deprecated
            private void SetEndPeriod(string endPeriod)
            {
                try
                {
                    this.endPeriod = new SdmxDateCore(endPeriod, false, RangeType.Inclusive);
                }
                catch (FormatException)
                {
                    throw new SdmxSemmanticException("Could not format 'endPeriod' value " + endPeriod + " as a date");
                }
            }

            private void SetUpdatedAfterDate(string updatedAfter)
            {
                ISdmxDate updatedAfterDate;
                try
                {
                    updatedAfterDate = new SdmxDateCore(updatedAfter);
                }
                catch (FormatException)
                {
                    throw new SdmxSemmanticException("Could not format 'updatedAfter' value " + updatedAfter + " as a date");
                }

                if (updatedAfter != null)
                {
                    this.lastUpdated = new List<ITimeRange>();
                    ITimeRange timeRange = new SdmxObjects.Model.Objects.Reference.Complex.TimeRangeCore(false, updatedAfterDate, null, true, false);
                    this.lastUpdated.Add(timeRange);
                }
            }

            private void SetLastXObs(string maxObs)
            {
                try
                {
                    this.lastNObs = int.Parse(maxObs);
                }
                catch (FormatException)
                {
                    throw new SdmxSemmanticException("Query parameter 'lastNObservations' expects an int, was given: " + maxObs);
                }
            }

            private void SetFirstXObs(string maxObs)
            {
                try
                {
                    this.firstNObs = int.Parse(maxObs);
                }
                catch (FormatException)
                {
                    throw new SdmxSemmanticException("Query parameter 'firstNObservations' expects an int, was given: " + maxObs);
                }
            }

            private void SetDimensionAtObservation(string dimatObs)
            {
                this.dimensionAtObservation = dimatObs;
            }

            private void SetIncludeHistory(string includeHistory)
            {
                this.includeHistory = bool.Parse(includeHistory);
            }

            private void SetAnnotationsRequested(string annotationsRequested)
            {
                if (annotationsRequested != null)
                {
                    if (annotationsRequested.Equals("localdata"))
                    {
                        this.annotationsRequested = true;
                    }
                }
            }

            public string GetRestQuery()
            {
                return ToString();
            }

            //@Deprecated
            public ISdmxDate GetStartPeriod()
            {
                return startPeriod;
            }

            //@Deprecated
            public ISdmxDate GetEndPeriod()
            {
                return endPeriod;
            }

            public IList<ITimeRange> GetLastUpdated()
            {

                return lastUpdated;
            }

            public IList<ICommonTimePeriodFilter> GetCommonTimePeriodFilters()
            {
                return commonTimePeriodFilters;
            }

            public int GetlastNObservations()
            {
                return lastNObs;
            }

            public int GetFirstNObservations()
            {
                return firstNObs;
            }

            public bool IncludeHistory()
            {
                return includeHistory;
            }

            public string GetDimensionAtObservation()
            {
                return dimensionAtObservation;
            }

            public bool IsAnnotationsRequested()
            {
                return annotationsRequested;
            }

            public IList<ComponentFilter> GetComponentFilters()
            {
                return componentFilters;
            }

            public string GetAttributes()
            {
                return attributes;
            }

            public void SetAttributes(string attributes)
            {
                this.attributes = attributes;
            }

            public string GetMeasures()
            {
                return measures;
            }

            public void SetMeasures(string measures)
            {
                this.measures = measures;
            }
        }

        private sealed class Context
        {

            private readonly IList<IDataflowObject> _dataflows;
            private readonly IList<IDataStructureObject> _dataStructures;

            internal Context(IList<IDataflowObject> dataflows, IList<IDataStructureObject> dataStructures)
            {
                this._dataflows = dataflows;
                this._dataStructures = dataStructures;
            }

            public IList<IDataflowObject> Dataflows => _dataflows;
            public IList<IDataStructureObject> DataStructures => _dataStructures;
        }

        private static class ComplexDataQuerySelectionGroupParser
        {

            internal static IList<IComplexDataQuerySelectionGroup> GetComplexDataQuerySelectionGroups(IDataStructureObject dataStructure, IList<ISet<string>> selectionsList, ISdmxDate startPeriod, ISdmxDate endPeriod)
            {

                IList<IComplexDataQuerySelectionGroup> complexDataQuerySelectionGroups = new List<IComplexDataQuerySelectionGroup>();
                ISet<IComplexDataQuerySelection> selections = new HashSet<IComplexDataQuerySelection>();
                if (selectionsList.Count > 0)
                {
                    int i = 0;
                    //check if specific dimension values where selected in the query. (this is done in the key param where we use the dots for any value, or a specific value for a dimension
                    foreach (IDimension dimension in dataStructure.GetDimensions(SdmxStructureEnumType.Dimension, SdmxStructureEnumType.MeasureDimension))
                    {
                        if (selectionsList.Count <= i)
                        {
                            break;
                        }
                        ISet<string> queriesForDimension = selectionsList[i];
                        if (queriesForDimension != null && queriesForDimension.Count > 0)
                        {
                            selections.Add(GetComplexDataQuerySelection(new List<string>(queriesForDimension), dimension.Id));
                        }

                        i++;
                    }
                }

                OrderedOperator orderedOperatorFrom = OrderedOperator.GetFromEnum(OrderedOperatorEnumType.GreaterThanOrEqual);
                OrderedOperator orderedOperatorTo = OrderedOperator.GetFromEnum(OrderedOperatorEnumType.LessThanOrEqual);

                if (ObjectUtil.ValidCollection(selections) || startPeriod != null || endPeriod != null)
                {
                    complexDataQuerySelectionGroups.Add(new ComplexDataQuerySelectionGroupImpl(selections, startPeriod, orderedOperatorFrom, endPeriod, orderedOperatorTo, null));
                }

                return complexDataQuerySelectionGroups;
            }

            internal static IComplexDataQuerySelection GetComplexDataQuerySelection(IList<string> constraintAttributeValues, string constraintAttributeId)
            {
                ISet<IComplexComponentValue> complexComponentValues = new HashSet<IComplexComponentValue>();

                if (constraintAttributeValues != null)
                {
                    foreach (string value in constraintAttributeValues)
                    {
                        IComplexComponentValue complexComponentValue = new ComplexComponentValueImpl(
                                value, OrderedOperator.GetFromEnum(OrderedOperatorEnumType.Equal), SdmxStructureEnumType.Dimension);
                        complexComponentValues.Add(complexComponentValue);
                    }
                }

                return new ComplexDataQuerySelectionImpl(constraintAttributeId, complexComponentValues);
            }

            internal static void ApplyContentConstraints(IList<IComplexDataQuerySelectionGroup> complexDataQuerySelectionGroups, RestDataQueryParamsV2 queryParams, IStructureReference dataflowReference)
            {

                IList<IContentConstraintObject> IallowedContentConstraintObjects = GetAllowedContentConstraints(queryParams, dataflowReference);

                if (IallowedContentConstraintObjects != null)
                {
                    OrderedOperator orderedOperatorFrom = OrderedOperator.GetFromEnum(OrderedOperatorEnumType.GreaterThanOrEqual);
                    OrderedOperator orderedOperatorTo = OrderedOperator.GetFromEnum(OrderedOperatorEnumType.LessThanOrEqual);
                    if (complexDataQuerySelectionGroups.Any())
                    {
                        complexDataQuerySelectionGroups.Add(new ComplexDataQuerySelectionGroupImpl(new HashSet<IComplexDataQuerySelection>(), null, orderedOperatorFrom, null, orderedOperatorTo, null));
                    }

                    IComplexDataQuerySelectionGroup complexDataQuerySelectionGroup = complexDataQuerySelectionGroups[0];

                    ISet<IComplexDataQuerySelection> complexSelections = new HashSet<IComplexDataQuerySelection>();

                    // finalize dateFrom, dateTo before setting
                    ISdmxDate dateFrom = null;
                    ISdmxDate dateTo = null;

                    foreach (IContentConstraintObject allowedContentConstraint in IallowedContentConstraintObjects)
                    {

                        if (allowedContentConstraint.IncludedCubeRegion == null ||
                                !allowedContentConstraint.IncludedCubeRegion.KeyValues.Any() && !allowedContentConstraint.IncludedCubeRegion.AttributeValues.Any())
                        {
                            continue;
                        }

                        foreach (IKeyValues constraintCubeRegion in allowedContentConstraint.IncludedCubeRegion.KeyValues)
                        {
                            if (constraintCubeRegion.TimeRange != null &&
                                    (constraintCubeRegion.TimeRange.StartDate != null || constraintCubeRegion.TimeRange.EndDate != null))
                            {

                                ISdmxDate cubeRegionFromDate = null;
                                if (constraintCubeRegion.TimeRange != null && constraintCubeRegion.TimeRange.StartDate != null)
                                {
                                    cubeRegionFromDate = constraintCubeRegion.TimeRange.StartDate;
                                }

                                if (complexDataQuerySelectionGroup.DateFrom != null && cubeRegionFromDate != null)
                                {
                                    if (complexDataQuerySelectionGroup.DateFrom.IsLater(cubeRegionFromDate))
                                    {
                                        dateFrom = complexDataQuerySelectionGroup.DateFrom;
                                    }
                                    else
                                    {
                                        dateFrom = cubeRegionFromDate;
                                    }
                                }
                                else if (complexDataQuerySelectionGroup.DateFrom != null && cubeRegionFromDate == null)
                                {
                                    dateFrom = complexDataQuerySelectionGroup.DateFrom;
                                }
                                else if (complexDataQuerySelectionGroup.DateFrom == null && cubeRegionFromDate != null)
                                {
                                    dateFrom = cubeRegionFromDate;
                                }

                                ISdmxDate cubeRegionDateTo = null;
                                if (constraintCubeRegion.TimeRange != null && constraintCubeRegion.TimeRange.EndDate != null)
                                {
                                    cubeRegionDateTo = constraintCubeRegion.TimeRange.EndDate;
                                }

                                if (complexDataQuerySelectionGroup.DateTo != null && cubeRegionDateTo != null)
                                {

                                    if (complexDataQuerySelectionGroup.DateTo.IsLater(cubeRegionDateTo))
                                    {
                                        dateTo = cubeRegionDateTo;
                                    }
                                    else
                                    {
                                        dateTo = complexDataQuerySelectionGroup.DateTo;
                                    }
                                }
                                else if (complexDataQuerySelectionGroup.DateTo != null && cubeRegionDateTo == null)
                                {
                                    dateTo = complexDataQuerySelectionGroup.DateTo;
                                }
                                else if (complexDataQuerySelectionGroup.DateTo == null && cubeRegionDateTo != null)
                                {
                                    dateTo = cubeRegionDateTo;
                                }

                                // TODO Should it continue if constraint has time range ?
                                continue;
                            }

                            if (constraintCubeRegion.Values == null || constraintCubeRegion.Values.Any())
                            {
                                continue;
                            }

                            ISet<IComplexDataQuerySelection> dataQuerySelectionSet = complexDataQuerySelectionGroup.Selections;
                            IComplexDataQuerySelection dataQuerySelection = null;
                            foreach (IComplexDataQuerySelection dataQuerySel in dataQuerySelectionSet)
                            {
                                if (dataQuerySel.ComponentId.Equals(constraintCubeRegion.Id, StringComparison.OrdinalIgnoreCase))
                                {
                                    dataQuerySelection = dataQuerySel;
                                    break;
                                }
                            }

                            // No user filter, add filter from the constraint.
                            if (dataQuerySelection == null)
                            {
                                complexSelections.Add(GetComplexDataQuerySelection(constraintCubeRegion.Values, constraintCubeRegion.Id));
                            }

                            // TODO Check if needed (copied from old code)
                            //						else {
                            //							if (!dataQuerySelection.Values.Any()) {
                            //								foreach (string value in constraintCubeRegion.Values) {
                            //									ComplexComponentValue complexComponentValue = new ComplexComponentValueImpl(
                            //											value, ORDERED_OPERATOR.EQUAL, SDMX_STRUCTURE_TYPE.DIMENSION);
                            //									dataQuerySelection.Values.add(complexComponentValue);
                            //								}
                            //							}
                            //							else {
                            //								// Get the intersection of the constraint and the user filter.
                            //								IList<string> filtersIntersect = constraintCubeRegion.Values.stream()
                            //										.distinct()
                            //										.filter(dataQuerySelection.Values::contains)
                            //										.collect(Collectors.toList());
                            //
                            //								if (filtersIntersect.Any()) {
                            //									throw new SdmxNoResultsException("No intersect values were found between constraint and filter");
                            //								}
                            //
                            //								dataQuerySelection.Values.clear();
                            //								ICollection<ComplexComponentValue> ComplexFiltersIntersect = filtersIntersect.stream().map(value => new ComplexComponentValueImpl(
                            //										value, ORDERED_OPERATOR.EQUAL, SDMX_STRUCTURE_TYPE.DIMENSION)).collect(Collectors.toList());
                            //								dataQuerySelection.Values.addAll(ComplexFiltersIntersect);
                            //
                            //							}
                            //						}
                        }

                        // Add all attribute constraints.
                        foreach (IKeyValues constraintAttribute in allowedContentConstraint.IncludedCubeRegion.AttributeValues)
                        {
                            if (constraintAttribute.Values == null || constraintAttribute.Values.Any())
                            {
                                continue;
                            }

                            complexSelections.Add(GetComplexDataQuerySelection(constraintAttribute.Values, constraintAttribute.Id));
                        }
                    }
                    //TODO bug here that removes existing user selections

                    // to set new selection group
                    complexDataQuerySelectionGroups.RemoveAt(0);
                    complexDataQuerySelectionGroups.Add(new ComplexDataQuerySelectionGroupImpl(complexSelections, dateFrom, orderedOperatorFrom, dateTo, orderedOperatorTo, null));
                }
            }

            internal static IList<IContentConstraintObject> GetAllowedContentConstraints(RestDataQueryParamsV2 queryParams, IStructureReference flowRef)
            {

                try
                {
                    RestV2CommonStructureQueryBuilder builder = new RestV2CommonStructureQueryBuilder();
                    RestStructureQueryParamsV2 structureParams = null;
                    CommonStructureQueryCore query = (CommonStructureQueryCore)builder.BuildCommonStructureQuery(structureParams);
  
                    //TODO use ICommonSdmxObjectRetrievalManager
                    ISdmxObjects IsdmxObjects = queryParams.IgetObjectRetrievalManager.GetMaintainables(
                            new RESTStructureQueryCore(
                                    StructureQueryDetail.GetFromEnum(StructureQueryDetailEnumType.Full),
                                    StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.Parents),
                                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ContentConstraint),
                                    flowRef,
                                    true));

                    if (IsdmxObjects.ContentConstraintObjects != null && !IsdmxObjects.ContentConstraintObjects.Any())
                    {

                        IList<IContentConstraintObject> IallowedContentConstraintObjects = new List<IContentConstraintObject>();

                        foreach (IContentConstraintObject IcontentConstraintObject in IsdmxObjects.ContentConstraintObjects)
                        {
                            if (!IcontentConstraintObject.IsDefiningActualDataPresent)
                            {
                                IallowedContentConstraintObjects.Add(IcontentConstraintObject);
                            }
                        }
                        return IallowedContentConstraintObjects;
                    }

                    return null;
                }
                catch (SdmxNoResultsException)
                {
                    return null;
                }

            }
        }
    }

}