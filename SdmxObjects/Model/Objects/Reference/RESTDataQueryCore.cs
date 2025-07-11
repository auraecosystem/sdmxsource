// -----------------------------------------------------------------------
// <copyright file="RESTDataQueryCore.cs" company="EUROSTAT">
//   Date Created : 2013-03-14
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference
{
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using System.Text.RegularExpressions;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query.Common;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    #endregion

    /// <summary>
    ///     The rest data query.
    /// </summary>
    public class RESTDataQueryCore : IRestDataQuery
    {
        /// <summary>
        ///     All elements
        /// </summary>
        public static readonly string All = "all";

        /// <summary>
        /// Overridable field for <see cref="All"/>.
        /// </summary>
        protected virtual string AllKeyword => All;

        /// <summary>
        /// Regex to take the attribute name in a c-parameter
        /// </summary>
        private readonly Regex _cParamRegex = new Regex(@"(?<=c\[)\w+(?=\])");

        private const string TIME_RANGE_ATTRIBUTE = "TIME_PERIOD";

        /// <summary>
        ///     The query list
        /// </summary>
        protected readonly IList<ISet<string>> _queryList;

        /// <summary>
        ///     The ReportingTimePeriod object
        /// </summary>
        private readonly ReportingTimePeriod _reportingTimePeriod = new ReportingTimePeriod();

        /// <summary>
        ///     The dimension at observation
        /// </summary>
        private string _dimensionAtObservation;

        /// <summary>
        ///     The end period
        /// </summary>
        private ISdmxDate _endPeriod;

        /// <summary>
        ///     The first n observation
        /// </summary>
        private int? _firstNObs;

        /// <summary>
        ///     The flow ref
        /// </summary>
        private IStructureReference _flowRef;

        /// <summary>
        ///     The last n observation
        /// </summary>
        private int? _lastNObs;

        /// <summary>
        ///     The provider ref
        /// </summary>
        private IStructureReference _providerRef;

        /// <summary>
        ///     The query detail
        /// </summary>
        private DataQueryDetail _queryDetail = DataQueryDetail.GetFromEnum(DataQueryDetailEnumType.Full);

        /// <summary>
        ///     The start period
        /// </summary>
        private ISdmxDate _startPeriod;

        /// <summary>
        ///     The updated after
        /// </summary>
        private ISdmxDate _updatedAfter;

        private bool _includeHistory;

        /// <summary>
        ///  Field for <see cref="ICommonTimePeriodFilter"/>
        /// </summary>
        private IList<ICommonTimePeriodFilter> _timeFilters = new List<ICommonTimePeriodFilter>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="RESTDataQueryCore" /> class.
        ///     Constructs a data query off a full or partial REST URL - the URL must start before the Data segment and be
        ///     complete, example input:
        ///     /data/IMF,PGI,1.0/156.BCA.BOP.L_B.Q?detail=full
        /// </summary>
        /// <param name="restString">The rest string.</param>
        /// <exception cref="SdmxSemmanticException">
        ///     Incomplete assignment in data query!
        /// </exception>
        public RESTDataQueryCore(string restString)
            : this(restString, null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="RESTDataQueryCore" /> class.
        ///     Constructs a data query off a full or partial REST URL - the URL must start before the Data segment and be
        ///     complete, example input:
        ///     /data/IMF,PGI,1.0/156.BCA.BOP.L_B.Q?detail=full
        /// </summary>
        /// <param name="reststring">
        ///     The rest query string.
        /// </param>
        /// <param name="queryParameters">
        ///     The query parameters.
        /// </param>
        /// <exception cref="System.ArgumentException">
        ///     Data query expected to start with 'data/'
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Incomplete assignment in data query!
        /// </exception>
        /// <exception cref="ArgumentNullException"><paramref name="reststring"/> is <see langword="null" />.</exception>
        public RESTDataQueryCore(string reststring, IDictionary<string, string> queryParameters)
        {
            if (reststring == null)
            {
                throw new ArgumentNullException("reststring");
            }

            this._queryList = new List<ISet<string>>();
            int dataIndex = reststring.IndexOf("data/", StringComparison.Ordinal);
            if (dataIndex < 0)
            {
                throw new ArgumentException("Data query expected to start with 'data/'");
            }

            if (queryParameters == null)
            {
                queryParameters = new Dictionary<string, string>();
            }

            string querystring = reststring.Substring(dataIndex);
            var path = UrnUtil.ExtractPathAndQueryParameters(querystring, queryParameters);

            this.ParserQuerystring(path);
            this.ParserQueryParameters(queryParameters);
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="RESTDataQueryCore" /> class.
        /// </summary>
        /// <param name="querystring">The querystring.</param>
        /// <param name="queryParameters">The query parameters.</param>
        /// <exception cref="SdmxSemmanticException">
        ///     Data query expected to contain Flow as the second argument
        ///     or
        ///     Data query expected unexpected 4th argument
        /// </exception>
        public RESTDataQueryCore(IList<string> querystring, IDictionary<string, string> queryParameters)
        {
            this._queryList = new List<ISet<string>>();
            this.ParserQuerystring(querystring);
            this.ParserQueryParameters(queryParameters);
        }

        /// <summary>
        ///     Gets the dimension to , or null if undefined
        /// </summary>
        public virtual string DimensionAtObservation
        {
            get
            {
                return this._dimensionAtObservation;
            }
        }

        /// <summary>
        ///     Gets the end date to  the data from, or null if undefined
        /// </summary>
        public virtual ISdmxDate EndPeriod
        {
            get
            {
                return this._endPeriod;
            }
        }

        /// <summary>
        ///     Gets the last 'n' observations, for each series key,  to return as a result of a data query
        /// </summary>
        public virtual int? FirstNObservations
        {
            get
            {
                return this._firstNObs;
            }
        }

        /// <summary>Gets a value indicating whether [include history].</summary>
        /// <value>
        ///   <c>true</c> if [include history]; otherwise, <c>false</c>.</value>
        public virtual bool IncludeHistory => this._includeHistory;

        /// <summary>
        ///     Gets the dataflow reference
        /// </summary>
        public virtual IStructureReference FlowRef
        {
            get
            {
                return this._flowRef;
            }
        }

        /// <summary>
        ///     Gets the first 'n' observations, for each series key, to return as a result of a data query.
        /// </summary>
        public virtual int? LastNObsertations
        {
            get
            {
                return this._lastNObs;
            }
        }

        /// <summary>
        ///     Gets the data provider reference, or null if ALL
        /// </summary>
        public virtual IStructureReference ProviderRef
        {
            get
            {
                return this._providerRef;
            }
        }

        /// <summary>
        ///     Gets the level of detail for the returned data, or null if undefined
        /// </summary>
        public virtual DataQueryDetail QueryDetail
        {
            get
            {
                return this._queryDetail;
            }
        }

        /// <summary>
        ///     Gets the list of dimension code id filters, in the same order as the dimensions are defined by the DataStructure
        /// </summary>
        public virtual IList<ISet<string>> QueryList
        {
            get
            {
                return this._queryList;
            }
        }

        /// <summary>
        ///     Gets a String representation of this query, in SDMX REST format starting from Data/.
        ///     <example>
        ///         Example Data/ACY,FLOW,1.0/M.Q+P....L/ALL?detail=seriesKeysOnly
        ///     </example>
        /// </summary>
        public virtual string RestQuery
        {
            get
            {
                return this.ToString();
            }
        }

        /// <summary>
        ///     Gets the start date to  the data from, or null if undefined
        /// </summary>
        public virtual ISdmxDate StartPeriod
        {
            get
            {
                return this._startPeriod;
            }
        }

        /// <summary>
        ///     Gets the updated after date to  the data from, or null if undefined
        /// </summary>
        public virtual ISdmxDate UpdatedAfter
        {
            get
            {
                return this._updatedAfter;
            }
        }

        /// <summary>
        ///  A collection of time filters
        /// </summary>
        public IList<ICommonTimePeriodFilter> TimeFilters => this._timeFilters;      

        /// <summary>
        ///     Sets the end period.
        /// </summary>
        /// <param name="endPeriod">The end period.</param>
        /// <exception cref="SdmxSemmanticException">Could not format 'endPeriod' value  + endPeriod +  as a date</exception>
        public void SetEndPeriod(string endPeriod)
        {
            try
            {
                if (this._reportingTimePeriod.CheckReportingPeriod(endPeriod, null))
                {
                    var date = this._reportingTimePeriod.ToGregorianPeriod(endPeriod, null);

                    this._endPeriod = new SdmxDateCore(date.PeriodStart, date.Frequency);
                }
                else
                {
                    this._endPeriod = new SdmxDateCore(endPeriod);
                }
            }
            catch (FormatException e)
            {
                throw new SdmxSemmanticException("Could not format 'endPeriod' value " + endPeriod + " as a date", e);
            }
        }

        /// <summary>
        ///     Sets the flow ref.
        /// </summary>
        /// <param name="flowRef">The flow ref.</param>
        /// <exception cref="SdmxSemmanticException">
        ///     Unexpected number of reference arguments (, separated) for reference:
        ///     expecting a maximum of three arguments (Agency Id, Id, and Version)
        /// </exception>
        /// <exception cref="ArgumentNullException"><paramref name="flowRef"/> is <see langword="null" />.</exception>
        public void SetFlowRef(string flowRef)
        {
            if (flowRef == null)
            {
                throw new ArgumentNullException("flowRef");
            }

            if (!flowRef.Equals(AllKeyword, StringComparison.OrdinalIgnoreCase))
            {
                this._flowRef = ParseFlowRef(flowRef);
            }
        }

        /// <summary>
        ///     Sets the start period.
        /// </summary>
        /// <param name="startPeriod">The start period.</param>
        /// <exception cref="SdmxSemmanticException">Could not format 'startPeriod' value  + startPeriod +  as a date</exception>
        public void SetStartPeriod(string startPeriod)
        {
            try
            {
                if (this._reportingTimePeriod.CheckReportingPeriod(startPeriod, null))
                {
                    var date = this._reportingTimePeriod.ToGregorianPeriod(startPeriod, null);

                    this._startPeriod = new SdmxDateCore(date.PeriodStart, date.Frequency);
                }
                else
                {
                    this._startPeriod = new SdmxDateCore(startPeriod);
                }
            }
            catch (FormatException e)
            {
                throw new SdmxSemmanticException(
                    "Could not format 'startPeriod' value " + startPeriod + " as a date", 
                    e);
            }
        }

        /// <summary>
        ///     Sets the updated after.
        /// </summary>
        /// <param name="updatedAfter">The updated after.</param>
        /// <exception cref="SdmxSemmanticException">Could not format 'updatedAfter' value  + updatedAfter +  as a date</exception>
        public void SetUpdatedAfter(string updatedAfter)
        {
            try
            {
                this._updatedAfter = new SdmxDateCore(updatedAfter);
            }
            catch (FormatException e)
            {
                throw new SdmxSemmanticException(
                    "Could not format 'updatedAfter' value " + updatedAfter + " as a date", 
                    e);
            }
        }

        /// <summary>
        ///     Returns a <see cref="System.String" /> that represents this instance.
        /// </summary>
        /// <returns>
        ///     A <see cref="System.String" /> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            var sb = new StringBuilder();

            sb.Append("data/");
            if (this._flowRef == null)
            {
                sb.Append("ALL");
            }
            else
            {
                IMaintainableRefObject flowRefMaint = this._flowRef.MaintainableReference;
                string flowAgency = flowRefMaint.AgencyId ?? "ALL";
                string flowId = flowRefMaint.MaintainableId ?? "ALL";
                string flowVersion = flowRefMaint.Version ?? "ALL";
                sb.Append(flowAgency + "," + flowId + "," + flowVersion);
            }

            sb.Append("/");
            string concat = string.Empty;
            if (!ObjectUtil.ValidCollection(this._queryList))
            {
                sb.Append("ALL");
            }
            else
            {
                foreach (ISet<string> currentQuery in this._queryList)
                {
                    sb.Append(concat);
                    concat = string.Empty;

                    foreach (string code in currentQuery)
                    {
                        sb.Append(concat);
                        sb.Append(code);
                        concat = "+";
                    }

                    concat = ".";
                }
            }

            sb.Append("/");
            if (this._providerRef == null)
            {
                sb.Append("ALL");
            }
            else
            {
                IMaintainableRefObject provRefMaint = this._providerRef.MaintainableReference;

                string provAgency = provRefMaint.AgencyId ?? "ALL";
                string provId = (this._providerRef.ChildReference == null) ? "ALL" : this._providerRef.ChildReference.Id;
                sb.Append(provAgency + "," + provId);
            }

            concat = "?";
            if (this._startPeriod != null)
            {
                sb.Append(concat + "startPeriod=" + this._startPeriod.DateInSdmxFormat);
                concat = "&";
            }

            if (this._endPeriod != null)
            {
                sb.Append(concat + "endPeriod=" + this._endPeriod.DateInSdmxFormat);
                concat = "&";
            }

            if (this._updatedAfter != null)
            {
                sb.Append(concat + "updatedAfter=" + this._updatedAfter.DateInSdmxFormat);
                concat = "&";
            }

            if (this._firstNObs != null)
            {
                sb.Append(concat + "firstNObservations=" + this._firstNObs);
                concat = "&";
            }

            if (this._lastNObs != null)
            {
                sb.Append(concat + "lastNObservations=" + this._lastNObs);
                concat = "&";
            }

            if (this._queryDetail != null)
            {
                sb.Append(concat + "detail=" + this._queryDetail.RestParam);
                concat = "&";
            }

            if (ObjectUtil.ValidString(this._dimensionAtObservation))
            {
                sb.Append(concat + "dimensionAtObservation=" + this._dimensionAtObservation);
            }

            return sb.ToString();
        }

        /// <summary>
        ///     Parses the flow ref.
        /// </summary>
        /// <param name="str">The STR.</param>
        /// <returns>
        ///     The <see cref="IStructureReference" />
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        ///     Unexpected number of reference arguments (, separated) for reference:
        ///     expecting a maximum of three arguments (Agency Id, Id, and Version)
        /// </exception>
        private IStructureReference ParseFlowRef(string str)
        {
            string[] split = str.Split(',');
            if (split.Length > 3)
            {
                throw new SdmxSemmanticException(
                    "Unexpected number of reference arguments (, separated) for reference: " + str
                    + " - expecting a maximum of three arguments (Agency Id, Id, and Version)");
            }

            if (split.Length > 2 && split[2].Equals(AllKeyword, StringComparison.OrdinalIgnoreCase))
            {
                split[2] = null;
            }

            if (split.Length > 1 && split[1].Equals(AllKeyword, StringComparison.OrdinalIgnoreCase))
            {
                split[1] = null;
            }

            if (split.Length > 0 && split[0].Equals(AllKeyword, StringComparison.OrdinalIgnoreCase))
            {
                split[0] = null;
            }

            if (split.Length == 3)
            {
                return new StructureReferenceImpl(
                    split[0], 
                    split[1], 
                    split[2], 
                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow));
            }

            if (split.Length == 2)
            {
                return new StructureReferenceImpl(
                    split[0], 
                    split[1], 
                    null, 
                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow));
            }

            return new StructureReferenceImpl(
                null, 
                split[0], 
                null, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow));
        }

        /// <summary>
        ///     Parses the provider ref.
        /// </summary>
        /// <param name="str">The STR.</param>
        /// <returns>
        ///     The <see cref="IStructureReference" />
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        ///     Unexpected number of data provider reference arguments (, separated) for reference:
        ///     expecting a maximum of two arguments (Agency Id, Id)
        /// </exception>
        private static IStructureReference ParseProviderRef(string str)
        {
            string[] split = str.Split(',');
            if (split.Length > 2)
            {
                throw new SdmxSemmanticException(
                    "Unexpected number of data provider reference arguments (, separated) for reference: " + str
                    + " - expecting a maximum of two arguments (Agency Id, Id)");
            }

            if (split.Length == 2)
            {
                return new StructureReferenceImpl(
                    split[0], 
                    DataProviderScheme.FixedId, 
                    DataProviderScheme.FixedVersion, 
                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataProvider), 
                    split[1]);
            }

            return new StructureReferenceImpl(
                null, 
                DataProviderScheme.FixedId, 
                DataProviderScheme.FixedVersion, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataProvider), 
                split[0]);
        }

        /// <summary>
        ///     Parsers the query parameters.
        /// </summary>
        /// <param name="paramsDict">The query parameters dictionary.</param>
        /// <exception cref="SdmxSemmanticException">
        ///     Unknown query parameter allowed parameters [startPeriod, endPeriod,
        ///     updatedAfter, firstNObservations, lastNObservations, dimensionAtObservation, detail]
        /// </exception>
        protected virtual void ParserQueryParameters(IEnumerable<KeyValuePair<string, string>> paramsDict)
        {
            if (paramsDict != null)
            {
                foreach (var keyValue in paramsDict)
                {
                    var key = keyValue.Key;
                    var value = keyValue.Value;
                    if (key.Equals("startPeriod", StringComparison.OrdinalIgnoreCase))
                    {
                        this.SetStartPeriod(value);
                    }
                    else if (key.Equals("endPeriod", StringComparison.OrdinalIgnoreCase))
                    {
                        this.SetEndPeriod(value);
                    }
                    else if (key.Equals("updatedAfter", StringComparison.OrdinalIgnoreCase))
                    {
                        this.SetUpdatedAfter(value);
                    }
                    else if (key.Equals("firstNObservations", StringComparison.OrdinalIgnoreCase))
                    {
                        this.SetFirstXObs(value);
                    }
                    else if (key.Equals("lastNObservations", StringComparison.OrdinalIgnoreCase))
                    {
                        this.SetLastXObs(value);
                    }
                    else if (key.Equals("dimensionAtObservation", StringComparison.OrdinalIgnoreCase))
                    {
                        this.SetDimensionAtObservation(value);
                    }
                    else if (key.Equals("detail", StringComparison.OrdinalIgnoreCase))
                    {
                        this.SetDetail(value);
                    }
                    else if (key.Equals("includeHistory", StringComparison.OrdinalIgnoreCase))
                    {
                        this.SetIncludeHistory(value);
                    }
                    else if (key.Equals("asOf", StringComparison.OrdinalIgnoreCase))
                    {
                        this.SetAsOfDate(value);
                    }
                    else if (_cParamRegex.IsMatch(key))
                    {
                        string component = _cParamRegex.Match(key).Value;
                        this.SetComponentValue(component, value);
                    }
                    else if (key.Equals("limit", StringComparison.OrdinalIgnoreCase))
                    {
                        //Needs implementation
                        //https://citnet.tech.ec.europa.eu/CITnet/jira/browse/SDMXRI-2569
                    }
                    else if (key.Equals("offset", StringComparison.OrdinalIgnoreCase))
                    {
                        //Needs implementation
                        //https://citnet.tech.ec.europa.eu/CITnet/jira/browse/SDMXRI-2569
                    }
                    else
                    {
                        throw new SdmxSemmanticException(
                            "Unknown query parameter  '" + key
                            + "' allowed parameters [startPeriod, endPeriod, updatedAfter, firstNObservations, lastNObservations, dimensionAtObservation, detail, includeHistory, asOf]");
                    }
                }

                this.ValidateAsOfAndUpdatedAfter();
            }
        }

        /// <summary>
        /// Validates that if asOf is set, then updatedAfter MUST be older than asOf.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws with status code 422 when updatedAfter is more recent than asOf</exception>
        protected void ValidateAsOfAndUpdatedAfter()
        {
            if (this.AsOfDate != null && this._updatedAfter != null)
            {
                if (this._updatedAfter.IsLater(this.AsOfDate))
                {
                    throw new SdmxSemmanticException(
                        "Invalid query parameters: updatedAfter cannot be more recent than asOf", null);
                }
            }
        }

        private void SetComponentValue(string component, string value)
        {          
            bool isTimeRange = component.Equals(TIME_RANGE_ATTRIBUTE, StringComparison.OrdinalIgnoreCase);
         
            // do special cases
            if (isTimeRange)
            {             
                _timeFilters = new ComponentFilterParserUtils().ParseTime(value);
            }
        }

        /// <summary>
        ///     Sets the include history 
        /// </summary>
        /// <param name="value">a boolean string value</param>
        /// <exception cref="SdmxSemmanticException">Query parameter 'firstNObservations' expects a boolean string, was given:  + value</exception>
        protected void SetIncludeHistory(string value)
        {
            if (bool.TryParse(value,out bool includeHistory))
            {
                this._includeHistory = includeHistory;
            }
            else
            {
                throw new SdmxSemmanticException(
                    "Query parameter 'includeHistory' expects a boolean string, was given: " + value,
                    null);
            }
        }

        /// <summary>
        ///     Sets the dimension at observation
        /// </summary>
        /// <param name="value">The value</param>
        protected void SetDimensionAtObservation(string value)
        {
            this._dimensionAtObservation = value;
        }

        /// <summary>
        ///     Parsers the query string.
        /// </summary>
        /// <param name="querystring">The query string.</param>
        /// <exception cref="SdmxSemmanticException">
        ///     Data query expected to contain Flow as the second argument
        ///     or
        ///     Data query expected unexpected 4th argument
        /// </exception>
        protected virtual void ParserQuerystring(IList<string> querystring)
        {
            if (querystring.Count < 2)
            {
                throw new SdmxSemmanticException("Data query expected to contain Flow as the second argument");
            }

            this.SetFlowRef(querystring[1]);

            if (querystring.Count < 3)
            {
                this.SetKey(AllKeyword);
            }
            else
            {
                this.SetKey(querystring[2]);
            }

            if (querystring.Count > 3)
            {
                this.SetProvider(querystring[3]);
            }

            if (querystring.Count > 4 && !string.IsNullOrWhiteSpace(querystring[4]))
            {
                throw new SdmxSemmanticException("Data query expected unexpected 4th argument");
            }
        }

        /// <summary>
        ///     Sets the detail.
        /// </summary>
        /// <param name="detail">The detail.</param>
        protected void SetDetail(string detail)
        {
            if (detail != null)
            {
                this._queryDetail = DataQueryDetail.ParseString(detail);
            }
        }

        /// <summary>
        ///     Sets the first x obs.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <exception cref="SdmxSemmanticException">Query parameter 'firstNObservations' expects an Integer, was given:  + value</exception>
        protected void SetFirstXObs(string value)
        {
            try
            {
                this._firstNObs = int.Parse(value, CultureInfo.InvariantCulture);
            }
            catch (FormatException e)
            {
                throw new SdmxSemmanticException(
                    "Query parameter 'firstNObservations' expects an Integer, was given: " + value, 
                    e);
            }
        }

        /// <summary>
        ///     Sets the key.
        /// </summary>
        /// <param name="value">The value.</param>
        protected virtual void SetKey(string value)
        {
            if (!value.Equals(AllKeyword, StringComparison.OrdinalIgnoreCase))
            {
                // NOTE in .NET Split does not accept regex like in Java.
                string[] split = value.Split('.');

                foreach (string currentKey in split)
                {
                    ISet<string> selectionsList = new HashSet<string>();
                    this._queryList.Add(selectionsList);

                    // NOTE in .NET Split does not accept regex like in Java.
                    foreach (string currentSelection in currentKey.Split('+'))
                    {
                        if (ObjectUtil.ValidString(currentSelection))
                        {
                            selectionsList.Add(currentSelection);
                        }
                    }
                }
            }
        }

        /// <summary>
        ///     Sets the last x obs.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <exception cref="SdmxSemmanticException">Query parameter 'lastNObservations' expects an Integer, was given:  + value</exception>
        protected void SetLastXObs(string value)
        {
            try
            {
                this._lastNObs = int.Parse(value, CultureInfo.InvariantCulture);
            }
            catch (FormatException e)
            {
                throw new SdmxSemmanticException(
                    "Query parameter 'lastNObservations' expects an Integer, was given: " + value, 
                    e);
            }
        }

        /// <summary>
        ///     Sets the provider.
        /// </summary>
        /// <param name="value">The value.</param>
        private void SetProvider(string value)
        {
            if (!value.Equals(AllKeyword, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(value))
            {
                this._providerRef = ParseProviderRef(value);
            }
        }

        /// <summary>
        ///     Gets the as of Date, or null if undefined
        /// </summary>
        public virtual ISdmxDate AsOfDate { get; private set; }

        /// <summary>
        /// Sets the asOf date.
        /// </summary>
        /// <param name="asOfDate">The asOf date.</param>
        /// <exception cref="SdmxSemmanticException">Could not format 'asOfDate' value  + asOfDate +  as a date</exception>
        public void SetAsOfDate(string asOfDate)
        {
            try
            {
                this.AsOfDate = new SdmxDateCore(asOfDate);
            }
            catch (FormatException e)
            {
                throw new SdmxSemmanticException("Could not format 'asOfDate' value " + asOfDate + " as a date", e);
            }
        }

    }
}