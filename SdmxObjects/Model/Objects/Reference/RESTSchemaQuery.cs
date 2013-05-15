// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RESTSchemaQuery.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The rest schema query.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///   The rest schema query.
    /// </summary>
    [Serializable]
    public class RESTSchemaQuery
    {
        #region Fields

        /// <summary>
        ///   The agency id.
        /// </summary>
        private string agencyId;

        /// <summary>
        ///   The context.
        /// </summary>
        private string context;

        /// <summary>
        ///   The dim at obs.
        /// </summary>
        private string dimAtObs;

        /// <summary>
        ///   The explicit measure.
        /// </summary>
        private bool explicitMeasure;

        /// <summary>
        ///   The id.
        /// </summary>
        private string id;

        /// <summary>
        ///   The reference.
        /// </summary>
        private IStructureReference reference;

        /// <summary>
        ///   The version.
        /// </summary>
        private string version;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RESTSchemaQuery"/> class. 
        ///   Constructs a data query from a full or partial REST Uri.
        ///   The Uri must start before the Schema segment and be complete, example input:
        ///   /schema/provision/IMF/PGI/1.0?dimensionAtObservation=freq
        /// </summary>
        /// <param name="restString">REst Uri
        /// </param>
        public RESTSchemaQuery(string restString)
        {
            // Construct a string[] for the queryString
            string queryString = restString.Substring(restString.IndexOf("schema/", StringComparison.OrdinalIgnoreCase));
            string[] queryStringArr = Regex.Split(queryString, "/");

            // Construct a Map of parameters
            IDictionary<string, string> queryParameters = new Dictionary<string, string>();
            if (queryString.IndexOf("?") > 0)
            {
                string paras = queryString.Substring(queryString.IndexOf("?", StringComparison.OrdinalIgnoreCase) + 1);
                queryString = queryString.Substring(0, queryString.IndexOf("?", StringComparison.OrdinalIgnoreCase) - 0);

                foreach (string currentParam in Regex.Split(paras, "&"))
                {
                    string[] param = Regex.Split(currentParam, "=");
                    queryParameters.Add(param[0], param[1]);
                }
            }

            this.Evaluate(queryStringArr, queryParameters);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RESTSchemaQuery"/> class.
        /// </summary>
        /// <param name="queryString">
        /// The query string. 
        /// </param>
        /// <param name="queryParameters">
        /// The query parameters. 
        /// </param>
        public RESTSchemaQuery(string[] queryString, IDictionary<string, string> queryParameters)
        {
            this.Evaluate(queryString, queryParameters);
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets the dim at obs.
        /// </summary>
        public string DimAtObs
        {
            get
            {
                return this.dimAtObs;
            }
        }

        /// <summary>
        ///   Gets a value indicating whether explicit measure.
        /// </summary>
        public bool ExplicitMeasure
        {
            get
            {
                return this.explicitMeasure;
            }
        }

        /// <summary>
        ///   Gets the reference.
        /// </summary>
        public IStructureReference Reference
        {
            get
            {
                return this.reference;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The evaluate.
        /// </summary>
        /// <param name="queryString">
        /// The query string. 
        /// </param>
        /// <param name="queryParameters">
        /// The query parameters. 
        /// </param>
        /// <exception cref="ValidationException">
        /// Throws Validate exception.
        /// </exception>
        private void Evaluate(string[] queryString, IDictionary<string, string> queryParameters)
        {
            this.ParseQueryString(queryString);
            this.ParseQueryParameters(queryParameters);

            SdmxStructureType referencedStructure = SdmxStructureType.ParseClass(this.context);

            if (referencedStructure != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dsd)
                && referencedStructure != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow)
                && referencedStructure != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ProvisionAgreement)
                && referencedStructure != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataFlow)
                && referencedStructure != SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Msd))
            {
                throw new SdmxSemmanticException("The referenced structure is not a legitimate type!");
            }

            IMaintainableRefObject xref = new MaintainableRefObjectImpl(this.agencyId, this.id, this.version);
            this.reference = new StructureReferenceImpl(xref, referencedStructure);
        }

        /// <summary>
        /// The parse query parameters.
        /// </summary>
        /// <param name="parameters">
        /// The parameters. 
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        /// Throws Validate exception.
        /// </exception>
        private void ParseQueryParameters(IDictionary<string, string> parameters)
        {
            if (parameters != null)
            {
                foreach (string key in parameters.Keys)
                {
                    if (key.Equals("dimensionAtObservation", StringComparison.InvariantCultureIgnoreCase))
                    {
                        this.dimAtObs = parameters[key];
                    }
                    else if (key.Equals("explicitMeasure", StringComparison.InvariantCultureIgnoreCase))
                    {
                        string val = parameters[key];
                        this.explicitMeasure = bool.Parse(val);
                    }
                    else
                    {
                        throw new SdmxSemmanticException(
                            "Unknown query parameter : " + key
                            + " allowed parameters [dimensionAtObservation, explicitMeasure]");
                    }
                }
            }
        }

        /// <summary>
        /// The parse query string.
        /// </summary>
        /// <param name="queryString">
        /// The query string. 
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        /// Throws Validate exception.
        /// </exception>
        private void ParseQueryString(string[] queryString)
        {
            if (queryString.Length < 2)
            {
                throw new SdmxSemmanticException("Schema query expected to contain context as the second argument");
            }

            this.context = queryString[1];

            if (queryString.Length < 3)
            {
                throw new SdmxSemmanticException("Schema query expected to contain Agency ID as the third argument");
            }

            this.agencyId = queryString[2];

            if (queryString.Length < 4)
            {
                throw new SdmxSemmanticException("Schema query expected to contain Resource ID as the fourth argument");
            }

            this.id = queryString[3];

            if (queryString.Length > 4)
            {
                version = queryString[4];
                if (version.Equals("latest", StringComparison.InvariantCultureIgnoreCase))
                {
                    version = null;
                }
            }

            this.version = queryString[4];

            if (queryString.Length > 5)
            {
                throw new SdmxSemmanticException("Schema query has unexpected sixth argument");
            }
        }

        #endregion
    }
}