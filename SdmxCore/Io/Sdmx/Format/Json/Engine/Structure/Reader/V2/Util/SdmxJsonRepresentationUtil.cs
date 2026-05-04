
using System;
using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Util.Date;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Util.Extensions;
using SdmxCore.Io.Sdmx.Format.Ml.Engine.Structure.Reader.V3.Util;

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util
{
    public class SdmxJsonRepresentationUtil
    {
        public static IRepresentationMutableObject ReadRepresentation(JsonReader jReader)
        {
            var representation = new RepresentationMutableCore();
            ReadRepresentation(representation, jReader);
            return representation;
        }

        public static void ReadRepresentation(IRepresentationMutableObject representation, JsonReader jReader)
        {
            string fieldName;
            string value;
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                fieldName = jReader.GetCurrentFieldName();
                switch (fieldName)
                {
                    case "format":
                    case "textFormat":
                    case "enumerationFormat":
                        representation.TextFormat = TextFormatUtilV3.ReadTextFormat(jReader);
                        break;
                    case "enumeration":
                        value = jReader.GetValueAsString();
                        if (ObjectUtil.ValidString(value))
                        {
                            var representationRef = new StructureReferenceImpl(value);
                            representation.Representation = representationRef;
                        }
                        break;
                    case "minOccurs":
                        representation.MinOccurs = jReader.GetValueAsInt();
                        break;
                    case "maxOccurs":
                        // NOTE SDMXSOURCE_SDMXCORE CHANGE
                        var maxOccursString = jReader.GetValueAsString();
                        if (!string.IsNullOrEmpty(maxOccursString))
                        {
                            if (maxOccursString.Equals("unbounded"))
                            {
                                representation.MaxOccurs = UnboundedOccurenceObjectCore.Instance;
                            }
                            if (int.TryParse(maxOccursString, out int maxOccursInt))
                            {
                                representation.MaxOccurs = new FiniteOccurenceObjectCore(maxOccursInt);
                            }
                        }
                        break;
                }
            }
        }
    }
}