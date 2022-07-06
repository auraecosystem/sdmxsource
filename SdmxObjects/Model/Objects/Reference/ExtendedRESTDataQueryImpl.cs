using System;
using System.Collections.Generic;
using System.Text;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference
{
    /// <summary>
    ///     TODO comments
    /// </summary>
    public class ExtendedRESTDataQueryImpl : RESTDataQueryCore
    {
        /// <summary>
        ///   Version of the format for the query parameter
        /// </summary>
        public static readonly string FORMAT_VERSION_QUERY_PARAM = "formatVersion";

        /// <summary>
        ///   Format for the query parameter
        /// </summary>
        public static readonly string FORMAT_QUERY_PARAM = "format";
        private static readonly string ANNOTATIONS_QUERY_PARAM = "annotations";
        private static readonly string SID_QUERY_PARAM = "sid";
        private static readonly string DATA_VALIDATION_MAX_ERRORS_PARAM = "maxErrors";
        private bool _hasAnnotations;

        private ExtendedRESTDataQueryImpl(IList<string> querystring, IDictionary<string, string> queryParameters, bool annotations) : base(querystring, queryParameters)
        {
            this.SetHasAnnotations(annotations);
        }

        /// <summary>
        ///    Set the Annotations
        /// </summary>
        public void SetHasAnnotations(bool annotations)
        {
            this._hasAnnotations = annotations;
        }

        /// <summary>
        ///    Get the Annotations
        /// </summary>
        public bool HasAnnotations
        {
            get
            {
                return this._hasAnnotations;
            }
        }

        /// <summary>
        ///    Create the Extended RESTDataQuery
        /// </summary>
        public static ExtendedRESTDataQueryImpl CreateExtendedRESTDataQuery(string[] queryString, IDictionary<string, string> queryParameters)
        {
            List<string> allowedExtraParameters = new List<string>(new []{ ANNOTATIONS_QUERY_PARAM, FORMAT_QUERY_PARAM, FORMAT_VERSION_QUERY_PARAM, SID_QUERY_PARAM, DATA_VALIDATION_MAX_ERRORS_PARAM});
            return CreateExtendedRESTDataQuery(queryString, queryParameters, allowedExtraParameters);
        }


        /// <summary>
        ///    Create the Extended RESTDataQuery for the Data Validation 
        /// </summary>
        public static ExtendedRESTDataQueryImpl CreateExtendedRESTDataQueryForDataValidation(String[] queryString, IDictionary<string, string> queryParameters)
        {
            List<string> allowedExtraParameters = new List<string>(new[] { ANNOTATIONS_QUERY_PARAM, FORMAT_QUERY_PARAM, FORMAT_VERSION_QUERY_PARAM, SID_QUERY_PARAM });
            return CreateExtendedRESTDataQuery(queryString, queryParameters, allowedExtraParameters);
        }


        private static ExtendedRESTDataQueryImpl CreateExtendedRESTDataQuery(string[] queryString, IDictionary<string, string> queryParameters, List<String> allowedExtraParameters)
        {
            if (ContainsAllowedExtraParameters(queryParameters, allowedExtraParameters))
            {
                IDictionary<string, string> newMap = new Dictionary<string, string>();
                bool annotations = false;
                var KeyValuePair_entrySet = new HashSet<KeyValuePair<string, string>>(queryParameters);

                foreach (var entry in KeyValuePair_entrySet)
                {
                    //skip extra query parameters
                    if (!allowedExtraParameters.Contains(entry.Key))
                    {
                        newMap.Add(entry.Key, entry.Value);
                        //in case of annotations, check localdata value
                    }
                    else if (entry.Key.Equals(ANNOTATIONS_QUERY_PARAM) && entry.Value.Equals("localdata"))
                    {
                        annotations = true;
                    }
                }

                return new ExtendedRESTDataQueryImpl(queryString, newMap, annotations);
            }
            else
            {
                return new ExtendedRESTDataQueryImpl(queryString, queryParameters, false);
            }
        }


        private static bool ContainsAllowedExtraParameters(IDictionary<string, string> queryParameters, List<String> allowedExtraParameters)
        {
            foreach (string allowedExtraParam in allowedExtraParameters)
            {
                if (queryParameters.ContainsKey(allowedExtraParam))
                    return true;
            }

            return false;
        }


    }
}

