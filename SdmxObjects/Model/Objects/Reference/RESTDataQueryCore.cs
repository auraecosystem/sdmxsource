// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RESTDataQueryCore.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The rest data query.
// </summary>
// --------------------------------------------------------------------------------------------------------------------


namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference
{
    #region Using directives

    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Text.RegularExpressions;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    #endregion

    /// <summary>
    ///   The rest data query.
    /// </summary>
    public class RESTDataQueryCore : IRestDataQuery
    {
        public static readonly string ALL = "all";

        private IStructureReference flowRef;

        private IStructureReference providerRef;

        private ISdmxDate startPeriod;

        private ISdmxDate endPeriod;

        private ISdmxDate updatedAfter;

        private int? firstNObs;

        private int? lastNObs;

        private DataQueryDetail queryDetail = DataQueryDetail.GetFromEnum(DataQueryDetailEnumType.Full);

        private string dimensionAtObservation;

        private readonly IList<ISet<string>> queryList;

        public virtual string RestQuery
        {
            get
            {
                return this.ToString();
            }
        }

        ///<summary>
        ///  Constructs a data query off a full or partial REST URL - the URL must start before the Data segment and be complete, example input:
        ///  /data/IMF,PGI,1.0/156.BCA.BOP.L_B.Q?detail=full
        ///</summary>
        ///<param name="restString"> </param>
        public RESTDataQueryCore(string restString)
            : this(restString, null)
        {
            
	    }
	
	    ///<summary>
        ///  Constructs a data query off a full or partial REST URL - the URL must start before the Data segment and be complete, example input:
        ///  /data/IMF,PGI,1.0/156.BCA.BOP.L_B.Q?detail=full
        ///</summary>
        ///<param name="reststring"> </param>
        ///<param name="queryParameters"> </param>
	     public RESTDataQueryCore(String reststring, IDictionary<string, string> queryParameters) {
            this.queryList = new List<ISet<string>>();
            int dataIndex = reststring.IndexOf("data/", StringComparison.Ordinal);
            if (dataIndex < 0)
            {
                throw new ArgumentException("Data query expected to start with 'data/'");
            }
            string querystring = reststring.Substring(dataIndex);
            if(queryParameters == null)
            {
                 queryParameters = new Dictionary<string, string>();
            }

	        //Parse any additional parameters
	        int indexOfQuestionMark = querystring.IndexOf('?');
	        if (indexOfQuestionMark > 0)
            {
                string paras = querystring.Substring(indexOfQuestionMark + 1);
                querystring = querystring.Substring(0, indexOfQuestionMark);

                /* foreach */
                string[] currentParams = paras.Split('&');
                foreach (string currentParam  in currentParams)
                {
                    string[] param = currentParam.Split('=');
                  	if (param.Length < 2) 
                    {
					   throw new SdmxSemmanticException("Incomplete assignment in data query! Parameter at fault: " + param);
				    }
                    queryParameters.Add(param[0], param[1]);
                }
            }

            ParserQuerystring(querystring.Split('/'));
            ParserQueryParameters(queryParameters);
        }

        public RESTDataQueryCore(string[] querystring, IDictionary<string, string> queryParameters)
        {
            this.queryList = new List<ISet<string>>();
            ParserQuerystring(querystring);
            ParserQueryParameters(queryParameters);
        }

        private void ParserQuerystring(string[] querystring)
        {
            if (querystring.Length < 2)
            {
                throw new SdmxSemmanticException("Data query expected to contain Flow as the second argument");
            }
            this.SetFlowRef(querystring[1]);

            if (querystring.Length < 3)
            {
                Key = ALL;
	    	}
            else
            {
                Key = querystring[2];
		    }
         
            if (querystring.Length > 3)
            {
                Provider = querystring[3];
            }
            if (querystring.Length > 4)
            {
                throw new SdmxSemmanticException("Data query expected unexpected 4th argument");
            }
        }

        public virtual IStructureReference FlowRef
        {
            get
            {
                return flowRef;
            }
        }

        public void SetFlowRef(string flowRef)
        {
            if (!flowRef.Equals(ALL, StringComparison.OrdinalIgnoreCase))
            {
                this.flowRef = ParseFlowRef(flowRef);
            }
        }

        public virtual IStructureReference ProviderRef
        {
            get
            {
                return providerRef;
            }
        }

        public virtual ISdmxDate StartPeriod
        {
            get
            {
                return startPeriod;
            }
        }

        private void SetDetail(string detail)
        {
            if (detail != null)
            {
                queryDetail = DataQueryDetail.ParseString(detail);
            }
        }

        /// <summary>
        /// </summary>
        /// <param name="startPeriod"> </param>
        /// <exception cref="SdmxSemmanticException"></exception>
        public void SetStartPeriod(string startPeriod)
        {
            try
            {
                this.startPeriod = new SdmxDateCore(startPeriod);
            }
            catch (FormatException e)
            {
                throw new SdmxSemmanticException("Could not format 'startPeriod' value " + startPeriod + " as a date");
            }
        }

        public void SetEndPeriod(string endPeriod)
        {
            try
            {
                this.endPeriod = new SdmxDateCore(endPeriod);
            }
            catch (FormatException e)
            {
                throw new SdmxSemmanticException("Could not format 'endPeriod' value " + endPeriod + " as a date");
            }
        }

        public void SetUpdatedAfter(string updatedAfter)
        {
            try
            {
                this.updatedAfter = new SdmxDateCore(updatedAfter);
            }
            catch (FormatException e)
            {
                throw new SdmxSemmanticException("Could not format 'updatedAfter' value " + updatedAfter + " as a date", e);
            }
        }

        public virtual ISdmxDate EndPeriod
        {
            get
            {
                return endPeriod;
            }
        }

        public virtual ISdmxDate UpdatedAfter
        {
            get
            {
                return updatedAfter;
            }
        }

        public virtual int? LastNObsertations
        {
            get
            {
                return lastNObs;
            }
        }

        public virtual int? FirstNObservations
        {
            get
            {
                return firstNObs;
            }
        }

        public virtual DataQueryDetail QueryDetail
        {
            get
            {
                return queryDetail;
            }
        }

        public virtual string DimensionAtObservation
        {
            get
            {
                return dimensionAtObservation;
            }
            set
            {
                this.dimensionAtObservation = value;
            }
        }

        public virtual IList<ISet<string>> QueryList
        {
            get
            {
                return queryList;
            }
        }

        private string Provider
        {
            set
            {
                if (!value.Equals(ALL, StringComparison.OrdinalIgnoreCase))
                {
                    this.providerRef = ParseProviderRef(value);
                }
            }
        }

        private IStructureReference ParseProviderRef(string str)
        {
            string[] split = str.Split(',');
            if (split.Length > 2)
            {
                throw new SdmxSemmanticException(
                    "Unexpected number of data provider reference arguments (, seperated) for reference: " + str
                    + " - expecting a maximum of two arguments (Agency Id, Id)");
            }
            if (split.Length == 2)
            {
                return new StructureReferenceImpl(
                    split[0], DataProviderScheme.FixedId, DataProviderScheme.FixedVersion,
                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataProvider), split[1]);
            }
            return new StructureReferenceImpl(
                null, DataProviderScheme.FixedId, DataProviderScheme.FixedVersion,
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataProvider), split[0]);
        }

        private IStructureReference ParseFlowRef(string str)
        {
            string[] split = str.Split(',');
            if (split.Length > 3)
            {
                throw new SdmxSemmanticException(
                    "Unexpected number of reference arguments (, seperated) for reference: " + str
                    + " - expecting a maximum of three arguments (Agency Id, Id, and Version)");
            }
            if(split.Length > 2 && split[2].Equals(ALL, StringComparison.OrdinalIgnoreCase))
            {
			   split[2] = null;
		    }
		    if(split.Length > 1 && split[1].Equals(ALL, StringComparison.OrdinalIgnoreCase))
            {
			   split[1] = null;
		    }
		    if(split.Length > 0 && split[0].Equals(ALL, StringComparison.OrdinalIgnoreCase))
            {
			   split[0] = null;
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

        private string Key
        {
            set
            {
                if (!value.Equals(ALL, StringComparison.OrdinalIgnoreCase))
                {
                    // NOTE in .NET Split does not accept regex like in Java.
                    string[] split = value.Split('.');

                    foreach (string currentKey  in  split)
                    {
                        ISet<string> selectionsList = new HashSet<string>();
                        queryList.Add(selectionsList);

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
        }

        private string LastXObs
        {
            set
            {
                try
                {
                    this.lastNObs = int.Parse(value);
                }
                catch (FormatException e)
                {
                    throw new SdmxSemmanticException(
                        "Query parameter 'lastNObservations' expects an Integer, was given: " + value);
                }
            }
        }

        private string FirstXObs
        {
            set
            {
                try
                {
                    this.firstNObs = int.Parse(value);
                }
                catch (FormatException e)
                {
                    throw new SdmxSemmanticException(
                        "Query parameter 'firstNObservations' expects an Integer, was given: " + value);
                }
            }
        }

        private void ParserQueryParameters(IDictionary<string, string> paramsDict)
        {
            if (paramsDict != null)
            {
                /* foreach */
                foreach (string key  in  paramsDict.Keys)
                {
                    if (key.Equals("startPeriod", StringComparison.OrdinalIgnoreCase))
                    {
                        SetStartPeriod(paramsDict[key]);
                    }
                    else if (key.Equals("endPeriod", StringComparison.OrdinalIgnoreCase))
                    {
                        SetEndPeriod(paramsDict[key]);
                    }
                    else if (key.Equals("updatedAfter", StringComparison.OrdinalIgnoreCase))
                    {
                        this.SetUpdatedAfter(paramsDict[key]);
                    }
                    else if (key.Equals("firstNObservations", StringComparison.OrdinalIgnoreCase))
                    {
                        FirstXObs = paramsDict[key];
                    }
                    else if (key.Equals("lastNObservations", StringComparison.OrdinalIgnoreCase))
                    {
                        LastXObs = paramsDict[key];
                    }
                    else if (key.Equals("dimensionAtObservation", StringComparison.OrdinalIgnoreCase))
                    {
                        DimensionAtObservation = paramsDict[key];
                    }
                    else if (key.Equals("detail", StringComparison.OrdinalIgnoreCase))
                    {
                        SetDetail(paramsDict[key]);
                    }
                    else
                    {
                        throw new SdmxSemmanticException(
                            "Unknown query parameter  '" + key
                            +
                            "' allowed parameters [startPeriod, endPeriod, updatedAfter, firstNObservations, lastNObservations, dimensionAtObservation, detail]");
                    }
                }
            }
        }

        public override string ToString()
        {
            var sb = new StringBuilder();

            sb.Append("data/");
            if (flowRef == null)
            {
                sb.Append("ALL");
            }
            else
            {
                IMaintainableRefObject flowRefMaint = flowRef.MaintainableReference;
                string flowAgency = flowRefMaint.AgencyId ?? "ALL";
                string flowId = flowRefMaint.MaintainableId ?? "ALL";
                string flowVersion = flowRefMaint.Version ?? "ALL";
                sb.Append(flowAgency + "," + flowId + "," + flowVersion);
            }
            sb.Append("/");
            string concat = "";
            if (!ObjectUtil.ValidCollection(queryList))
            {
                sb.Append("ALL");
            }
            else
            {
                foreach (ISet<string> currentQuery  in  queryList)
                {
                    sb.Append(concat);
                    concat = "";

                    foreach (string code  in  currentQuery)
                    {
                        sb.Append(concat);
                        sb.Append(code);
                        concat = "+";
                    }
                    concat = ".";
                }
            }
            sb.Append("/");
            if (providerRef == null)
            {
                sb.Append("ALL");
            }
            else
            {
                IMaintainableRefObject provRefMaint = providerRef.MaintainableReference;

                string provAgency = provRefMaint.AgencyId ?? "ALL";
                string provId = (providerRef.ChildReference == null) ? "ALL" : providerRef.ChildReference.Id;
                sb.Append(provAgency + "," + provId);
            }
            concat = "?";
            if (startPeriod != null)
            {
                sb.Append(concat + "startPeriod=" + startPeriod.DateInSdmxFormat);
                concat = "&";
            }
            if (endPeriod != null)
            {
                sb.Append(concat + "endPeriod=" + endPeriod.DateInSdmxFormat);
                concat = "&";
            }
            if (updatedAfter != null)
            {
                sb.Append(concat + "updatedAfter=" + updatedAfter.DateInSdmxFormat);
                concat = "&";
            }
            if (firstNObs != null)
            {
                sb.Append(concat + "firstNObservations=" + firstNObs);
                concat = "&";
            }
            if (lastNObs != null)
            {
                sb.Append(concat + "lastNObservations=" + lastNObs);
                concat = "&";
            }
            if (queryDetail != null)
            {
                sb.Append(concat + "detail=" + queryDetail.RestParam);
                concat = "&";
            }
            if (ObjectUtil.ValidString(dimensionAtObservation))
            {
                sb.Append(concat + "dimensionAtObservation=" + dimensionAtObservation);
                concat = "&";
            }
            return sb.ToString();
        }
    }
}