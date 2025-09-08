// -----------------------------------------------------------------------
// <copyright file="CommonWriter.cs" company="EUROSTAT">
//   Date Created : 2025-01-23
//   Copyright (c) 2012, 2025 by the European Union.
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxDataParser.
// 
//     SdmxDataParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxDataParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxDataParser.  If not, see <http://www.gnu.org/licenses/>.
// 
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Linq;
using Org.Sdmxsource.Json;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Translator;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.JsonSupport.v200;

internal static class CommonWriter
{
    /// <summary>
    ///  writes index of annotations
    /// </summary>
    /// <param name="annotations"></param>
    /// <param name="jsonGenerator"></param>
    public static void WriteAnnotationReferences(IList<int> annotations, JsonGenerator jsonGenerator)
    {
        if (annotations == null)
        {
            return;
        }
        foreach (var annotation in annotations)
        {
            jsonGenerator.WriteNumber(annotation);
        }
    }

    /// <summary>
    ///  writes index of annotations
    /// </summary>
    /// <param name="annotations"></param>
    /// <param name="jsonGenerator"></param>
    /// <param name="specificDataSetStateIndex"></param>
    public static void WriteAnnotationReferences(IList<IAnnotation> annotations, JsonGenerator jsonGenerator, SpecificDataSetStateIndex specificDataSetStateIndex)
    {
        if (annotations == null)
        {
            return;
        }
        foreach (var annotation in annotations)
        {
            var annotationIndex = specificDataSetStateIndex.GetAnnotationIndex(annotation);
            jsonGenerator.WriteNumber(annotationIndex);
        }
    }

    public static void WriteMeasures(JsonGenerator jsonGenerator, IList<ComponentValue> componentValues)
    {
        if (componentValues == null)
        {
            return;
        }

        foreach (var attribute in componentValues)
        {
            if (attribute == null)
            {
                jsonGenerator.WriteNull();
                continue;
            }
            var attributeComponentValueType = attribute.ComponentValueType;
            switch (attributeComponentValueType)
            {
                case ComponentValue.ValueType.Null:
                    jsonGenerator.WriteNull();
                    break;
                case ComponentValue.ValueType.Position:
                    jsonGenerator.WriteNumber(attribute.Position);
                    break;
                case ComponentValue.ValueType.Array:
                    jsonGenerator.WriteStartArray();
                    foreach (var arrayValue in attribute.ArrayValues)
                    {
                        WriteMeasure(jsonGenerator, arrayValue, attribute.ScalarType);
                    }
                    jsonGenerator.WriteEndArray();
                    break;
                case ComponentValue.ValueType.MultiLingualText:
                    foreach (var text in attribute.MultiLingualValue)
                    {
                        jsonGenerator.WriteStartObject();
                        jsonGenerator.WriteStringField(text.Locale, text.Value);
                        jsonGenerator.WriteEndObject();
                    }
                    break;
                case ComponentValue.ValueType.ScalarValue:
                    WriteMeasure(jsonGenerator, attribute.ScalarValue, attribute.ScalarType);
                    break;
                case ComponentValue.ValueType.MultiLingualTextArray:
                    jsonGenerator.WriteStartArray();
                    foreach (var texts in attribute.MultiLingualValueArray)
                    {
                        foreach (var text in texts)
                        {
                            jsonGenerator.WriteStartObject();
                            jsonGenerator.WriteStringField(text.Locale, text.Value);
                            jsonGenerator.WriteEndObject();
                        }
                    }
                    jsonGenerator.WriteEndArray();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
    public static void WriteAttributes(JsonGenerator jsonGenerator, IList<ComponentValue> componentValues)
    {
        if (componentValues == null)
        {
            return;
        }

        var pendingNulls = 0;

        foreach (var attribute in componentValues)
        {
            if (attribute == null || attribute.ComponentValueType == ComponentValue.ValueType.Null)
            {
                // Delay writing nulls as they might be trailing and those should not be written
                pendingNulls++;
                continue;
            }

            // Write any pending nulls before writing this non null value
            for (var i = 0; i < pendingNulls; i++)
            {
                jsonGenerator.WriteNull();
            }

            pendingNulls = 0;

            switch (attribute.ComponentValueType)
            {
                case ComponentValue.ValueType.Position:
                    jsonGenerator.WriteNumber(attribute.Position);
                    break;
                case ComponentValue.ValueType.Array:
                    jsonGenerator.WriteStartArray();
                    foreach (var arrayValue in attribute.ArrayValues)
                    {
                        jsonGenerator.WriteString(arrayValue);
                    }
                    jsonGenerator.WriteEndArray();
                    break;
                case ComponentValue.ValueType.MultiLingualText:
                    foreach (var text in attribute.MultiLingualValue)
                    {
                        jsonGenerator.WriteStartObject();
                        jsonGenerator.WriteStringField(text.Locale, text.Value);
                        jsonGenerator.WriteEndObject();
                    }
                    break;
                case ComponentValue.ValueType.ScalarValue:
                    jsonGenerator.WriteString(attribute.ScalarValue);
                    break;
                case ComponentValue.ValueType.MultiLingualTextArray:
                    jsonGenerator.WriteStartArray();
                    foreach (var texts in attribute.MultiLingualValueArray)
                    {
                        foreach (var text in texts)
                        {
                            jsonGenerator.WriteStartObject();
                            jsonGenerator.WriteStringField(text.Locale, text.Value);
                            jsonGenerator.WriteEndObject();
                        }
                    }
                    jsonGenerator.WriteEndArray();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    private static void WriteMeasure(JsonGenerator jsonGenerator, string value, TextEnumType textType)
    {
        if (string.IsNullOrEmpty(value))
        {
            jsonGenerator.WriteNull();
            return;
        }
        switch (textType)
        {
            case TextEnumType.BigInteger:
            case TextEnumType.Decimal:
            case TextEnumType.Numeric:
                jsonGenerator.WriteValue(Convert.ToDecimal(value, CultureInfo.InvariantCulture));
                break;
            case TextEnumType.Integer:
                jsonGenerator.WriteValue(Convert.ToInt32(value, CultureInfo.InvariantCulture));
                break;
            case TextEnumType.Long:
            case TextEnumType.Count:
            case TextEnumType.InclusiveValueRange:
            case TextEnumType.ExclusiveValueRange:
            case TextEnumType.Incremental:
                jsonGenerator.WriteValue(Convert.ToInt64(value, CultureInfo.InvariantCulture));
                break;
            case TextEnumType.Short:
                jsonGenerator.WriteValue(Convert.ToInt16(value, CultureInfo.InvariantCulture));
                break;
            case TextEnumType.Float:
                jsonGenerator.WriteValue(Convert.ToSingle(value, CultureInfo.InvariantCulture));
                break;
            case TextEnumType.Double:
                if (string.Equals("inf", value, StringComparison.OrdinalIgnoreCase) 
                || string.Equals("NaN", value, StringComparison.OrdinalIgnoreCase)
                || string.Equals("-", value, StringComparison.OrdinalIgnoreCase))
                {
                    jsonGenerator.WriteValue(value);
                }
                else
                {
                    jsonGenerator.WriteValue(Convert.ToDouble(value, CultureInfo.InvariantCulture));
                }
                break;
            case TextEnumType.Boolean:
                jsonGenerator.WriteValue(Convert.ToBoolean(value, CultureInfo.InvariantCulture));
                break;
            default:
                jsonGenerator.WriteValue(value);
                break;
        }
    }


    /// <summary>
    /// Write a localized Text
    /// </summary>
    /// <param name="propertyName"></param>
    /// <param name="arrayPropertyName"></param>
    /// <param name="texts"></param>
    /// <param name="provideAtLeastOneItem"></param>
    /// <param name="jsonGenerator"></param>
    public static void WriteLocalizedText(string propertyName, string arrayPropertyName, IDictionary<CultureInfo, string> texts, JsonGenerator jsonGenerator, ITranslator translator, bool provideAtLeastOneItem = false)
    {
        if (texts == null || string.IsNullOrWhiteSpace(propertyName) || string.IsNullOrWhiteSpace(arrayPropertyName) || (texts.Count == 0 && !provideAtLeastOneItem))
        {
            return;
        }

        var translations = translator.GetSelectedTextInPreferredLanguages(texts, provideAtLeastOneItem);

        if (translations == null || !translations.Any())
        {
            return;
        }

        jsonGenerator.WriteStringField(propertyName, translations.First().Value);

        jsonGenerator.WriteObjectFieldStart(arrayPropertyName);

        foreach (var translation in translations)
        {
            jsonGenerator.WriteStringField(translation.Key, translation.Value);
        }

        jsonGenerator.WriteEndObject();
    }

    /// <summary>
    /// Write a Text with default language
    /// </summary>
    /// <param name="propertyName"></param>
    /// <param name="arrayPropertyName"></param>
    /// <param name="text"></param>
    /// <param name="jsonGenerator"></param>
    /// <param name="translator"></param>
    public static void WriteLocalizedText(string propertyName, string arrayPropertyName, string text, JsonGenerator jsonGenerator, ITranslator translator)
    {
        if (string.IsNullOrWhiteSpace(propertyName) || string.IsNullOrWhiteSpace(arrayPropertyName) || string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        jsonGenerator.WriteStringField(propertyName, text);
        jsonGenerator.WriteObjectFieldStart(arrayPropertyName);

        if (!string.IsNullOrEmpty(text))
        {
            jsonGenerator.WriteStringField(translator.DefaultLanguage.Name, text);
        }

        jsonGenerator.WriteEndObject();
    }
    /// <summary>
    /// Write a localized Text
    /// </summary>
    /// <param name="propertyName"></param>
    /// <param name="arrayPropertyName"></param>
    /// <param name="textTypeWrapper"></param>
    /// <param name="provideAtLeastOneItem"></param>
    /// <param name="jsonGenerator"></param>
    public static void WriteLocalizedText(string propertyName, string arrayPropertyName, IList<ITextTypeWrapper> textTypeWrapper, JsonGenerator jsonGenerator, ITranslator translator, bool provideAtLeastOneItem = false)
    {
        if (textTypeWrapper == null || string.IsNullOrWhiteSpace(propertyName) || string.IsNullOrWhiteSpace(arrayPropertyName) || (textTypeWrapper.Count == 0 && !provideAtLeastOneItem))
        {
            return;
        }

        var translations = translator.GetSelectedTextInPreferredLanguages(textTypeWrapper, provideAtLeastOneItem);

        if (translations == null || !translations.Any())
        {
            return;
        }

        jsonGenerator.WriteStringField(propertyName, translations.First().Value);


        jsonGenerator.WriteObjectFieldStart(arrayPropertyName);

        foreach (var text in translations)
        {
            jsonGenerator.WriteStringField(text.Locale, text.Value);
        }

        jsonGenerator.WriteEndObject();
    }

    public static JToken ParseMetaAsJson(string content)
    {
        if (string.IsNullOrEmpty(content))
        {
            return null;
        }

        try
        {
            return JToken.Parse("{" + content + "}");
        }
        catch
        {
            return null;
        }
    }

}