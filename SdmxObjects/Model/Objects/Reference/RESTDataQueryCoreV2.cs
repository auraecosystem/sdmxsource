// -----------------------------------------------------------------------
// <copyright file="RESTDataQueryCoreV2.cs" company="EUROSTAT">
//   Date Created : 2021-08-11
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
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    #endregion

    /// <summary>
    /// The rest data query for SDMX REST 2.0
    /// </summary>
    public class RESTDataQueryCoreV2 : RESTDataQueryCore
    {
        private readonly IList<IStructureReference> _structureReferences = new List<IStructureReference>();

        private readonly string[] _versionWildcards = new string[] { "*", "~", "+" };
        
        private const string TIME_RANGE_ATTRIBUTE = "TIME_PERIOD";

        /// <inheritdoc />
        protected override string AllKeyword => "*";

        private readonly Regex cParamRegex = new Regex(@"(?<=c\[)\w+(?=\])");

        private readonly IRestComponentFilterParser _componentFilterParser = new RESTComponentFilterParserV2();

        /// <summary>
        /// Get the context of the query. Possible values: *, datastructure, dataflow, provisionagreement
        /// </summary>
        private SdmxStructureType _contextHolder;

        /// <inheritdoc />
        public RESTDataQueryCoreV2(IList<string> querystring, IDictionary<string, string> queryParameters) 
            : base(querystring, queryParameters)
        {
            queryMetadataHolder = new DataQueryMetadataCore(querystring.ToArray());
        }

        /// <summary>
        /// Gets the structure references.
        /// </summary>
        protected override IList<IStructureReference> StructureReferences
        {
            get
            {
                return this._structureReferences;
            }
        }

        /// <summary>
        /// Get the context of the query. Possible values: *, datastructure, dataflow, provisionagreement
        /// </summary>
        public SdmxStructureType Context
        {
            get
            {
                return _contextHolder ?? StructureReferences.FirstOrDefault()?.MaintainableStructureEnumType;
            }
        }

        /// <summary>
        /// Format the query arguments.
        /// </summary>
        /// <param name="query">The query.</param>
        private void FormatQuery(IList<string> query)
        {
            for (int i = 0; i < query.Count; i++)
            {
                var param = query[i];
                if (!ObjectUtil.ValidString(param))
                {
                    query[i] = null;
                }
            }
        }

        /// <inheritdoc />
        protected override void ParserQuerystring(IList<string> querystring)
        {
            if (querystring.Count < 2)
            {
                throw new SdmxSemmanticException("Data query expected to contain Flow as the second argument");
            }

            this.FormatQuery(querystring);

            _contextHolder = GetStructureType(querystring[1]);

            string[] agencyIds = null;
            string[] resourceIds = null;
            string[] versions = null;
            if (querystring.Count > 2)
            {
                agencyIds = querystring[2].Split(',');
            }

            if (querystring.Count > 3)
            {
                resourceIds = querystring[3].Split(',');
            }

            if (querystring.Count > 4)
            {
                versions = querystring[4].Split(',');
            }

            foreach (string agencyId in agencyIds)
            {
                foreach (string id in resourceIds)
                {
                    foreach (string version in versions)
                    {
                        string versionVal = version;
                        if (this._versionWildcards.Contains(version))
                        {
                            versionVal = "*";
                        }
                        this._structureReferences.Add(new StructureReferenceImpl(agencyId, id, versionVal, _contextHolder));
                    }
                }
            }

            if (querystring.Count > 5)
            {
                this.SetKey(querystring[5]);
            }
            else
            {
                this.SetKey(All);
            }
        }

        /// <inheritdoc />
        protected override void ParserQueryParameters(IEnumerable<KeyValuePair<string, string>> paramsDict)
        {
            if (paramsDict != null)
            {
                foreach (var keyValue in paramsDict)
                {
                    var key = keyValue.Key;
                    var value = keyValue.Value;

                    if (key.Equals("updatedAfter", StringComparison.OrdinalIgnoreCase))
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

                    else if (cParamRegex.IsMatch(key))
                    {
                        string component = cParamRegex.Match(key).Value;
                        this.SetComponentValue(component, value);
                    }

                    else
                    {
                        throw new SdmxSemmanticException(
                            "Unknown query parameter  '" + key
                            + "' allowed parameters [updatedAfter, firstNObservations, lastNObservations, dimensionAtObservation, detail]");
                    }
                }
            }
        }

        private void SetComponentValue(string component, string value)
        {
            if (ComponentFiltersHolder.Any(f => f.ComponentName.Equals(component)))
            {
                throw new SdmxSemmanticException(
                    $"Duplicate component found: '{component}'. Parameter 'c' can only be used once per component.");
            }

            bool isTimeRange = component.Equals(TIME_RANGE_ATTRIBUTE, StringComparison.OrdinalIgnoreCase);

            ComponentFilter filter = _componentFilterParser.Parse(component, value, isTimeRange);
            ComponentFiltersHolder.Add(filter);

            // do special cases
            if (isTimeRange)
            {
                var values = filter.GetTimeRangeValues();
                this.SetStartPeriod(values[0]);
                if (values.Count > 1)
                {
                    this.SetEndPeriod(values[1]);
                }
            }
        }

        /// <summary>
        /// Get the context type.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>the SDMX structure type</returns>
        protected SdmxStructureType GetStructureType(string context)
        {
            if (string.IsNullOrWhiteSpace(context))
            {
                return null;
            }

            if (context.Equals(AllKeyword, StringComparison.OrdinalIgnoreCase))
            {
                return SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any);
            }

            var result = SdmxStructureType.ParseClass(context);

            switch (result.ToEnumType())
            {
                case SdmxStructureEnumType.Dsd:
                case SdmxStructureEnumType.Dataflow:
                case SdmxStructureEnumType.ProvisionAgreement:
                    return result;
                default:
                    throw new SdmxSemmanticException(
                        $"Context value '{context}' is not valid. Availability query expects context to be one of: *, datastructure, dataflow, provisionagreement");
            }
        }
    }
}