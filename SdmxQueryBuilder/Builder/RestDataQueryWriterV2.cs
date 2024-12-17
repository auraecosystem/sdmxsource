// -----------------------------------------------------------------------
// <copyright file="RestDataQueryWriterV2.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Querybuilder.Builder
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Org.Sdmxsource.Sdmx.Api.Builder.Common;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Complex;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common.Data;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    public class RestDataQueryWriterV2 : IDataQueryWriter<StringBuilder>
    {

        private readonly StringBuilder _stringBuilder;

        public RestDataQueryWriterV2(StringBuilder stringBuilder)
        {
            this._stringBuilder = stringBuilder ?? throw new ArgumentNullException(nameof(stringBuilder));

        }

        /// <summary> 
        /// Write the given structure query to the given format.     
        /// </summary>
        /// <param name=" query"> 
        ///   The Common structure query 
        /// </param>      
        public StringBuilder WriteDataQuery(ICommonDataQuery query)
        {
            if (query == null)
            {
                throw new ArgumentNullException(nameof(query));
            }

            string context = GetResource(query);
            MaintainableRefObjectImpl IrefObject = new MaintainableRefObjectImpl();

            if (query.Dataflows.Any())
            {
                IList<IDataStructureObject> dataStructures = query.DataStructures;
                IrefObject.AgencyId = ExtractMaintainableInfo(dataStructures, ds => ds.AgencyId);
                IrefObject.MaintainableId = ExtractMaintainableInfo(dataStructures, ds => ds.Id);
                IrefObject.Version = ExtractMaintainableInfo(dataStructures, ds => ds.Version);
            }
            else
            {
                IList<IDataflowObject> dataflows = query.Dataflows;
                IrefObject.AgencyId = ExtractMaintainableInfo(dataflows, ds => ds.AgencyId);
                IrefObject.MaintainableId = ExtractMaintainableInfo(dataflows, ds => ds.Id);
                IrefObject.Version = ExtractMaintainableInfo(dataflows, ds => ds.Version);
            }

            IDataStructureObject dataStructureObject = query
                .DataStructures
                .FirstOrDefault(dsd => dsd.IsExternalReference != TertiaryBool.GetFromEnum(TertiaryBoolEnumType.True));

            IList<IDimension> dimensionObjects = dataStructureObject != null
                 ? dataStructureObject.GetDimensions(SdmxStructureEnumType.Dimension, SdmxStructureEnumType.MeasureDimension)
                 : new List<IDimension>();

            string key = ExtractSeriesKey(query, dimensionObjects);

            IDictionary<string, string> queryParameters = new Dictionary<string, string>();
            ExtractComponentFilter(query, queryParameters);

            AddMultiValuedDimensionsToComponentFilters(query, queryParameters);

            // support only for time filters
            if (ObjectUtil.ValidCollection(query.TimeFilters))
            {
                ExtractTimeFilters(query, queryParameters);
            }


            if (query.LastUpdatedDateTimeRange != null)
            {
                var firstNonNullStartDate = query.LastUpdatedDateTimeRange
                    .Select(timeRange => timeRange.StartDate)
                    .FirstOrDefault(date => date != null);

                if (firstNonNullStartDate != null)
                {
                    var formattedDate = firstNonNullStartDate.Convert(TimeFormat.DateTime).DateInSdmxFormat;
                    queryParameters.Add("updatedAfter", formattedDate);
                 
                }                            
            }

            if (query.FirstNObservations != null && query.FirstNObservations > 0)
            {
                queryParameters.Add("firstNObservations", query.FirstNObservations.ToString());
            }
            if (query.LastNObservations != null && query.LastNObservations > 0)
            {
                queryParameters.Add("lastNObservations", query.FirstNObservations.ToString());

            }
            if (ObjectUtil.ValidString(query.DimensionAtObservation) && "TIME_PERIOD".Equals(query.DimensionAtObservation)) // TIME_DIMENSION_FIXED_ID = "TIME_PERIOD"
            {
                queryParameters.Add("dimensionAtObservation", query.DimensionAtObservation);
            }
            TryAddAttributes(queryParameters, query.Attributes, query.SpecificAttributes);
            TryAddMeasures(queryParameters, query.Measures, query.SpecificMeasures);

            if (query.IncludeHistory)
            {
                queryParameters.Add("includeHistory", "true");
            }

            RestDataRequestParams dataRequestParams = RestDataRequestParams
                    .CreateV2RequestParams(context,
                            IrefObject.AgencyId,
                            IrefObject.MaintainableId,
                            IrefObject.Version,
                            key,
                            queryParameters);
            WriteDataQuery(dataRequestParams);

            return _stringBuilder;
        }

        private static string ExtractMaintainableInfo<T>(IList<T> dataStructures, Func<T, string> method) where T : IMaintainableObject
        {
            return dataStructures.Select(method).Distinct().Aggregate((current, next) => current + "," + next);
        }

        private static void TryAddAttributes(IDictionary<string, string> queryParameters, Attributes attributes, IList<string> specificAttributes)
        {
            if (attributes != null && attributes != Attributes.GetFromEnum(AttributesEnumType.Dsd))
            {
                if (attributes == Attributes.GetFromEnum(AttributesEnumType.Specific))
                {
                    queryParameters.Add("attributes", string.Join(",", specificAttributes));
                }
                else
                {
                    queryParameters.Add("attributes", attributes.RestParam);
                }
            }
        }

        private static void TryAddMeasures(IDictionary<string, string> queryParameters, Measures measures, IList<string> specificMeasures)
        {
            if (measures != null && measures != Measures.GetFromEnum(MeasuresEnumType.All))
            {
                if (measures == Measures.GetFromEnum(MeasuresEnumType.Specific))
                {
                    queryParameters.Add("measures", string.Join(",", specificMeasures));
                }
                else
                {
                    queryParameters.Add("measures", measures.RestParam);
                }
            }
        }
        private static void ExtractTimeFilters(ICommonDataQuery query, IDictionary<string, string> queryParameters)
        {
            IList<string> values = new List<string>();
            foreach (ICommonTimePeriodFilter filter in query.TimeFilters)
            {
                AppendLogicalOperatorIfNotEmpty(values, filter.LogicalOperator);
                if (filter.StartOrEqualPeriod != null)
                {
                    switch (filter.StartOrEqualPeriod.RangeType)
                    {
                        case RangeType.Inclusive:
                            values.Add("ge:");
                            break;
                        case RangeType.Exclusive:
                            values.Add("gt:");
                            break;
                        case RangeType.Exact:
                            values.Add("eq:");
                            break;
                    }
                    values.Add(filter.StartOrEqualPeriod.DateInSdmxFormat);
                }

                if (filter.StartOrEqualPeriod != null && filter.EndPeriod != null)
                {
                    values.Add("+");
                }

                if (filter.EndPeriod != null)
                {
                    switch (filter.EndPeriod.RangeType)
                    {
                        case RangeType.Inclusive:
                            values.Add("le:");
                            break;
                        case RangeType.Exclusive:
                            values.Add("lt:");
                            break;
                        case RangeType.Exact:
                            // NOT POSSIBLE ?
                            values.Add("eq:");
                            break;
                    }
                    values.Add(filter.EndPeriod.DateInSdmxFormat);
                }
            }
            if (values.Any())
            {
                queryParameters.Add(GetCompParameter("TIME_PERIOD"), string.Join("", values)); // TIME_DIMENSION_FIXED_ID = "TIME_PERIOD"
            }
        }

        private static void AddMultiValuedDimensionsToComponentFilters(ICommonDataQuery query, IDictionary<string, string> queryParameters)
        {
            IDictionary<string, ISet<string>> multiValueDimensions = GetMultiValueDimensions(query);
            foreach (KeyValuePair<string, ISet<string>> multiValuesOfDim in multiValueDimensions)
            {
                string cparam = GetCompParameter(multiValuesOfDim.Key);
                string existingCparam = queryParameters[cparam];
                if (existingCparam == null)
                {
                    queryParameters.Add(cparam, OrValues("", multiValuesOfDim.Value));
                }
                else
                {
                    queryParameters.Add(cparam, existingCparam + "," + OrValues("", multiValuesOfDim.Value));
                }
            }
        }

        private static string ExtractSeriesKey(ICommonDataQuery query, IList<IDimension> IdimensionObjects)
        {
            StringBuilder seriesKeyBuilder = new StringBuilder();
            bool first = true;
            // For multiple DSD we need to consider one dsd and hope it is compatible with all others
            foreach (IComplexDataQuerySelectionGroup selectionGroup in query.SelectionGroups.Where(s => !s.Selections.Any()).ToList())
            {
                if (!first)
                {
                    seriesKeyBuilder.Append(",");
                }

                IList<string> dimensionValues = new List<string>();
                // it must in the order of the dimensions in the DSD
                foreach (IDimension dimension in IdimensionObjects)
                {
                    string id = dimension.Id;
                    if (selectionGroup.HasSelectionForConcept(id))
                    {
                        IComplexDataQuerySelection selectionsForConcept = selectionGroup.GetSelectionsForConcept(id);
                        if (selectionsForConcept.HasMultipleValues())
                        {
                            dimensionValues.Add("*");
                            // Alternative more correct ? use cartesian
                        }
                        else
                        {
                            string value = selectionsForConcept.Value.Value;
                            dimensionValues.Add(value);
                        }
                    }
                    else
                    {
                        dimensionValues.Add("*");
                    }
                }
                seriesKeyBuilder.Append(string.Join(".", dimensionValues));
                first = false;
            }
            return seriesKeyBuilder.ToString();
        }

        private static IDictionary<string, ISet<string>> GetMultiValueDimensions(ICommonDataQuery query)
        {
            // get any dimensions with multiple values from selections.
            // Important ! NOT TO BE CONFUSED WITH ARRAY VALUES
            // we can't have multivalues in key like we did in sdmx rest 1.0 api.
            // so we will put them in c query parameters and use wild
            // we store them in multiValueDimensions, where the dimension id is the key and the multiple values the value
            // NOTE this is not full proof, that needs cartesian product
            IDictionary<string, ISet<string>> multiValueDimensions = (IDictionary<string, ISet<string>>)query.SelectionGroups               
                .SelectMany(complexDataQuerySelectionGroup => complexDataQuerySelectionGroup.Selections)
                .Where(complexDataQuerySelection => complexDataQuerySelection.HasMultipleValues())
                .ToDictionary(
                    complexDataQuerySelection => complexDataQuerySelection.ComponentId,
                    complexDataQuerySelection => complexDataQuerySelection.Values
                        .Select(complexComponentValue => complexComponentValue.Value)                       
                );


            query.SelectionGroups
                 .SelectMany(complexDataQuerySelectionGroup => complexDataQuerySelectionGroup.Selections)
                 .Where(complexDataQuerySelection => !complexDataQuerySelection.HasMultipleValues())
                 .Where(complexDataQuerySelection => multiValueDimensions.ContainsKey(complexDataQuerySelection.ComponentId))
                 .ToList()
                 .ForEach(complexDataQuerySelection =>
                     multiValueDimensions[complexDataQuerySelection.ComponentId]
                     .Add(complexDataQuerySelection.Value.Value)
        );
            return multiValueDimensions;
        }

        private static void ExtractComponentFilter(ICommonDataQuery query, IDictionary<string, string> queryParameters)
        {
            if (!ObjectUtil.ValidCollection(query.ComponentFilters))
            {
                return;
            }
            foreach (ComponentFilter componentFilter in query.ComponentFilters)
            {
                string id = componentFilter.ComponentName;
                IList<string> values = new List<string>();
                ComponentFilterIterator iterator = (ComponentFilterIterator)componentFilter.StartIterator();
                while (iterator.MoveNext())
                {
                    ComponentFilter filter = iterator.Current;
                    AppendLogicalOperatorIfNotEmpty(values, (LogicalOperator)filter.LogicalOperator);
                    string operatorStr = GetOperator(filter);

                    values.Add(operatorStr);

                    // More likely is not (longer?) correct to use the same operatorStr for all values
                    // each value has its own operatorStr and defaults to eq
                    // See updated https://github.com/sdmx-twg/sdmx-rest/blob/master/doc/data.md
                    if (filter.HasArrayValues)
                    {
                        // A + B + C OR D + E + F
                        string result = string.Join("," + operatorStr, filter.ArrayValues.Select(arrayValues => string.Join("+" + operatorStr, arrayValues)));

                        values.Add(result);
                    }
                    else
                    {
                        values.Add(OrValues(operatorStr, filter.Values));

                    }
                }
                queryParameters.Add(GetCompParameter(id), string.Join("", values));
            }
        }

        private static string OrValues(string operatorStr, IEnumerable<string> values)
        {
            return string.Join("," + operatorStr, values);
        }

        private static string GetCompParameter(string id)
        {
            return string.Format("c[%1$s]", id);
        }

        private static void AppendLogicalOperatorIfNotEmpty(IList<string> values, LogicalOperator logicalOperator)
        {
            if (values.Any())
            {
                if (logicalOperator == LogicalOperator.And)
                {
                    values.Add("+");
                }

                else if (logicalOperator == LogicalOperator.Or)
                {
                    values.Add(",");
                }
            }
        }

        private static string GetOperator(ComponentFilter filter)
        {
            string operatorType;
            if (filter.OperatorType != RESTQueryOperatorEnumType.Equals)
            {
                operatorType = filter.OperatorType.EnumType + ":";
            }
            else
            {
                operatorType = string.Empty;
            }
            return operatorType;
        }


        public void WriteDataQuery(RestDataRequestParams query)
        {
            AppendPathPart(_stringBuilder, "data");
            AppendPathPart(_stringBuilder, query?.Context ?? throw new ArgumentNullException(nameof(query.Context)));
            AppendPathPartOrWildcard(_stringBuilder, query.AgencyID, "*");
            AppendPathPartOrWildcard(_stringBuilder, query.ResourceID, "*");
            AppendPathPartOrWildcard(_stringBuilder, query.Version, "+");
            AppendPathPartOrWildcard(_stringBuilder, query.Key, "*");
            if (query.QueryParameters != null && !query.QueryParameters.Any())
            {
                _stringBuilder.Append('?');


                string result = string.Join("&", query.QueryParameters.Select(kv => string.Format("{0}={1}", kv.Key, kv.Value)));

                _stringBuilder.Append(result);
            }
        }

        private string GetResource(ICommonDataQuery structureQuery)
        {
            // TODO add support for context when CommonDataQuery
            return structureQuery.Dataflows.Any() ? "datastructure" : "dataflow";
        }

        private static void AppendPathPart(StringBuilder sb, string append)
        {
            sb.Append(append).Append('/');
        }

        private static void AppendPathPartOrWildcard(StringBuilder sb, string append, string wildcard)
        {
            if (ObjectUtil.ValidString(append))
            {
                AppendPathPart(sb, append);
            }
            else
            {
                AppendPathPart(sb, wildcard);
            }
        }

    }

}