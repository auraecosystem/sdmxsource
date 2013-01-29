// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RESTStructureQuery.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The rest structure query.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///   The rest structure query.
    /// </summary>
    [Serializable]
    public class RESTStructureQuery : IStructureQuery
    {
        #region Fields

        /// <summary>
        ///   The return latest.
        /// </summary>
        private bool returnLatest;

        /// <summary>
        ///   The specific structure reference.
        /// </summary>
        private SdmxStructureType specificStructureReference;

        /// <summary>
        ///   The structure query detail.
        /// </summary>
        private StructureQueryDetail structureQueryDetail;

        /// <summary>
        ///   The structure reference.
        /// </summary>
        private IStructureReference structureReference;

        /// <summary>
        ///   The structure reference detail.
        /// </summary>
        private StructureReferenceDetail structureReferenceDetail;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RESTStructureQuery"/> class. 
        ///   Creation of a ObjectStructure Query for structures that match the geivn reference
        /// </summary>
        /// <param name="structureReference0">
        /// The structure Reference 0. 
        /// </param>
        public RESTStructureQuery(IStructureReference structureReference0)
        {
            this.structureQueryDetail = StructureQueryDetail.Full;
            this.structureReferenceDetail = StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.None);
            this.structureReference = structureReference0;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RESTStructureQuery"/> class.
        /// </summary>
        /// <param name="structureQueryDetail0">
        /// The structure query detail 0. 
        /// </param>
        /// <param name="structureReferenceDetail1">
        /// The structure reference detail 1. 
        /// </param>
        /// <param name="specificStructureReference2">
        /// The specific structure reference 2. 
        /// </param>
        /// <param name="structureReference3">
        /// The structure reference 3. 
        /// </param>
        /// <param name="returnLatest4">
        /// The return latest 4. 
        /// </param>
        public RESTStructureQuery(
            StructureQueryDetail structureQueryDetail0, 
            StructureReferenceDetail structureReferenceDetail1, 
            SdmxStructureType specificStructureReference2, 
            IStructureReference structureReference3, 
            bool returnLatest4)
        {
            this.structureQueryDetail = StructureQueryDetail.Full;
            this.structureReferenceDetail = StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.None);
            this.structureQueryDetail = structureQueryDetail0;
            this.structureReferenceDetail = structureReferenceDetail1;
            this.specificStructureReference = specificStructureReference2;
            this.structureReference = structureReference3;
            this.returnLatest = returnLatest4;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RESTStructureQuery"/> class.
        /// </summary>
        /// <param name="queryString">
        /// The query string. 
        /// </param>
        /// <param name="queryParameters">
        /// The query parameters. 
        /// </param>
        public RESTStructureQuery(string[] queryString, IDictionary<string, string> queryParameters)
        {
            this.structureQueryDetail = StructureQueryDetail.Full;
            this.structureReferenceDetail = StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.None);
            this.ParserQueryString(queryString);
            this.ParserQueryParameters(queryParameters);
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets a value indicating whether return latest.
        /// </summary>
        public virtual bool ReturnLatest
        {
            get
            {
                return this.returnLatest;
            }
        }

        /// <summary>
        ///   Gets the specific structure reference.
        /// </summary>
        public virtual SdmxStructureType SpecificStructureReference
        {
            get
            {
                return this.specificStructureReference;
            }
        }

        /// <summary>
        ///   Gets the structure query detail.
        /// </summary>
        public virtual StructureQueryDetail StructureQueryDetail
        {
            get
            {
                return this.structureQueryDetail;
            }
        }

        /// <summary>
        ///   Gets the structure reference.
        /// </summary>
        public virtual IStructureReference StructureReference
        {
            get
            {
                return this.structureReference;
            }
        }

        /// <summary>
        ///   Gets the structure reference detail.
        /// </summary>
        public virtual StructureReferenceDetail StructureReferenceDetail
        {
            get
            {
                return this.structureReferenceDetail;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///   The to string.
        /// </summary>
        /// <returns> The <see cref="string" /> . </returns>
        public override string ToString()
        {
            return "ref: " + this.structureReference + "-detail:" + this.structureQueryDetail + "-references:"
                   + this.structureReference + "-specific" + this.specificStructureReference + "latest"
                   + this.returnLatest;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The get structure type.
        /// </summary>
        /// <param name="str">
        /// The str. 
        /// </param>
        /// <returns>
        /// The <see cref="SdmxStructureType"/> . 
        /// </returns>
        private static SdmxStructureType GetStructureType(string str)
        {
            if (str.Equals("structure", StringComparison.InvariantCultureIgnoreCase))
            {
                return SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any);
            }

            if (str.Equals("organisationscheme", StringComparison.InvariantCultureIgnoreCase))
            {
                return SdmxStructureType.GetFromEnum(SdmxStructureEnumType.OrganisationScheme);
            }
            return SdmxStructureType.ParseClass(str);
        }

        /// <summary>
        /// The parse query string.
        /// </summary>
        /// <param name="query">
        /// The query. 
        /// </param>
        /// <returns>
        /// The <see cref="string"/> . 
        /// </returns>
        private string ParseQueryString(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return null;
            }

            if (query.Equals("ALL", StringComparison.InvariantCultureIgnoreCase))
            {
                return null;
            }

            if (query.Equals("LATEST", StringComparison.InvariantCultureIgnoreCase))
            {
                this.returnLatest = true;
                return null;
            }

            return query;
        }

        /// <summary>
        /// The parser query parameters.
        /// </summary>
        /// <param name="parameters">
        /// The parameters. 
        /// </param>
        /// <exception cref="ValidationException">
        /// Throws Validate exception.
        /// </exception>
        private void ParserQueryParameters(IEnumerable<KeyValuePair<string, string>> parameters)
        {
            if (parameters == null)
            {
                return;
            }

            foreach (KeyValuePair<string, string> keyValuePair in parameters)
            {
                string valueren = keyValuePair.Value;
                if (keyValuePair.Key.Equals("detail", StringComparison.OrdinalIgnoreCase))
                {
                    if (!Enum.TryParse(valueren, out this.structureQueryDetail))
                    {
                        throw new ValidationException("unable to parse value for key " + keyValuePair);
                    }
                }
                else if (keyValuePair.Key.Equals("references", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        this.structureReferenceDetail = StructureReferenceDetail.ParseString(valueren);
                        if (this.structureReferenceDetail
                            == StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.Specific))
                        {
                            this.specificStructureReference = SdmxStructureType.ParseClass(valueren);
                        }
                    }
                    catch (ValidationException e0)
                    {
                        throw new ValidationException(e0, "unable to parse value for key " + keyValuePair);
                    }
                }
                else
                {
                    throw new ValidationException("Unknown query parameter : " + keyValuePair);
                }
            }
        }

        /// <summary>
        /// The parser query string.
        /// </summary>
        /// <param name="queryString">
        /// The query string. 
        /// </param>
        /// <exception cref="ValidationException">
        /// Throws Validate exception.
        /// </exception>
        private void ParserQueryString(string[] queryString)
        {
            if (queryString.Length < 1)
            {
                throw new ValidationException("CategorisationStructure Query Expecting at least 1 parameter (structure type)");
            }

            SdmxStructureType structureType = GetStructureType(queryString[0]);
            string agencyId = null;
            string id = null;
            string version = null;
            if (queryString.Length >= 2)
            {
                agencyId = this.ParseQueryString(queryString[1]);
            }

            if (queryString.Length >= 3)
            {
                id = this.ParseQueryString(queryString[2]);
            }

            if (queryString.Length >= 4)
            {
                version = this.ParseQueryString(queryString[3]);
            }
            else
            {
                this.returnLatest = true;
            }

            this.structureReference = new StructureReferenceImpl(agencyId, id, version, structureType);
        }

        #endregion
    }
}