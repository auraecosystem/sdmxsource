/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/
/**
 * 
 */

using System;
using System.Collections.Generic;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.Sdmxsource.Util;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    /// <summary>
    /// AnnotableSuperBeanImpl
    /// </summary>
    public abstract class AnnotableSuperBeanImpl : SuperObject, IAnnotableSuperObject
    {
        private static long serialVersionUID = 1L;

        private readonly IDictionary<string, IAnnotationSuperObject> annotationByType =
            new Dictionary<string, IAnnotationSuperObject>();

        private readonly ISet<IAnnotationSuperObject> annotations = new HashSet<IAnnotationSuperObject>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotableSuperBeanImpl"/> class.
        /// </summary>
        /// <param name="annotableType">Type of the annotable.</param>
        public AnnotableSuperBeanImpl(IAnnotableObject annotableType) : base(annotableType)
        {
            if (annotableType != null && annotableType.Annotations != null)
            {
                foreach (var item in annotableType.Annotations)
                {
                    var annotation = new AnnotationSuperBeanImpl(item);
                    annotations.Add(annotation);
                    if (ObjectUtil.ValidString(annotation.Type))
                    {
                        annotationByType.Add(annotation.Type, annotation);
                    }
                }
            }
        }

        public ISet<IAnnotationSuperObject> GetAnnotationByTitle(string title)
        {
            ISet<IAnnotationSuperObject> returnSet = new HashSet<IAnnotationSuperObject>();
            if (HasAnnotations())
            {
                foreach (var annotation in annotations)
                {
                    if (annotation.Title != null && annotation.Title.Equals(title))
                    {
                        returnSet.Add(annotation);
                    }
                }
            }
            return returnSet;
        }

        public IAnnotationSuperObject GetAnnotationByType(string type)
        {
            return annotationByType[type];
        }

        public ISet<IAnnotationSuperObject> GetAnnotationByUrl(Uri url)
        {
            ISet<IAnnotationSuperObject> returnSet = new HashSet<IAnnotationSuperObject>();
            if (HasAnnotations())
            {
                foreach (var annotation in annotations)
                {
                    if (annotation.Url != null && annotation.Url.ToString().Equals(url))
                    {
                        returnSet.Add(annotation);
                    }
                }
            }
            return returnSet;
        }

        public ISet<IAnnotationSuperObject> Annotations
        {
            get { return new HashSet<IAnnotationSuperObject>(annotations); }
        }

        public bool HasAnnotations()
        {
            return annotations != null && annotations.Count > 0;
        }
    }
}