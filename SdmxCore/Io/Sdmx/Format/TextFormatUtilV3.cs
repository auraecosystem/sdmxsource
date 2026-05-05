// -----------------------------------------------------------------------
// <copyright file="StaxTextFormatUtilV3.cs" company="EUROSTAT">
//   DateTime Created : 2024-03-05
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.Collections.Generic;
using Io.Sdmx.Api.Xml;
using Io.Sdmx.Format.Ml.Util;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Util;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Util.Date;
using SdmxCore.Io.Sdmx.Format.Json.Engine.Structure.Reader.V2;

namespace SdmxCore.Io.Sdmx.Format
{
    public class TextFormatUtilV3
    {
        public static TextFormatMutableCore ReadTextFormat(IStaxReader reader)
        {
            var bean = new TextFormatMutableCore();

            var attributes = reader.GetAttributes();

            var startTime = StaxStructureUtil.GetAttributeAsDate(attributes, "startTime", false);
            var endTime = StaxStructureUtil.GetAttributeAsDate(attributes, "endTime", false);

            bean.TextType = StaxStructureUtil.GetAttributeAsTextType(attributes, "textType", false);
            bean.Sequence = StaxStructureUtil.GetAttributeAsTertiaryBoolean(attributes, "isSequence", false);
            bean.Interval = StaxStructureUtil.GetAttributeAsBigDecimal(attributes, "interval", false);
            bean.StartValue = StaxStructureUtil.GetAttributeAsBigDecimal(attributes, "startValue", false);
            bean.EndValue = StaxStructureUtil.GetAttributeAsBigDecimal(attributes, "endValue", false);
            bean.TimeInterval = StaxStructureUtil.GetAttribute(attributes, "timeInterval", false);
            bean.StartTime = startTime != null ? new SdmxDateCore(startTime) : null;
            bean.EndTime = endTime != null ? new SdmxDateCore(endTime) : null;
            bean.MinLength = StaxStructureUtil.GetAttributeAsBigInteger(attributes, "minLength", false);
            bean.MaxLength = StaxStructureUtil.GetAttributeAsBigInteger(attributes, "maxLength", false);
            bean.MinValue = StaxStructureUtil.GetAttributeAsBigDecimal(attributes, "minValue", false);
            bean.MaxValue = StaxStructureUtil.GetAttributeAsBigDecimal(attributes, "maxValue", false);
            bean.Decimals = StaxStructureUtil.GetAttributeAsBigInteger(attributes, "decimals", false);
            bean.Pattern = StaxStructureUtil.GetAttribute(attributes, "pattern", false);
            bean.Multilingual = StaxStructureUtil.GetAttributeAsTertiaryBoolean(attributes, "isMultiLingual", false);

            return bean;
        }

        public static ITextFormatMutableObject ReadTextFormat(JsonReader jReader)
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
    }
}
