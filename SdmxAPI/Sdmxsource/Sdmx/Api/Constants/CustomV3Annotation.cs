// -----------------------------------------------------------------------
// <copyright file="CustomV3Annotations.cs" company="EUROSTAT">
//   Date Created : 2025-09-16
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
namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    using System;
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    public enum CustomV3AnnotationEnumType
    {
        /// <summary>
        ///  The Dataflow is not final
        /// </summary>
        NonFinalDataflow,

        /// <summary>
        ///  The Category Scheme is not final
        /// </summary>
        NonFinalCategoryScheme
    }

    public class CustomV3Annotation : BaseConstantType<CustomV3AnnotationEnumType>
    {
        private string _type;
        private string _title;

        private static readonly Dictionary<CustomV3AnnotationEnumType, CustomV3Annotation> Instances =
            new()
            {
                { CustomV3AnnotationEnumType.NonFinalDataflow,
                    new CustomV3Annotation(
                        CustomV3AnnotationEnumType.NonFinalDataflow,
                        "NonFinalDataflow",
                        null)
                },
                { CustomV3AnnotationEnumType.NonFinalCategoryScheme,
                    new CustomV3Annotation(
                        CustomV3AnnotationEnumType.NonFinalCategoryScheme,
                        "NonFinalCategoryScheme",
                        null)
                },
            };

        private CustomV3Annotation(CustomV3AnnotationEnumType enumType, string type, string title)
            : base(enumType) 
        {
            this._title = title;
            this._type = type;
        }

        /// <summary>
        ///  Get the Type
        /// </summary>
        public string Type => _type;

        /// <summary>
        ///  Get the Title
        /// </summary>
        public string Title => _title;

        /// <summary>
        ///     Gets the values.
        /// </summary>
        public static IEnumerable<CustomV3Annotation> Values
        {
            get
            {
                return Instances.Values;
            }
        }

        public static CustomV3Annotation FromAnnotation(IAnnotation annotation)
        {
            if (annotation == null)
            {
                throw new ArgumentNullException(nameof(annotation));
            }

            if (!string.IsNullOrEmpty(annotation.Type))
            {              
                foreach (CustomV3Annotation customAnnotation in Values)
                {
                    if (annotation.Type.Equals(customAnnotation.Type))
                    {
                        return customAnnotation;
                    }
                }
            }
            else if (!string.IsNullOrEmpty(annotation.Title))
            {               
                foreach (CustomV3Annotation customAnnotation in Values)
                {
                    if (annotation.Title.Equals(customAnnotation.Title))
                    {
                        return customAnnotation;
                    }
                }
            }

            return null;
        }

        public static bool IsCustomAnnotation(IAnnotation annotation)
        {
            return FromAnnotation(annotation) != null;
        }

        /// <summary>
        ///     Gets the instance of <see cref="CustomV3Annotation" /> mapped to <paramref name="enumType" />
        /// </summary>
        /// <param name="enumType">
        ///     The <c>enum</c> type
        /// </param>
        /// <returns>
        ///     the instance of <see cref="CustomV3Annotation" /> mapped to <paramref name="enumType" />
        /// </returns>
        public static CustomV3Annotation GetFromEnum(CustomV3AnnotationEnumType enumType)
        {
            CustomV3Annotation output;
            if (Instances.TryGetValue(enumType, out output))
            {
                return output;
            }

            return null;
        }
    }

}