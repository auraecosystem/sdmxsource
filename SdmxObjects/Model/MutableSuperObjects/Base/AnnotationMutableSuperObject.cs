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
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base
{
    /// <summary>
    /// AnnotationMutableSuperObject
    /// </summary>
    public class AnnotationMutableSuperObject : IAnnotationMutableSuperObject
    {
        private List<ITextTypeWrapperMutableObject> texts;


        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationMutableSuperObject"/> class.
        /// </summary>
        /// <param name="annotation">The annotation.</param>
        public AnnotationMutableSuperObject(IAnnotationSuperObject annotation)
        {
            Title = annotation.Title;
            if (annotation.Url != null)
            {
                Url = annotation.Url;
            }
            Type = annotation.Type;
            //HACK This is a hack
//		if(annotation.getTexts() != null) {
//			for (TextTypeWrapper currentTextType : annotation.getTexts()) {
//				this.texts.add(new TextTypeWrapperMutableBeanImpl(currentTextType));
//			}
//		}
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationMutableSuperObject"/> class.
        /// </summary>
        /// <param name="annotation">The annotation.</param>
        public AnnotationMutableSuperObject(IAnnotation annotation)
        {
            Title = annotation.Title;
            if (annotation.Uri != null)
            {
                Url = annotation.Uri;
            }
            Type = annotation.Type;
            if (annotation.Text != null)
            {
                Texts = new List<ITextTypeWrapperMutableObject>();
                foreach (var text in annotation.Text)
                {
                    Texts.Add(new TextTypeWrapperMutableCore(text));
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationMutableSuperObject"/> class.
        /// </summary>
        public AnnotationMutableSuperObject()
        {
        }

        public IList<ITextTypeWrapperMutableObject> Texts { get; private set; }
        public string Title { get; private set; }
        public string Type { get; private set; }
        public Uri Url { get; private set; }
    }
}