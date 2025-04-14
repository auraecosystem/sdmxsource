// -----------------------------------------------------------------------
// <copyright file="RestCommonDataQueryBuilder.cs" company="EUROSTAT">
//   Date Created : 2024-12-02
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Org.Sdmxsource.Sdmx.Api.Builder.Common;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Sdmxobjects.Builder.Common.Data;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Complex;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry;
    using Org.Sdmxsource.Util;

    public class RestCommonDataQueryBuilder : ICommonDataQueryBuilder<RestDataQueryParams>
    {


        public RestCommonDataQueryBuilder()
        {
        }


        //@Override
        public ICommonDataQuery BuildCommonDataQuery(RestDataQueryParams queryParams)
        {

            IList<ICommonTimePeriodFilter> commonTimePeriodFilters = new List<ICommonTimePeriodFilter>();
            IList<ITimeRange> lastUpdatedDateTimeRange = null;
            if (queryParams.Request.UpdatedAfter != null)
            {
                lastUpdatedDateTimeRange = new List<ITimeRange>();
                ITimeRange timeRange = new SdmxObjects.Model.Objects.Reference.Complex.TimeRangeCore(false, queryParams.Request.UpdatedAfter, null, true, false);
                lastUpdatedDateTimeRange.Add(timeRange);
            }

            IDataflowObject dataflow = (IDataflowObject)queryParams.ObjectRetrievalManager.GetMaintainableObject(queryParams.Request.FlowRef);
            if (dataflow == null)
            {
                throw new SdmxNoResultsException("No Dataflow exists for query : " + queryParams.Request.FlowRef);
            }

            IDataStructureObject dataStructure = (IDataStructureObject)queryParams.ObjectRetrievalManager.GetMaintainableObject(dataflow.DataStructureRef);
            if (dataStructure == null)
            {
                throw new SdmxSemmanticException("DSD could not be found for query : " + dataflow.DataStructureRef);
            }

            string dimensionAtObservation = null;
            if (ObjectUtil.ValidString(queryParams.Request.DimensionAtObservation))
            {
                dimensionAtObservation = queryParams.Request.DimensionAtObservation;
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

            IList<IComplexDataQuerySelectionGroup> complexDataQuerySelectionGroups = new List<IComplexDataQuerySelectionGroup>();
            ISet<IComplexDataQuerySelection> selections = new HashSet<IComplexDataQuerySelection>();
            if (queryParams.Request.QueryList.Count > 0)
            {
                int i = 0;
                //this is the place where we can use specific selections for dimensions, separated with dots
                foreach (IDimension dimension in dataStructure.GetDimensions(SdmxStructureEnumType.Dimension, SdmxStructureEnumType.MeasureDimension))
                {
                    if (queryParams.Request.QueryList.Count <= i)
                    {
                        throw new SdmxSemmanticException("Not enough key values in query, expecting " + dataStructure.GetDimensions(SdmxStructureEnumType.Dimension, SdmxStructureEnumType.MeasureDimension).Count + " got " + queryParams.Request.QueryList.Count);
                    }
                    ISet<string> queriesForDimension = queryParams.Request.QueryList[i];
                    if (queriesForDimension != null && queriesForDimension.Count > 0)
                    {
                        selections.Add(this.GetComplexDataQuerySelection(new List<string>(queriesForDimension), dimension.Id));
                    }

                    i++;
                }
            }

            OrderedOperator orderedOperatorFrom = OrderedOperator.GetFromEnum(OrderedOperatorEnumType.GreaterThanOrEqual);
            OrderedOperator orderedOperatorTo = OrderedOperator.GetFromEnum(OrderedOperatorEnumType.LessThanOrEqual);

            // Time is handled in CommonTimePeriodFilter
            if (ObjectUtil.ValidCollection(selections))
            {
                complexDataQuerySelectionGroups.Add(new ComplexDataQuerySelectionGroupImpl(selections, null, orderedOperatorFrom, null, orderedOperatorTo, null));
            }

            if (queryParams.Request.StartPeriod != null || queryParams.Request.EndPeriod != null)
            {
                // new common API
                CommonTimePeriodFilter timePeriodFilter = CommonTimePeriodFilter
                        .Create(LogicalOperator.Or)
                        .StartsAt(queryParams.Request.StartPeriod)
                        .WithStartPeriodOperator(RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.GreaterThanOrEqualTo))
                        .EndsAt(queryParams.Request.EndPeriod)
                        .WithEndPeriodOperator(RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.LessThanOrEqualTo))
                        .Build();
                commonTimePeriodFilters.Add(timePeriodFilter);
            }

            // TODO move this to another class and should apply to all data queries
            if (queryParams.IsApplyContentConstraints)
            {
                IList<IContentConstraintObject> allowedContentConstraintObjects = this.GetAllowedContentConstraints(queryParams);

                if (allowedContentConstraintObjects != null)
                {
                    if (complexDataQuerySelectionGroups.Any())
                    {
                        complexDataQuerySelectionGroups.Add(new ComplexDataQuerySelectionGroupImpl(new HashSet<IComplexDataQuerySelection>(), null, orderedOperatorFrom, null, orderedOperatorTo, null));
                    }

                    IComplexDataQuerySelectionGroup complexDataQuerySelectionGroup = complexDataQuerySelectionGroups[0];

                    ISet<IComplexDataQuerySelection> complexSelections = new HashSet<IComplexDataQuerySelection>();

                    // finalize dateFrom, dateTo before setting
                    ISdmxDate dateFrom = null;
                    ISdmxDate dateTo = null;

                    foreach (IContentConstraintObject allowedContentConstraint in allowedContentConstraintObjects)
                    {

                        if (allowedContentConstraint.IncludedCubeRegion == null ||
                                allowedContentConstraint.IncludedCubeRegion.KeyValues.Any() && allowedContentConstraint.IncludedCubeRegion.AttributeValues.Any())
                        {
                            continue;
                        }

                        foreach (KeyValuesCore constraintCubeRegion in allowedContentConstraint.IncludedCubeRegion.KeyValues)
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
                                complexSelections.Add(this.GetComplexDataQuerySelection(constraintCubeRegion.Values, constraintCubeRegion.Id));
                            }

                            // TODO Check if needed (dataQuerySelection is not being used)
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
                        foreach (KeyValuesCore constraintAttribute in allowedContentConstraint.IncludedCubeRegion.AttributeValues)
                        {
                            if (constraintAttribute.Values == null || constraintAttribute.Values.Any())
                            {
                                continue;
                            }

                            complexSelections.Add(this.GetComplexDataQuerySelection(constraintAttribute.Values, constraintAttribute.Id));
                        }
                    }

                    //TODO bug here that removes existing user selections
                    // to set new selection group
                    complexDataQuerySelectionGroups.RemoveAt(0);
                    complexDataQuerySelectionGroups.Add(new ComplexDataQuerySelectionGroupImpl(complexSelections, dateFrom, orderedOperatorFrom, dateTo, orderedOperatorTo, null));
                }
            }

            CommonDataQuery.CommonDataQueryBuilder commonDataQueryBuilder = new CommonDataQuery.CommonDataQueryBuilder(CommonDataQueryType.Rest, queryParams.DataType,
                    new List<IDataStructureObject> { dataStructure }, new List<IDataflowObject> { dataflow })
                    .SetIncludeHistory(queryParams.Request.IncludeHistory)
                    .SetDimensionAtObservation(dimensionAtObservation)
                    .SetDataQueryDetail1(queryParams.Request.QueryDetail)
                    .SetLastUpdatedDateTimeRange(lastUpdatedDateTimeRange)
                    .SetFirstNObservations(queryParams.Request.FirstNObservations.Value)
                    .SetLastNObservations(queryParams.Request.LastNObsertations.Value)
                    .SetSelectionGroups(complexDataQuerySelectionGroups)
                    .TimeFilters(commonTimePeriodFilters)
                    .SetAnnotationsRequested(false); // TODO Annotations

            return commonDataQueryBuilder.Build();
        }

        private IList<IContentConstraintObject> GetAllowedContentConstraints(RestDataQueryParams queryParams)
        {

            try
            {
                //var structureParams = new RestStructureQueryParams()
                //    var query = new RestV1CommonStructureQueryBuilder().BuildCommonStructureQuery(queryParams)               
                ISdmxObjects sdmxObjects = queryParams.ObjectRetrievalManager.GetMaintainables(
                        new RESTStructureQueryCore(
                                StructureQueryDetail.GetFromEnum(StructureQueryDetailEnumType.Full),
                                StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.Parents),
                                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ContentConstraint),
                                queryParams.Request.FlowRef,
                                true));

                if (sdmxObjects.ContentConstraintObjects != null && !sdmxObjects.ContentConstraintObjects.Any())
                {

                    IList<IContentConstraintObject> allowedContentConstraintObjects = new List<IContentConstraintObject>();

                    foreach (IContentConstraintObject contentConstraintObject in sdmxObjects.ContentConstraintObjects)
                    {
                        if (!contentConstraintObject.IsDefiningActualDataPresent)
                        {
                            allowedContentConstraintObjects.Add(contentConstraintObject);
                        }
                    }
                    return allowedContentConstraintObjects;
                }

                return null;
            }
            catch (SdmxNoResultsException e)
            {
                return null;
            }
        }

        private IComplexDataQuerySelection GetComplexDataQuerySelection(IList<string> constraintAttributeValues, string constraintAttributeId)
        {
            ISet<IComplexComponentValue> complexComponentValues = new HashSet<IComplexComponentValue>();

            if (constraintAttributeValues != null)
            {
                foreach (string value in constraintAttributeValues)
                {
                    IComplexComponentValue complexComponentValue = new ComplexComponentValueImpl(
                            value, OrderedOperatorEnumType.Equal, SdmxStructureEnumType.Dimension);
                    complexComponentValues.Add(complexComponentValue);
                }
            }

            return new ComplexDataQuerySelectionImpl(constraintAttributeId, complexComponentValues);
        }

    }

}