// -----------------------------------------------------------------------
// <copyright file="DataQueryBuilderRest.cs" company="EUROSTAT">
//   Date Created : 2013-05-17
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxQueryBuilder.
//     SdmxQueryBuilder is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxQueryBuilder is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxQueryBuilder.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Builder
{
    #region Using Directives

    using System;
    using System.Collections.Generic;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.Util.Date;

    #endregion

    /// <summary>
    ///     DataQueryBuilderRest class
    /// </summary>
    public class DataQueryBuilderRest : IDataQueryBuilder<string>
    {
        /// <summary>
        ///     Get a string based DataQuery
        /// </summary>
        /// <param name="dataQuery">The data query</param>
        /// <returns>the data query</returns>
        /// <exception cref="ArgumentNullException">
        ///     dataQuery
        ///     or
        ///     dataQuery
        /// </exception>
        public string BuildDataQuery(IDataQuery dataQuery)
        {
            if (dataQuery == null)
            {
                throw new ArgumentNullException("dataQuery");
            }

            IDataStructureObject keyFamily = dataQuery.DataStructure;

            StringBuilder sb = new StringBuilder();

            sb.Append("data/");

            AppendDataflow(dataQuery, sb);

            IDictionary<string, ISet<string>> selections = new Dictionary<string, ISet<string>>();

            DateTime? dateFrom = null;
            DateTime? dateTo = null;

            if (dataQuery.HasSelections())
            {
                IDataQuerySelectionGroup dataQuerySelectionGroup = dataQuery.SelectionGroups[0];
                if (dataQuerySelectionGroup.DateFrom != null)
                {
                    dateFrom = dataQuerySelectionGroup.DateFrom.Date;
                }

                if (dataQuerySelectionGroup.DateTo != null)
                {
                    dateTo = dataQuerySelectionGroup.DateTo.Date;
                }

                foreach (IDataQuerySelection currentSelection in dataQuerySelectionGroup.Selections)
                {
                    selections.Add(currentSelection.ComponentId, currentSelection.Values);
                }
            }

            if (selections.Count == 0)
            {
                sb.Append("all");
            }
            else
            {
                AppendDimensions(keyFamily, sb, selections);
            }

            AppendProvider(dataQuery, sb);

            this.AppendParameter(dataQuery, sb, dateFrom, dateTo);

            return sb.ToString();
        }

        /// <summary>
        /// Appends the dimensions.
        /// </summary>
        /// <param name="keyFamily">The key family.</param>
        /// <param name="sb">The buffer to append to.</param>
        /// <param name="selections">The selections.</param>
        private static void AppendDimensions(IDataStructureObject keyFamily, StringBuilder sb, IDictionary<string, ISet<string>> selections)
        {
            string concatPeriod = string.Empty;

            foreach (IDimension dim in keyFamily.GetDimensions(SdmxStructureEnumType.Dimension))
            {
                sb.Append(concatPeriod);
                string conceptId = dim.Id;
                ISet<string> conceptSelections;
                if (selections.TryGetValue(conceptId, out conceptSelections))
                {
                    string concatPlus = string.Empty;

                    foreach (string currentSelection in conceptSelections)
                    {
                        sb.Append(concatPlus);
                        sb.Append(currentSelection);
                        concatPlus = "+";
                    }
                }

                concatPeriod = ".";
            }
        }

        /// <summary>
        /// Appends the dataflow.
        /// </summary>
        /// <param name="dataQuery">The data query.</param>
        /// <param name="sb">The buffer to append to.</param>
        /// <exception cref="System.ArgumentNullException">The <paramref name="dataQuery"/>   is null.</exception>
        private static void AppendDataflow(IBaseDataQuery dataQuery, StringBuilder sb)
        {
            if (dataQuery.Dataflow != null)
            {
                IDataflowObject dataflow = dataQuery.Dataflow;
                sb.Append(dataflow.AgencyId);
                sb.Append(",");
                sb.Append(dataflow.Id);
                sb.Append(",");
                sb.Append(dataflow.Version);
                sb.Append("/");
            }
            else
            {
                throw new ArgumentNullException("dataQuery");
            }
        }

        /// <summary>
        /// Appends the provider.
        /// </summary>
        /// <param name="dataQuery">The data query.</param>
        /// <param name="sb">The buffer to append to.</param>
        private static void AppendProvider(IBaseDataQuery dataQuery, StringBuilder sb)
        {
            string providerAgency = null;
            string providerId = null;

            if (dataQuery.DataProvider != null)
            {
                foreach (IDataProvider currentProvider in dataQuery.DataProvider)
                {
                    if (providerAgency != null && !providerAgency.Equals(currentProvider.MaintainableParent.AgencyId))
                    {
                        providerAgency = "*";
                    }
                    else
                    {
                        providerAgency = currentProvider.MaintainableParent.AgencyId;
                    }

                    if (providerId != null && !providerId.Equals(currentProvider.Id))
                    {
                        providerId = "ALL";
                    }
                    else
                    {
                        providerId = currentProvider.Id;
                    }
                }
            }

            if (!"all".Equals(providerId) && (providerId != null))
            {
                if (!"all".Equals(providerAgency) && (providerAgency != null))
                {
                    sb.Append("/" + providerAgency + "," + providerId + "/");
                }
                else
                {
                    sb.Append("/" + providerId + "/");
                }
            }
            else
            {
                sb.Append("/ALL/");
            }
        }

        /// <summary>
        /// Appends the parameters to <paramref name="sb"/>.
        /// </summary>
        /// <param name="dataQuery">The data query.</param>
        /// <param name="sb">The buffer to append to.</param>
        /// <param name="dateFrom">The date from.</param>
        /// <param name="dateTo">The date to.</param>
        private void AppendParameter(IDataQuery dataQuery, StringBuilder sb, DateTime? dateFrom, DateTime? dateTo)
        {
            bool firstAppend = true;
            if (dataQuery.FirstNObservations != null && dataQuery.FirstNObservations != 0)
            {
                this.AppendParam(true, "firstNObservations", dataQuery.FirstNObservations, sb);
                firstAppend = false;
            }

            if (dataQuery.LastNObservations != null && dataQuery.LastNObservations != 0)
            {
                this.AppendParam(firstAppend, "lastNObservations", dataQuery.LastNObservations, sb);
                firstAppend = false;
            }

            if (dataQuery.DataQueryDetail != null)
            {
                this.AppendParam(firstAppend, "detail", dataQuery.DataQueryDetail.RestParam, sb);
                firstAppend = false;
            }

            if (dateFrom != null)
            {
                this.AppendParam(firstAppend, "startPeriod", DateUtil.FormatDate(dateFrom.Value, TimeFormatEnumType.Date), sb);
                firstAppend = false;
            }

            if (dateTo != null)
            {
                this.AppendParam(firstAppend, "endPeriod", DateUtil.FormatDate(dateTo.Value, TimeFormatEnumType.Date), sb);
                firstAppend = false;
            }

            if (dataQuery.DimensionAtObservation != null)
            {
                this.AppendParam(firstAppend, "dimensionAtObservation", dataQuery.DimensionAtObservation, sb);
            }

            if(dateFrom != null || dateTo != null)
            {
                CommonTimePeriodFilter timePeriodFilter = CommonTimePeriodFilter
               .Create(LogicalOperator.Or)
               .StartsAt(DateUtil.FormatDate(dateFrom.Value, TimeFormatEnumType.Date))
               .WithStartPeriodOperator(RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.GreaterThanOrEqualTo))
               .EndsAt(DateUtil.FormatDate(dateTo.Value, TimeFormatEnumType.Date))
               .WithEndPeriodOperator(RESTQueryOperator.GetFromEnum(RESTQueryOperatorEnumType.LessThanOrEqualTo))
               .Build();

                dataQuery.TimeFilters.Add(timePeriodFilter);

                if (dataQuery.TimeFilters != null)
                {
                    this.AppendParam(firstAppend, "", dataQuery.TimeFilters, sb);

                }
            }

           
        }

        /// <summary>
        ///     Append parameter and value to string builder
        /// </summary>
        /// <param name="firstAppend">The first append</param>
        /// <param name="param">The parameter</param>
        /// <param name="value">The value</param>
        /// <param name="sb">The string builder</param>
        private void AppendParam(bool firstAppend, string param, object value, StringBuilder sb)
        {
            if (firstAppend)
            {
                sb.Append("?");
            }
            else
            {
                sb.Append("&");
            }

            sb.Append(param + "=" + value);
        }
    }
}