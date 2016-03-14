// -----------------------------------------------------------------------
// <copyright file="StructureQueryMetadataCore.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    #endregion

    /// <summary>
    /// StructureQueryMetadataCore class
    /// </summary>
    public class StructureQueryMetadataCore : IStructureQueryMetadata
    {
        /// <summary>
        /// The is return latest
        /// </summary>
        private bool isReturnLatest;

        /// <summary>
        /// The specific structure reference
        /// </summary>
        private SdmxStructureType specificStructureReference;

        /// <summary>
        /// The structure query detail
        /// </summary>
        private StructureQueryDetail structureQueryDetail =
            StructureQueryDetail.GetFromEnum(StructureQueryDetailEnumType.Full);

        /// <summary>
        /// The structure reference detail
        /// </summary>
        private StructureReferenceDetail structureReferenceDetail =
            StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.None);

        /// <summary>
        /// Initializes a new instance of the <see cref="StructureQueryMetadataCore"/> class.
        /// </summary>
        /// <param name="structureQueryDetail">The structure query detail.</param>
        /// <param name="structureReferenceDetail">The structure reference detail.</param>
        /// <param name="specificStructureReference">The specific structure reference.</param>
        /// <param name="isReturnLatest">if set to <c>true</c> [is return latest].</param>
        /// <exception cref="SdmxSemmanticException">
        /// SpecificStructureReference is null and specific reference detail was requested
        /// or
        /// SpecificStructureReference is not maintainable
        /// </exception>
        public StructureQueryMetadataCore(
            StructureQueryDetail structureQueryDetail, 
            StructureReferenceDetail structureReferenceDetail, 
            SdmxStructureType specificStructureReference, 
            bool isReturnLatest)
        {
            if (structureReferenceDetail
                == StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.Specific)
                && specificStructureReference == null)
            {
                throw new SdmxSemmanticException(
                    "SpecificStructureReference is null and specific reference detail was requested");
            }

            if (specificStructureReference != null && !specificStructureReference.IsMaintainable)
            {
                throw new SdmxSemmanticException("SpecificStructureReference is not maintainable");
            }

            if (structureQueryDetail != StructureQueryDetail.GetFromEnum(StructureQueryDetailEnumType.Null))
            {
                this.structureQueryDetail = structureQueryDetail;
            }

            if (structureReferenceDetail != null)
            {
                this.structureReferenceDetail = structureReferenceDetail;
            }

            if (specificStructureReference != null)
            {
                this.specificStructureReference = specificStructureReference;
            }

            this.isReturnLatest = isReturnLatest;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StructureQueryMetadataCore"/> class.
        /// </summary>
        /// <param name="querystring">The querystring.</param>
        /// <param name="queryParameters">The query parameters.</param>
        public StructureQueryMetadataCore(string[] querystring, IDictionary<string, string> queryParameters)
        {
            this.ParserQuerystring(querystring);
            this.ParserQueryParameters(queryParameters);
        }

        /// <summary>
        /// Gets a value indicating whether this is a query for all of the latest versions of the given artefacts
        /// </summary>
        public bool IsReturnLatest
        {
            get
            {
                return this.isReturnLatest;
            }
        }

        /// <summary>
        /// Gets the specific structure reference if STRUCTURE_REFERENCE_DETAIL == SPECIFIC, otherwise null
        /// </summary>
        public SdmxStructureType SpecificStructureReference
        {
            get
            {
                return this.specificStructureReference;
            }
        }

        /// <summary>
        /// Gets the query detail for this structure query, can not be null
        /// </summary>
        public StructureQueryDetail StructureQueryDetail
        {
            get
            {
                return this.structureQueryDetail;
            }
        }

        /// <summary>
        /// Gets the reference detail for this structure query, can not be null
        /// </summary>
        public StructureReferenceDetail StructureReferenceDetail
        {
            get
            {
                return this.structureReferenceDetail;
            }
        }

        /// <summary>
        /// Parsers the query parameters.
        /// </summary>
        /// <param name="queryParameters">The query parameters.</param>
        /// <exception cref="SdmxSemmanticException">
        /// unable to parse value for key  + key
        /// or
        /// unable to parse value for key  + key
        /// or
        /// Unknown query parameter :  + key
        /// </exception>
        private void ParserQueryParameters(IDictionary<string, string> queryParameters)
        {
            if (queryParameters != null)
            {
                foreach (string key in queryParameters.Keys)
                {
                    string value = queryParameters[key];
                    if (key.Equals("detail", StringComparison.OrdinalIgnoreCase))
                    {
                        var structureQueryDetailEnum = StructureQueryDetailEnumType.Full;
                        if (!Enum.TryParse(value, true, out structureQueryDetailEnum))
                        {
                            this.structureQueryDetail = StructureQueryDetail.GetFromEnum(structureQueryDetailEnum);
                            throw new SdmxSemmanticException("unable to parse value for key " + key);
                        }

                        this.structureQueryDetail = StructureQueryDetail.GetFromEnum(structureQueryDetailEnum);
                    }
                    else if (key.Equals("references", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            this.structureReferenceDetail = StructureReferenceDetail.ParseString(value);

                            if (this.structureReferenceDetail.EnumType == StructureReferenceDetailEnumType.Specific)
                            {
                                this.specificStructureReference = SdmxStructureType.ParseClass(value);
                            }
                        }
                        catch (SdmxSemmanticException e)
                        {
                            throw new SdmxSemmanticException("unable to parse value for key " + key, e);
                        }
                    }
                    else
                    {
                        throw new SdmxSemmanticException("Unknown query parameter : " + key);
                    }
                }
            }
        }

        /// <summary>
        /// Parsers the querystring.
        /// </summary>
        /// <param name="querystring">The querystring.</param>
        private void ParserQuerystring(string[] querystring)
        {
            if (querystring.Length >= 4)
            {
                if ("latest".Equals(querystring[3], StringComparison.OrdinalIgnoreCase))
                {
                    this.isReturnLatest = true;
                }
            }
            else
            {
                this.isReturnLatest = true;
            }
        }
    }
}