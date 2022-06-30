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
        private Boolean _annotations;

        private ExtendedRESTDataQueryImpl(IList<string> querystring, IDictionary<string, string> queryParameters, Boolean annotations) : base(querystring, queryParameters)
        {
            this.SetAnnotations(annotations);
        }

        /// <summary>
        ///    Set the Annotations
        /// </summary>
        public void SetAnnotations(Boolean annotations)
        {
            this._annotations = annotations;
        }

        /// <summary>
        ///    Get the Annotations
        /// </summary>
        public Boolean GetAnnotations
        {
            get
            {
                return this._annotations;
            }
        }

        /// <summary>
        ///    Create the Extended RESTDataQuery
        /// </summary>
        public static ExtendedRESTDataQueryImpl createExtendedRESTDataQuery(string[] queryString, IDictionary<string, string> queryParameters)
        {
            List<string> allowedExtraParameters = new List<string>(new []{ ANNOTATIONS_QUERY_PARAM, FORMAT_QUERY_PARAM, FORMAT_VERSION_QUERY_PARAM, SID_QUERY_PARAM });
            return createExtendedRESTDataQuery(queryString, queryParameters, allowedExtraParameters);
        }


        /// <summary>
        ///    Create the Extended RESTDataQuery for the Data Validation 
        /// </summary>
        public static ExtendedRESTDataQueryImpl createExtendedRESTDataQueryForDataValidation(String[] queryString, IDictionary<string, string> queryParameters)
        {
            List<string> allowedExtraParameters = new List<string>(new[] { ANNOTATIONS_QUERY_PARAM, FORMAT_QUERY_PARAM, FORMAT_VERSION_QUERY_PARAM, SID_QUERY_PARAM });
            return createExtendedRESTDataQuery(queryString, queryParameters, allowedExtraParameters);
        }


        private static ExtendedRESTDataQueryImpl createExtendedRESTDataQuery(string[] queryString, IDictionary<string, string> queryParameters, List<String> allowedExtraParameters)
        {
            if (containsAllowedExtraParameters(queryParameters, allowedExtraParameters))
            {
                IDictionary<string, string> newMap = new Dictionary<string, string>();
                Boolean annotations = false;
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


        private static Boolean containsAllowedExtraParameters(IDictionary<string, string> queryParameters, List<String> allowedExtraParameters)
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

