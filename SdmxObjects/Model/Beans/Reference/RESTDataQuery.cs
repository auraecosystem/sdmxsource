// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RESTDataQuery.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The rest data query.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text.RegularExpressions;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///   The rest data query.
    /// </summary>
    public class RESTDataQuery
    {
        #region Static Fields

        /// <summary>
        ///   The all.
        /// </summary>
        public const string All = "ALL";
        
        #endregion

        #region Fields

        /// <summary>
        ///   The query list.
        /// </summary>
        private readonly IList<ISet<string>> _queryList;

        /// <summary>
        ///   The dimension at observation.
        /// </summary>
        private string _dimensionAtObservation;

        /// <summary>
        ///   The end period.
        /// </summary>
        private ISdmxDate _endPeriod;

        /// <summary>
        ///   The flow ref.
        /// </summary>
        private IStructureReference _flowRef;

        /// <summary>
        ///   The max obs.
        /// </summary>
        private int _maxObs;

        /// <summary>
        ///   The order asc.
        /// </summary>
        private bool _isOrderAsc;

        /// <summary>
        ///   The provider ref.
        /// </summary>
        private IStructureReference _providerRef;

        /// <summary>
        ///   The query detail.
        /// </summary>
        private DataQueryDetail _queryDetail;

        /// <summary>
        ///   The start period.
        /// </summary>
        private ISdmxDate _startPeriod;

        /// <summary>
        ///   The updated after.
        /// </summary>
        private ISdmxDate _updatedAfter;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RESTDataQuery"/> class. 
        ///   Constructs a data query off a full or partial REST Url - the Url must start before the Data segment and be complete, example input:
        ///   /Data/IMF,PGI,1.0/156.BCA.BOP.LB.Q?detail=full
        /// </summary>
        /// <param name="restString">Rest Url </param>
        public RESTDataQuery(string restString)
        {
            this._queryList = new List<ISet<string>>();
            this._isOrderAsc = true;
            string queryString = restString.Substring(restString.IndexOf("Data/", StringComparison.Ordinal));
            IDictionary<string, string> queryParameters = new Dictionary<string, string>();

            // Parse any additional parameters
            int indexOf = queryString.IndexOf('?');
            if (indexOf > 0)
            {
                string paras = queryString.Substring(indexOf + 1);
                queryString = queryString.Substring(0, indexOf - 0);

                foreach (string currentParam in Regex.Split(paras, "&"))
                {
                    string[] param = Regex.Split(currentParam, "=");
                    queryParameters.Add(param[0], param[1]);
                }
            }

            this.ParserQueryString(Regex.Split(queryString, "/"));
            this.ParserQueryParameters(queryParameters);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RESTDataQuery"/> class.
        /// </summary>
        /// <param name="queryString">
        /// The query string. 
        /// </param>
        /// <param name="queryParameters">
        /// The query parameters. 
        /// </param>
        public RESTDataQuery(IList<string> queryString, IDictionary<string, string> queryParameters)
        {
            this._queryList = new List<ISet<string>>();
            this._isOrderAsc = true;
            this.ParserQueryString(queryString);
            this.ParserQueryParameters(queryParameters);
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets or sets the dimension at observation.
        /// </summary>
        public string DimensionAtObservation
        {
            get
            {
                return this._dimensionAtObservation;
            }

            set
            {
                this._dimensionAtObservation = value;
            }
        }

        /// <summary>
        ///   Gets the max obs.
        /// </summary>
        public int MaxObs
        {
            get
            {
                return this._maxObs;
            }
        }

        /// <summary>
        ///   Gets or sets the order.
        /// </summary>
        /// <exception cref="ValidationException">Throws Validate exception.</exception>
        public string Order
        {
            get
            {
                return this._isOrderAsc ? "ASC" : "DESC";
            }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ValidationException("order parameter did not have a value set (must be ASC or DESC)");
                }

                if (value.Equals("DESC", StringComparison.InvariantCultureIgnoreCase))
                {
                    this._isOrderAsc = false;
                }
                else if (value.Equals("ASC", StringComparison.InvariantCultureIgnoreCase))
                {
                    this._isOrderAsc = true;
                }
                else
                {
                    throw new ValidationException("order parameter must have value of either ASC or DESC, not " + value);
                }
            }
        }

        /// <summary>
        ///   Gets a value indicating whether order asc.
        /// </summary>
        public bool IsOrderAsc
        {
            get
            {
                return this._isOrderAsc;
            }
        }

        /// <summary>
        ///   Gets the provider ref.
        /// </summary>
        public IStructureReference ProviderRef
        {
            get
            {
                return this._providerRef;
            }
        }

        /// <summary>
        ///   Gets the query detail.
        /// </summary>
        public DataQueryDetail QueryDetail
        {
            get
            {
                return this._queryDetail;
            }
        }

        /// <summary>
        ///   Gets the query list.
        /// </summary>
        public IList<ISet<string>> QueryList
        {
            get
            {
                return this._queryList;
            }
        }

        /// <summary>
        ///   Gets the updated after.
        /// </summary>
        public ISdmxDate UpdatedAfter
        {
            get
            {
                return this._updatedAfter;
            }
        }

        #endregion

        #region Properties

        /// <summary>
        ///   Sets the detail.
        /// </summary>
        private string Detail
        {
            set
            {
                this._queryDetail = DataQueryDetail.ParseString(value);
            }
        }

        /// <summary>
        ///   Sets the end period.
        /// </summary>
        /// <exception cref="ValidationException">Throws Validate exception.</exception>
        private string EndPeriod
        {
            set
            {
                try
                {
                    this._endPeriod = new SdmxDateCore(value);
                }
                catch (FormatException)
                {
                    throw new ValidationException("Could not format 'endPeriod' value " + value + " as a date");
                }
            }
        }

        /// <summary>
        ///   Sets the first x obs.
        /// </summary>
        /// <exception cref="ValidationException">Throws Validate exception.</exception>
        private string FirstXObs
        {
            set
            {
                try
                {
                    this._maxObs = int.Parse(value, NumberStyles.Any);
                    this._isOrderAsc = true;
                }
                catch (FormatException)
                {
                    throw new ValidationException(
                        "Query parameter 'firstNObservations' expects an Integer, was given: " + value);
                }
            }
        }

        /// <summary>
        ///   Sets the flow ref.
        /// </summary>
        private string FlowRef
        {
            set
            {
                if (!value.Equals(All))
                {
                    this._flowRef = ParseFlowRef(value);
                }
            }
        }

        /// <summary>
        ///   Sets the key.
        /// </summary>
        private string Key
        {
            set
            {
                if (!value.Equals(All))
                {
                    var r = new Regex("\\.");
                    string[] split = r.Split(value, int.MaxValue);
                    foreach (string currentKey in split)
                    {
                        ISet<string> selectionsList = new HashSet<string>();
                        this._queryList.Add(selectionsList);

                        foreach (string currentSelection in Regex.Split(currentKey, "\\+"))
                        {
                            if (!string.IsNullOrWhiteSpace(currentSelection))
                            {
                                selectionsList.Add(currentSelection);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        ///   Sets the last x obs.
        /// </summary>
        /// <exception cref="ValidationException">Throws Validate exception.</exception>
        private string LastXObs
        {
            set
            {
                try
                {
                    this._maxObs = int.Parse(value, NumberStyles.Any);
                    this._isOrderAsc = false;
                }
                catch (FormatException)
                {
                    throw new ValidationException(
                        "Query parameter 'lastNObservations' expects an Integer, was given: " + value);
                }
            }
        }

        /// <summary>
        ///   Sets the provider.
        /// </summary>
        private string Provider
        {
            set
            {
                if (!value.Equals(All))
                {
                    this._providerRef = ParseProviderRef(value);
                }
            }
        }

        /// <summary>
        ///   Sets the start period.
        /// </summary>
        /// <exception cref="ValidationException">Throws Validate exception.</exception>
        private string StartPeriod
        {
            set
            {
                try
                {
                    this._startPeriod = new SdmxDateCore(value);
                }
                catch (FormatException)
                {
                    throw new ValidationException("Could not format 'startPeriod' value " + value + " as a date");
                }
            }
        }

        /// <summary>
        ///   Sets the updated after date.
        /// </summary>
        /// <exception cref="ValidationException">Throws Validate exception.</exception>
        private string UpdatedAfterDate
        {
            set
            {
                try
                {
                    this._updatedAfter = new SdmxDateCore(value);
                }
                catch (FormatException)
                {
                    throw new ValidationException("Could not format 'updatedAfter' value " + value + " as a date");
                }
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///   The get end period.
        /// </summary>
        /// <returns> The <see cref="ISdmxDate" /> . </returns>
        public ISdmxDate GetEndPeriod()
        {
            return this._endPeriod;
        }

        /// <summary>
        ///   The get flow ref.
        /// </summary>
        /// <returns> The <see cref="IStructureReference" /> . </returns>
        public IStructureReference GetFlowRef()
        {
            return this._flowRef;
        }

        /// <summary>
        ///   The get start period.
        /// </summary>
        /// <returns> The <see cref="ISdmxDate" /> . </returns>
        public ISdmxDate GetStartPeriod()
        {
            return this._startPeriod;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The parse flow ref.
        /// </summary>
        /// <param name="str">
        /// The message. 
        /// </param>
        /// <returns>
        /// The <see cref="IStructureReference"/> . 
        /// </returns>
        /// <exception cref="ValidationException">
        /// Throws Validate exception.
        /// </exception>
        private static IStructureReference ParseFlowRef(string str)
        {
            string[] split = Regex.Split(str, ",");
            if (split.Length > 3)
            {
                throw new ValidationException(
                    "Unexpected number of reference arguments (, seperated) for reference: " + str
                    + " - expecting a maximum of three arguments (Agency Id, Id, and Version)");
            }

            if (split.Length == 3)
            {
                return new StructureReferenceImpl(
                    split[0], split[1], split[2], SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow));
            }

            if (split.Length == 2)
            {
                return new StructureReferenceImpl(
                    split[0], split[1], null, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow));
            }

            return new StructureReferenceImpl(
                null, split[0], null, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dataflow));
        }

        /// <summary>
        /// The parse provider ref.
        /// </summary>
        /// <param name="str">
        /// The message. 
        /// </param>
        /// <returns>
        /// The <see cref="IStructureReference"/> . 
        /// </returns>
        /// <exception cref="ValidationException">
        /// Throws Validate exception.
        /// </exception>
        private static IStructureReference ParseProviderRef(string str)
        {
            string[] split = Regex.Split(str, ",");
            if (split.Length > 2)
            {
                throw new ValidationException(
                    "Unexpected number of data provider reference arguments (, seperated) for reference: " + str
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
        /// The parser query parameters.
        /// </summary>
        /// <param name="parameters">
        /// The parameters. 
        /// </param>
        /// <exception cref="ValidationException">
        /// Throws Validate exception.
        /// </exception>
        private void ParserQueryParameters(IDictionary<string, string> parameters)
        {
            if (parameters != null)
            {
                foreach (string key in parameters.Keys)
                {
                    if (key.Equals("startPeriod", StringComparison.InvariantCultureIgnoreCase))
                    {
                        this.StartPeriod = parameters[key];
                    }
                    else if (key.Equals("endPeriod", StringComparison.InvariantCultureIgnoreCase))
                    {
                        this.EndPeriod = parameters[key];
                    }
                    else if (key.Equals("updatedAfter", StringComparison.InvariantCultureIgnoreCase))
                    {
                        this.UpdatedAfterDate = parameters[key];
                    }
                    else if (key.Equals("firstNObservations", StringComparison.InvariantCultureIgnoreCase))
                    {
                        this.FirstXObs = parameters[key];
                    }
                    else if (key.Equals("lastNObservations", StringComparison.InvariantCultureIgnoreCase))
                    {
                        this.LastXObs = parameters[key];
                    }
                    else if (key.Equals("dimensionAtObservation", StringComparison.InvariantCultureIgnoreCase))
                    {
                        this.DimensionAtObservation = parameters[key];
                    }
                    else if (key.Equals("detail", StringComparison.InvariantCultureIgnoreCase))
                    {
                        this.Detail = parameters[key];
                    }
                    else
                    {
                        throw new ValidationException(
                            "Unknown query parameter : " + key
                            +
                            " allowed parameters [startPeriod, endPeriod, updatedAfter, firstNObservations, lastNObservations, dimensionAtObservation, detail]");
                    }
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
        private void ParserQueryString(IList<string> queryString)
        {
            if (queryString.Count < 2)
            {
                throw new ValidationException("Data query expected to contain Flow as the second argument");
            }

            this.FlowRef = queryString[1];

            if (queryString.Count < 3)
            {
                throw new ValidationException("Data query expected to contain a Key as the third argument");
            }

            this.Key = queryString[2];
            if (queryString.Count > 3)
            {
                this.Provider = queryString[3];
            }

            if (queryString.Count > 4)
            {
                throw new ValidationException("Data query expected unexpected 4th argument");
            }
        }

        #endregion
    }
}