// -----------------------------------------------------------------------
// <copyright file="RestCommonDataQueryBuilder.cs" company="EUROSTAT">
//   Date Created : 2014-06-17
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxDataParser.
//     SdmxDataParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxDataParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxDataParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Text;
using log4net;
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
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Common;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Complex;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference.Complex;
using Org.Sdmxsource.Util;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common
{
    /// <summary>
    ///     The Rest CommonDataQuery Builder
    /// </summary>
    public class RestCommonDataQueryBuilder : ICommonDataQueryBuilder<RestDataQueryParams>
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog LOG = LogManager.GetLogger(typeof(RestCommonDataQueryBuilder));

        /// <summary>
        ///    Rest Common DataQuery Builder
        /// </summary>
        public RestCommonDataQueryBuilder()
        {
        }

        /// <summary>
        ///    Build the Common DataQuery
        /// </summary>
        public ICommonDataQuery BuildCommonDataQuery(RestDataQueryParams queryParams)
       { 
            IList<ITimeRange> lastUpdatedDateTimeRange = null;
            if (queryParams.GetRequest.UpdatedAfter != null)
            {
                lastUpdatedDateTimeRange = new List<ITimeRange>();
                ITimeRange timeRange = new TimeRangeCore(false, queryParams.GetRequest.UpdatedAfter, null, true, false);
                lastUpdatedDateTimeRange.Add(timeRange);
            }

            IDataflowObject dataflow = queryParams.GetSdmxObjectRetrievalManager.GetMaintainableObject<IDataflowObject>(queryParams.GetRequest.FlowRef.MaintainableReference);
            if (dataflow == null)
            {               
                throw new SdmxNoResultsException("No Dataflow exists for query : " + queryParams.GetRequest.FlowRef.ToString());
            }

            IDataStructureObject dataStructure = queryParams.GetSdmxObjectRetrievalManager.GetMaintainableObject<IDataStructureObject>(dataflow.DataStructureRef.MaintainableReference);
            
            if (dataStructure == null)
            {
                throw new SdmxSemmanticException("DSD could not be found for query : " + dataflow.DataStructureRef.ToString());
            }

            String dimensionAtObservation = null;
            if (Sdmxsource.Util.ObjectUtil.ValidString(queryParams.GetRequest.DimensionAtObservation))
            {
                dimensionAtObservation = queryParams.GetRequest.DimensionAtObservation;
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
                    dimensionAtObservation = "AllDimensions";
                }
            }
            else if (!dimensionAtObservation.Equals("AllDimensions"))
            {
                var dimension = dataStructure.GetDimension(dimensionAtObservation);
                if (dimension == null)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (IDimension dim in dataStructure.GetDimensions(SdmxStructureEnumType.Dimension, SdmxStructureEnumType.MeasureDimension, SdmxStructureEnumType.TimeDimension))
                    {
                        sb.AppendLine(dim.Id);
                    }
                    throw new ArgumentNullException("Can not create DataQuery, The dimension at observation '" + dimensionAtObservation + "' is not included in the Dimension list of the DSD.  Allowed values are " + sb.ToString());
                }
            }

            List<IComplexDataQuerySelectionGroup> complexDataQuerySelectionGroups = new List<IComplexDataQuerySelectionGroup>();            
            ISet<IComplexDataQuerySelection> selections = new HashSet<IComplexDataQuerySelection>();
            if (queryParams.GetRequest.QueryList.Count > 0)
            {
                int i = 0;
                foreach (IDimension dimension in dataStructure.GetDimensions(SdmxStructureEnumType.Dimension, SdmxStructureEnumType.MeasureDimension))
                {
                    if (queryParams.GetRequest.QueryList.Count <= i)
                    {                        
                        throw new SdmxSemmanticException("Not enough key values in query, expecting " + dataStructure.GetDimensions(SdmxStructureEnumType.Dimension, SdmxStructureEnumType.MeasureDimension).Count.ToString() + " got " + queryParams.GetRequest.QueryList.Count.ToString());
                    }
                    var queriesForDimension = queryParams.GetRequest.QueryList[i];
                    if (queriesForDimension != null && queriesForDimension.Count > 0)
                    {
                        selections.Add(this.getComplexDataQuerySelection(new List<String>(queriesForDimension), dimension.Id));
                    }

                    i++;
                }
            }

            OrderedOperatorEnumType orderedOperatorFrom = OrderedOperatorEnumType.GreaterThanOrEqual;
            OrderedOperatorEnumType orderedOperatorTo = OrderedOperatorEnumType.LessThanOrEqual;

            if (ObjectUtil.ValidCollection(selections) || queryParams.GetRequest.StartPeriod != null || queryParams.GetRequest.EndPeriod != null)
            {
                complexDataQuerySelectionGroups.Add(new ComplexDataQuerySelectionGroupImpl(selections, queryParams.GetRequest.StartPeriod, orderedOperatorFrom, queryParams.GetRequest.EndPeriod, orderedOperatorTo, null));
            }

            if (queryParams.IsApplyContentConstraints)
            {
                List<IContentConstraintObject> allowedContentConstraintBeans = this.getAllowedContentConstraints(queryParams);

                if (allowedContentConstraintBeans != null)
                {
                    //bool isEmpty = !list.Any();
                    if (complexDataQuerySelectionGroups.Count == 0)
                    {
                        complexDataQuerySelectionGroups.Add(new ComplexDataQuerySelectionGroupImpl(new HashSet<IComplexDataQuerySelection>(), null, orderedOperatorFrom, null, orderedOperatorTo, null));
                    }

                    IComplexDataQuerySelectionGroup complexDataQuerySelectionGroup = complexDataQuerySelectionGroups[0];
                    ISet<IComplexDataQuerySelection> complexSelections = new HashSet<IComplexDataQuerySelection>();

                    // finalize dateFrom, dateTo before setting
                    ISdmxDate dateFrom = null;
                    ISdmxDate dateTo = null;

                    foreach (var allowedContentConstraint in allowedContentConstraintBeans)
                    {

                        if (allowedContentConstraint.IncludedCubeRegion == null || allowedContentConstraint.IncludedCubeRegion.KeyValues.Count > 0 && allowedContentConstraint.IncludedCubeRegion.AttributeValues.Count > 0)
                        {
                            continue;
                        }

                        foreach (IKeyValues constraintCubeRegion in allowedContentConstraint.IncludedCubeRegion.KeyValues)
                        {
                            if (constraintCubeRegion.TimeRange != null && (constraintCubeRegion.TimeRange.StartDate != null || constraintCubeRegion.TimeRange.EndDate != null))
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

                            if (constraintCubeRegion.Values == null || constraintCubeRegion.Values.Count == 0)
                            {
                                continue;
                            }

                            ISet<IComplexDataQuerySelection> dataQuerySelectionSet = complexDataQuerySelectionGroup.Selections;
                            IComplexDataQuerySelection dataQuerySelection = null;
                            foreach (var dataQuerySel in dataQuerySelectionSet)
                            {                                
                                if (string.Equals(dataQuerySel.ComponentId, constraintCubeRegion.Id, StringComparison.InvariantCultureIgnoreCase))                                
                                {
                                    dataQuerySelection = dataQuerySel;
                                    break;
                                }
                            }

                            // No user filter, add filter from the constraint.
                            if (dataQuerySelection == null)
                            {
                                complexSelections.Add(this.getComplexDataQuerySelection((List<string>)constraintCubeRegion.Values, constraintCubeRegion.Id));
                            }

                        }

                        // Add all attribute constraints.
                        foreach (var constraintAttribute in allowedContentConstraint.IncludedCubeRegion.AttributeValues)
                        {
                            if (constraintAttribute.Values == null || constraintAttribute.Values.Count == 0)
                            {
                                continue;
                            }

                            complexSelections.Add(this.getComplexDataQuerySelection((List<string>)constraintAttribute.Values, constraintAttribute.Id));
                        }
                    }

                // to set new selection group
                complexDataQuerySelectionGroups.RemoveAt(0);
                complexDataQuerySelectionGroups.Add(new ComplexDataQuerySelectionGroupImpl(complexSelections, dateFrom, orderedOperatorFrom, dateTo, orderedOperatorTo, null));
            }
        }

            CommonDataQueryImpl.CommonDataQueryBuilder commonDataQueryBuilder = new CommonDataQueryImpl.CommonDataQueryBuilder(CommonDataQueryType.REST, queryParams.GetDataType, dataStructure, dataflow)
                .includeHistory(queryParams.GetRequest.IncludeHistory)
                .dimensionAtObservation(dimensionAtObservation)
                .dataQueryDetail(queryParams.GetRequest.QueryDetail)
                .lastUpdatedDateTimeRange(lastUpdatedDateTimeRange)
                .firstNObservations(queryParams.GetRequest.FirstNObservations)
                .lastNObservations(queryParams.GetRequest.LastNObsertations)
                .selectionGroups(complexDataQuerySelectionGroups)
                .annotationsRequested(queryParams.GetRequest.GetAnnotations)
                ;

            return commonDataQueryBuilder.build();
        }

        private List<IContentConstraintObject> getAllowedContentConstraints(RestDataQueryParams queryParams)
        {
            try
            {
                ISdmxObjects sdmxObjects = queryParams.GetSdmxObjectRetrievalManager.GetMaintainables(
                new RESTStructureQueryCore(
                    StructureQueryDetail.GetFromEnum(StructureQueryDetailEnumType.Full),
                    StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.Parents),
                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ContentConstraint),
                    queryParams.GetRequest.FlowRef,
                    true));

                if (sdmxObjects.ContentConstraintObjects != null && sdmxObjects.ContentConstraintObjects.Count > 0)
                {

                    ISet<IContentConstraintObject> allowedContentConstraintBeans = new HashSet<IContentConstraintObject>();

                    foreach (var contentConstraintBean in sdmxObjects.ContentConstraintObjects)
                    {
                        if (!contentConstraintBean.IsDefiningActualDataPresent)
                        {
                            allowedContentConstraintBeans.Add(contentConstraintBean);
                        }
                    }
                    return (List<IContentConstraintObject>)allowedContentConstraintBeans;
                }

                return null;
            }            
            catch (SdmxNoResultsException e)
            {
                return null;
            }
        }


        private IComplexDataQuerySelection getComplexDataQuerySelection(List<String> constraintAttributeValues, String constraintAttributeId)
        {
            var complexComponentValues = new HashSet<IComplexComponentValue>();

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

