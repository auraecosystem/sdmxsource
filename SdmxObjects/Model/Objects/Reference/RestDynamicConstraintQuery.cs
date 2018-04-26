// -----------------------------------------------------------------------
// <copyright file="RestDynamicConstraintQuery.cs" company="EUROSTAT">
//   Date Created : 2018-4-26
//   Copyright (c) 2018 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjectsTests.
//     SdmxObjectsTests is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjectsTests is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjectsTests.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Util;

    public class RestDynamicConstraintQuery : IRestDynamicConstraintQuery
    {
        
        /// <summary>
        /// The data query
        /// </summary>
        private readonly IRestDataQuery _dataQuery;

        /// <summary>
        /// THIS WILL MOST PROBABLY CHANGE. 
        /// </summary>
        private const string ResourceName = "dynamiconstraints";

        private const string ReferencesQueryParameter = "references";

        private static readonly int _length = ResourceName.Length;


        public RestDynamicConstraintQuery(string reststring, IDictionary<string, string> queryParameter)
        {
            if (reststring == null)
            {
                throw new System.ArgumentNullException("reststring");
            }

            if (!reststring.StartsWith(ResourceName, StringComparison.Ordinal))
            {
                throw new SdmxSemmanticException("available data query must start with either available/data/ or available/count/");
            }

            if (queryParameter != null)
            {
                string referenceValue;
                if (queryParameter.TryGetValue(ReferencesQueryParameter, out referenceValue))
                {
                    queryParameter.Remove(ReferencesQueryParameter);
                }

                
            }

            int start = _length + 1;
            int dataIndex = reststring.IndexOf('/', start);
            var fakeRestDataQuery = string.Format(CultureInfo.InvariantCulture, "data{0}", reststring.Substring(dataIndex));
            _dataQuery = new RESTDataQueryCore(fakeRestDataQuery, queryParameter);
            if (_dataQuery.FlowRef == null)
            {
                throw new SdmxSemmanticException("At least the Dataflow id must be specified");
            }

            
        
        }

        public ISdmxDate EndPeriod
        {
            get
            {
                return this._dataQuery.EndPeriod;
            }
        }

        public IStructureReference FlowRef
        {
            get
            {
                return this._dataQuery.FlowRef;
            }
        }

        public IStructureReference ProviderRef
        {
            get
            {
                return this._dataQuery.ProviderRef;
            }
        }

        public IList<ISet<string>> QueryList
        {
            get
            {
                return this._dataQuery.QueryList;
            }
        }

        public string RestQuery
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public ISdmxDate StartPeriod
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public ISdmxDate UpdatedAfter
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public SdmxStructureType SpecificStructureReference
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public IList<string> ComponentIds
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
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
            sb.Append(ResourceName);
            sb.Append('/');


            IMaintainableRefObject flowRefMaint = this.FlowRef.MaintainableReference;
            string flowAgency = flowRefMaint.AgencyId ?? "ALL";
            string flowId = flowRefMaint.MaintainableId ?? "ALL";
            string flowVersion = flowRefMaint.Version ?? "ALL";
            sb.Append(flowAgency + "," + flowId + "," + flowVersion);

            sb.Append("/");
            string concat = string.Empty;
            if (!ObjectUtil.ValidCollection(this.QueryList))
            {
                sb.Append("ALL");
            }
            else
            {
                foreach (ISet<string> currentQuery in this.QueryList)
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
            if (this._dataQuery.ProviderRef == null)
            {
                sb.Append("ALL");
            }
            else
            {
                IMaintainableRefObject provRefMaint = this._dataQuery.ProviderRef.MaintainableReference;

                string provAgency = provRefMaint.AgencyId ?? "ALL";
                string provId = (this._dataQuery.ProviderRef.ChildReference == null) ? "ALL" : this._dataQuery.ProviderRef.ChildReference.Id;
                sb.Append(provAgency + "," + provId);
            }


            if (!ObjectUtil.ValidCollection(this.ComponentIds))
            {
                sb.Append("ALL");
            }
            else
            {
                sb.Append(string.Join("+", this.ComponentIds));
            }

            concat = "?";
            if (this.StartPeriod != null)
            {
                sb.Append(concat + "startPeriod=" + this.StartPeriod.DateInSdmxFormat);
                concat = "&";
            }

            if (this.EndPeriod != null)
            {
                sb.Append(concat + "endPeriod=" + this.EndPeriod.DateInSdmxFormat);
                concat = "&";
            }

            if (this.UpdatedAfter != null)
            {
                sb.Append(concat + "updatedAfter=" + this.UpdatedAfter.DateInSdmxFormat);
                concat = "&";
            }

            if (this.SpecificStructureReference != null)
            {
                // TODO any
                sb.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}={2}", concat, ReferencesQueryParameter, this.SpecificStructureReference.UrnClass);
                concat = "&";
            }

            return sb.ToString();
        }
    }
}