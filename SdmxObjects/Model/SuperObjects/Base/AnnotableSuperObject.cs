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
using System.Linq;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.Sdmxsource.Util;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    /// <summary>
    /// AnnotableSuperObject
    /// </summary>
    public abstract class AnnotableSuperObject : SuperObject, IAnnotableSuperObject
    {
        private readonly IDictionary<string, IAnnotationSuperObject> annotationByType =
            new Dictionary<string, IAnnotationSuperObject>();


        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotableSuperObject"/> class.
        /// </summary>
        /// <param name="annotableType">Type of the annotable.</param>
        public AnnotableSuperObject(IAnnotableObject annotableType) : base(annotableType)
        {
            if (annotableType != null && annotableType.Annotations != null)
            {
                Annotations = new HashSet<IAnnotationSuperObject>();
                foreach (var item in annotableType.Annotations)
                {
                    var annotation = new AnnotationSuperObject(item);
                    Annotations.Add(annotation);
                    if (ObjectUtil.ValidString(annotation.Type))
                    {
                        // TODO FIXME
                        // it is possible for annotations to have the same type
                        // so the original line of code
                        //annotationByType.Add(annotation.Type, annotation);
                        // throws a  "An item with the same key has already been added."
                        //if there are annotations with the same type
                        annotationByType[annotation.Type] = annotation;
                    }
                }
            }
        }

        public ISet<IAnnotationSuperObject> GetAnnotationByTitle(string title)
        {
            ISet<IAnnotationSuperObject> returnSet = new HashSet<IAnnotationSuperObject>();
            if (HasAnnotations())
            {
                foreach (var annotation in Annotations)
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
                foreach (
                    var annotation in
                        Annotations.Where(
                            annotation => annotation.Url != null && annotation.Url.ToString().Equals(url.ToString())))
                {
                    returnSet.Add(annotation);
                }
            }
            return returnSet;
        }

        public ISet<IAnnotationSuperObject> Annotations { get; set; }
        

        public bool HasAnnotations()
        {
            return Annotations != null && Annotations.Count > 0;
        }
    }
}