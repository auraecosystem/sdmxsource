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

    using Org.SdmxSource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    

    /// <summary>
    ///   The rest structure query.
    /// </summary>
    [Serializable]
    public class RestStructureQuery : IRestStructureQuery
    {
        #region Fields

        /// <summary>
        ///   The structure reference.
        /// </summary>
        private IStructureReference structureReference;

        private readonly IStructureQueryMetadata structureQueryMetadata;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RestStructureQuery"/> class. 
        ///   Creation of a ObjectStructure Query for structures that match the geivn reference
        /// </summary>
        /// <param name="structureReference">
        /// The structure Reference. 
        /// </param>
        public RestStructureQuery(IStructureReference structureReference)
        {
            this.structureReference = structureReference;
            this.structureQueryMetadata = new StructureQueryMetadataCore(StructureQueryDetail.Null, null, null, true);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RestStructureQuery"/> class.
        /// </summary>
        /// <param name="structureQueryDetail">
        /// The structure query detail 0. 
        /// </param>
        /// <param name="structureReferenceDetail">
        /// The structure reference detail 1. 
        /// </param>
        /// <param name="specificStructureReference">
        /// The specific structure reference 2. 
        /// </param>
        /// <param name="structureReference">
        /// The structure reference 3. 
        /// </param>
        /// <param name="returnLatest">
        /// The return latest 4. 
        /// </param>
        public RestStructureQuery(
            StructureQueryDetail structureQueryDetail, 
            StructureReferenceDetail structureReferenceDetail, 
            SdmxStructureType specificStructureReference, 
            IStructureReference structureReference, 
            bool returnLatest)
        {
            this.structureQueryMetadata = new StructureQueryMetadataCore(structureQueryDetail, structureReferenceDetail, specificStructureReference, returnLatest);
            this.structureReference = structureReference;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RestStructureQuery"/> class.
        /// </summary>
        /// <param name="queryString">
        /// The query string. 
        /// </param>
        /// <param name="queryParameters">
        /// The query parameters. 
        /// </param>
        public RestStructureQuery(string[] queryString, IDictionary<string, string> queryParameters)
        {
            this.ParserQueryString(queryString);
            this.structureQueryMetadata = new StructureQueryMetadataCore(queryString, queryParameters);
        }

        #endregion

        #region Public Properties

       
        public IStructureQueryMetadata StructureQueryMetadata { 
            get
            {
                return this.structureQueryMetadata;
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

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///   The to string.
        /// </summary>
        /// <returns> The <see cref="string" /> . </returns>
        public override string ToString()
        {
            return "ref: " + this.structureReference + "-detail:" + this.structureQueryMetadata.StructureQueryDetail + "-references:"
                   + this.structureReference + "-specific" + this.structureQueryMetadata.SpecificStructureReference + "latest"
                   + this.structureQueryMetadata.IsReturnLatest;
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
                return null;
            }

            return query;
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
                throw new SdmxSemmanticException("CategorisationStructure Query Expecting at least 1 parameter (structure type)");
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
           
            this.structureReference = new StructureReferenceImpl(agencyId, id, version, structureType);
        }

        #endregion
    }
}