// -----------------------------------------------------------------------
// <copyright file="RestAvailabilityQueryWriterV2.cs" company="EUROSTAT">
//   Date Created : 2025-01-08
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
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Builder.Common.Data;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Util.Extensions;

    public class RestAvailabilityQueryWriterV2 : IAvailabilityQueryWriter
    {        
        private readonly StringBuilder _stringBuilder;

        public RestAvailabilityQueryWriterV2(StringBuilder stringBuilder)
        {
            if (stringBuilder == null)
            {
                throw new ArgumentNullException(nameof(stringBuilder));
            }
            this._stringBuilder = stringBuilder; 
        }

        /// <summary> 
        /// Write the given availability query to the given format. 
        /// 
        /// </summary>
        /// <param name=" query"> 
        ///   The available constraint query 
        /// </param>         
        public void WriteAvailabilityQuery(IAvailableConstraintQueryWithComponentFilters query)
        {
            if (query == null)
            {
                throw new ArgumentNullException(nameof(query));
            }

            string context = GetResource(query);
            MaintainableRefObjectImpl refObject = new MaintainableRefObjectImpl();
            IList<IDataflowObject> dataflow = [query.Dataflow];
            refObject.AgencyId = ExtractMaintainableInfo(dataflow, m => m.AgencyId);
            refObject.MaintainableId = ExtractMaintainableInfo(dataflow, m => m.Id);
            refObject.Version = ExtractMaintainableInfo(dataflow, m=> m.Version);

            IDataStructureObject IdataStructureObject = query.DataStructure;

            IList<IDimension> IdimensionObjects = IdataStructureObject.GetDimensions(SdmxStructureEnumType.Dimension, SdmxStructureEnumType.MeasureDimension);

            string key = ExtractSeriesKey(query, IdimensionObjects);

            IDictionary<string, string> queryParameters = new Dictionary<string, string>();
            ExtractComponentFilter(query, queryParameters);

            // support only for time filters
            if (ObjectUtil.ValidCollection(query.TimeFilters))
            {
                ExtractTimeFilters(query, queryParameters);
            }


            if (query.LastUpdatedDate != null)
            {
                ISdmxDate sdmxDate = new SdmxDateCore(query.LastUpdatedDate.Date);
                queryParameters.Put("updatedAfter",
                                sdmxDate.Convert(TimeFormat.DateTime).DateInSdmxFormat);
            }

            RestDataRequestParams dataRequestParams = RestDataRequestParams
                    .CreateV2RequestParams(context,
                            refObject.AgencyId,
                            refObject.MaintainableId,
                            refObject.Version,
                            key,
                            queryParameters);
            WriteAvailabilityQuery(dataRequestParams, query);
        }

        private static string ExtractMaintainableInfo<T>(IList<T> dataStructures, Func<T, string> method) where T : IMaintainableObject
        {
            if(dataStructures == null || method == null)
            {
                throw new ArgumentNullException(nameof(dataStructures));
            }
                  
            return string.Join(",", dataStructures.Select(method).Distinct());
        }

        private static void ExtractTimeFilters(IAvailableConstraintQueryWithComponentFilters query, IDictionary<string, string> queryParameters)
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
                queryParameters.Put(GetCompParameter(DimensionObject.TimeDimensionFixedId), string.Join("", values));
            }
        }

        private static string ExtractSeriesKey(IAvailableConstraintQueryWithComponentFilters query, IList<IDimension> IdimensionObjects)
        {
            StringBuilder seriesKeyBuilder = new StringBuilder();
            IList<IKeyValues> selections = query.Selections.ToList();

            IList<string> dimensionValues = new List<string>();
            // it must in the order of the dimensions in the DSD
            foreach (IDimension dimension in IdimensionObjects)
            {
                string id = dimension.Id;
                IList<IKeyValues> selectionsForConcept = selections.Where(e => e.Id.Equals(dimension.Id)).ToList();

                if (query.HasSelectionForConcept(id))
                {
                    if (selectionsForConcept[0].Values.Count > 1)
                    {
                        dimensionValues.Add("*");
                    }
                    else
                    {
                        string value = selectionsForConcept[0].Values.First(); //Get(0);
                        dimensionValues.Add(value);
                    }
                }
                else
                {
                    dimensionValues.Add("*");
                }
            }
            if (dimensionValues.Where(e => e.Equals("*")).Count() == dimensionValues.Count)
            {
                return "*";
            }
            seriesKeyBuilder.Append(string.Join(".", dimensionValues));
            return seriesKeyBuilder.ToString();
        }

        private static void ExtractComponentFilter(IAvailableConstraintQueryWithComponentFilters query, IDictionary<string, string> queryParameters)
        {
            if (!ObjectUtil.ValidCollection(query.ComponentFilters))
            {             
                return;
            }
            foreach (ComponentFilter componentFilter in query.ComponentFilters)
            {
                string id = componentFilter.ComponentName;
                IList<string> values = new List<string>();
                IComponentFilterIterator iterator = componentFilter.StartIterator();
                while (iterator.MoveNext())
                {
                    ComponentFilter filter = iterator.Current;
                    AppendLogicalOperatorIfNotEmpty(values, filter.LogicalOperator.HasValue ? (LogicalOperator)filter.LogicalOperator : LogicalOperator.None );
                    string operatorStr = GetOperator(filter);

                    values.Add(operatorStr);

                    // More likely is not (longer?) correct to use the same operator for all values
                    // each value has its own operator and defaults to eq
                    // See updated https://github.com/sdmx-twg/sdmx-rest/blob/master/doc/data.md
                    if (filter.HasArrayValues)
                    {
                        // A + B + C OR D + E + F
                        values.Add(string.Join("," + operatorStr, filter.ArrayValues.Select(arrayValues => string.Join("+" + operatorStr, arrayValues))));
                    }
                    else
                    {
                        values.Add(OrValues(operatorStr, filter.Values));

                    }
                }
                queryParameters.Put(GetCompParameter(id), string.Join("", values));
            }
        }

        private static string OrValues(string operatorStr, IEnumerable<string> values)
        {
            return string.Join("," + operatorStr, values);
        }

        private static string GetCompParameter(string id)
        {
            return $"c[{id}]";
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
            string operatorStr = string.Empty;
            if (filter.OperatorType != RESTQueryOperatorEnumType.Equals)
            {
                operatorStr = RESTQueryOperator.GetFromEnum(filter.OperatorType.EnumType).OperatorType + ":";
            }
            else
            {
                operatorStr = "";
            }
            return operatorStr;
        }

        public void WriteAvailabilityQuery(RestDataRequestParams restParams, IAvailableConstraintQueryWithComponentFilters availabilityQuery)
        {
            if (restParams == null)
            {
                throw new ArgumentNullException();
            }

            AppendPathPart(_stringBuilder, "availability");
            AppendPathPart(_stringBuilder, restParams.Context);
            AppendPathPartOrWildcard(_stringBuilder, restParams.AgencyID, "*");
            AppendPathPartOrWildcard(_stringBuilder, restParams.ResourceID, "*");
            AppendPathPartOrWildcard(_stringBuilder, restParams.Version, "+");
            AppendPathPartOrWildcard(_stringBuilder, restParams.Key, "*");
            if (availabilityQuery.Components.Count > 0 && availabilityQuery.DataStructure.DimensionList.Dimensions.Count != availabilityQuery.Components.Count)
            {
                IList<string> componentIds = availabilityQuery.Components.Select(e => e.Id).ToList();
                AppendPathPartOrWildcard(_stringBuilder, string.Join(",", componentIds), "*");
            }
            bool first = true;
            if (availabilityQuery.SpecificStructureReference != null) 
            {
                _stringBuilder.Append("?references=");
                _stringBuilder.Append(availabilityQuery.SpecificStructureReference.StructureType.ToLower());
                first = false;
            }
            if (restParams.QueryParameters != null && restParams.QueryParameters.Any())
            {
                _stringBuilder.Append(first ? "?" : "+");
                                         
                _stringBuilder.Append(string.Join("&", restParams.QueryParameters.Select(kv => string.Format("{0}={1}", kv.Key, kv.Value))));
            }
        }

        private string GetResource(IAvailableConstraintQueryWithComponentFilters structureQuery)
        {
            // TODO add support for provisionagreement/datastructure
            return "dataflow";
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