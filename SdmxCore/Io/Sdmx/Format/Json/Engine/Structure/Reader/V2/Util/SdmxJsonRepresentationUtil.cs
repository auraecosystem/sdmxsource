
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

namespace SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2.Util
{
    public class SdmxJsonRepresentationUtil
    {
        public static IRepresentationMutableObject ReadRepresentation(JsonReader jReader, bool isJsonVersion2)
        {
            var representation = new RepresentationMutableCore();
            ReadRepresentation(representation, jReader, isJsonVersion2);
            return representation;
        }

        public static void ReadRepresentation(IRepresentationMutableObject representation, JsonReader jReader, bool isJsonVersion2)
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
                        representation.TextFormat = ReadTextFormat(jReader, isJsonVersion2);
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


        public static List<ITextTypeWrapperMutableObject> ReadLocalizedStrings(JsonReader jReader)
        {
            List<ITextTypeWrapperMutableObject> names = new List<ITextTypeWrapperMutableObject>();
            String fieldName;
            String value;
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                fieldName = jReader.GetCurrentFieldName();
                value = jReader.GetValueAsString();
                names.Add(new TextTypeWrapperMutableCore(fieldName, value));
            }
            return names;
        }

        public static ISentinelValueMutableObject ReadSentinelValue(JsonReader jReader)
        {
            SentinelValueMutableCore sentinelMutableBean = new SentinelValueMutableCore();
            String fieldName;
            String value;
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                fieldName = jReader.GetCurrentFieldName();
                value = jReader.GetValueAsString();
                switch (fieldName)
                {
                    case "value":
                        sentinelMutableBean.Value = value;
                        break;
                    case "names":
                        sentinelMutableBean.Names = ReadLocalizedStrings(jReader);
                        break;
                    case "descriptions":
                        sentinelMutableBean.Descriptions = ReadLocalizedStrings(jReader);
                        break;
                    case "name":
                    case "description":
                        break;
                }
            }
            return sentinelMutableBean;
        }

        public static List<ISentinelValueMutableObject> ReadSentinelValues(JsonReader jReader)
        {
            List<ISentinelValueMutableObject> sentinelMutableList = new List<ISentinelValueMutableObject>();
            while (jReader.MoveNext())
            {
                if (jReader.IsEndArray())
                {
                    break;
                }
                sentinelMutableList.Add(ReadSentinelValue(jReader));
            }
            return sentinelMutableList;
        }
        public static ITextFormatMutableObject ReadTextFormat(JsonReader jReader, bool isJsonVersion2)
        {
            var tf = new TextFormatMutableCore();
            string fieldName;
            string value;
            while (jReader.MoveNext())
            {
                if (jReader.IsEndObject())
                {
                    break;
                }
                fieldName = jReader.GetCurrentFieldName();
                value = jReader.GetValueAsString();
                switch (fieldName)
                {
                    case "dataType":
                        // This is only valid for SDMX-JSON V2
                        if (!isJsonVersion2)
                        {
                            throw new SdmxSemmanticException("'dataType' is not a valid field for SdmxJson version 1");
                        }
                        tf.TextType = TextType.ParseString(value);
                        break;

                    case "textType":
                        tf.TextType = TextType.ParseString(value);
                        break;
                    case "startTime":
                        // NOTE SDMXSOURCE_SDMXCORE CHANGE
                        tf.StartTime = new SdmxDateCore(DateUtil.FormatDate(value, true));
                        break;
                    case "endTime":
                        tf.EndTime = new SdmxDateCore(DateUtil.FormatDate(value, false));
                        break;
                    case "isSequence":
                        tf.Sequence = TertiaryBool.ParseBoolean(Convert.ToBoolean(value));
                        break;
                    case "minLength":
                        tf.MinLength = int.Parse(value);
                        break;
                    case "maxLength":
                        tf.MaxLength = int.Parse(value);
                        break;
                    case "startValue":
                        tf.StartValue = decimal.Parse(value);
                        break;
                    case "endValue":
                        tf.EndValue = decimal.Parse(value);
                        break;
                    case "maxValue":
                        tf.MaxValue = decimal.Parse(value);
                        break;
                    case "minValue":
                        tf.MinValue = decimal.Parse(value);
                        break;
                    case "interval":
                        tf.Interval = decimal.Parse(value);
                        break;
                    case "timeInterval":
                        tf.TimeInterval = value;
                        break;
                    case "decimals":
                        tf.Decimals = int.Parse(value);
                        break;
                    case "pattern":
                        tf.Pattern = value;
                        break;
                    case "isMultiLingual":
                        tf.Multilingual = TertiaryBool.ParseBoolean(Convert.ToBoolean(value));
                        break;
                    case "sentinelValues":
                        List<ISentinelValueMutableObject> sentinelMutableList = ReadSentinelValues(jReader);
                        tf.SentinelValues.AddAll(sentinelMutableList);
                        break;
                }
            }
            return tf;
        }
    }
}