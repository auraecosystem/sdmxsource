using System;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Io.Sdmx.Utils.Sdmx.Xs;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using static Io.Sdmx.Format.Json.Util.SdmxJsonStaticHelper;
using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2;
using System.Collections.Generic;
using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
//using static Io.Sdmx.Format.Json.Util.SdmxJsonStaticHelper;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util
{
    public class GenericJsonReaderUtil
    {
        public static bool ProcessLinks(IIdentifiableMutableObject identifiableBean, JsonReader jReader)
        {
            string fieldName = jReader.GetCurrentFieldName();
            if (jReader.IsStartArray() && fieldName.Equals("links"))
            {
                while (jReader.MoveNext())
                {
                    if (jReader.IsStartObject())
                    {
                        ProcessLink(identifiableBean, jReader);
                    }
                    if (jReader.IsEndArray())
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool ProcessLink(IIdentifiableMutableObject identifiableBean, JsonReader jReader)
        {
            string rel = null;
            Uri href = null;
            Uri uri = null;
            IURN urn = null;
            string type = null;
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    if (href != null && "self".Equals(rel) && identifiableBean is IMaintainableMutableObject maintainable) {
                        maintainable.StructureURL = href;
                        href = null;
                    }
                    identifiableBean.AddLink(new LinkObject(rel, href, uri, urn, type));
                    return true;
                }
                string fieldName = jReader.GetCurrentFieldName();
                switch (fieldName)
                {
                    case "rel":
                        rel = jReader.GetValueAsString();
                        break;
                    case "href":
                        href = ToURI(jReader.GetValueAsString());
                        break;
                    case "type":
                        type = jReader.GetValueAsString();
                        break;
                    case "urn":
                        urn = URN.GetInstance(new Uri(jReader.GetValueAsString()));
                        break;
                }
            }
            return false;
        }

        private static Uri ToURI(string value)
        {
            if (value == null)
            {
                return null;
            }
            try
            {
                return new Uri(value);
            }
            catch (UriFormatException e)
            {
                throw new SdmxSemmanticException("Link contains illegal URI : " + value, e);
            }
        }

        public static List<IStructureReference> ReadRefArray(JsonReader jReader)
        {
            var structureReferences = new List<IStructureReference>();
            foreach (var refString in jReader.ReadStringArray())
            {
                if (string.IsNullOrEmpty(refString))
                {
                    continue;
                }

                try
                {
                    IStructureReference structureReference = new StructureReferenceImpl(refString);
                    structureReferences.Add(structureReference);
                }
                catch (Exception ex)
                {
                    throw new SdmxSemmanticException($"Failed to parse reference: {refString}", ex);
                }
            }

            return structureReferences;           
        }


    }
}