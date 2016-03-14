// -----------------------------------------------------------------------
// <copyright file="AnnotableMutableSuperObject.cs" company="EUROSTAT">
//   Date Created : 2016-03-10
//   Copyright (c) 2009, 2016 by the European Commission, represented by Eurostat.   All rights reserved.
// Licensed under the EUPL, Version 1.1 or – as soon they
// will be approved by the European Commission - subsequent
// versions of the EUPL (the "Licence");
// You may not use this work except in compliance with the
// Licence.
// You may obtain a copy of the Licence at:
// https://joinup.ec.europa.eu/software/page/eupl 
// Unless required by applicable law or agreed to in
// writing, software distributed under the Licence is
// distributed on an "AS IS" basis,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
// express or implied.
// See the Licence for the specific language governing
// permissions and limitations under the Licence.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    /// <summary>
    ///  The AnnotableMutableSuperObject class
    /// </summary>
    public abstract class AnnotableMutableSuperObject : IAnnotableMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotableMutableSuperObject" /> class.
        /// </summary>
        /// <param name="superBean">The super bean.</param>
        public AnnotableMutableSuperObject(IAnnotableSuperObject superBean)
        {
            if (superBean.Annotations != null)
            {
                this.Annotations = new HashSet<IAnnotationMutableSuperObject>();
                foreach (var annotation in superBean.Annotations)
                {
                    this.Annotations.Add(new AnnotationMutableSuperObject(annotation));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotableMutableSuperObject" /> class.
        /// </summary>
        /// <param name="superBean">The super bean.</param>
        public AnnotableMutableSuperObject(IAnnotableObject superBean)
        {
            if (superBean.Annotations != null)
            {
                this.Annotations = new HashSet<IAnnotationMutableSuperObject>();
                foreach (var annotationSuperObject in superBean.Annotations)
                {
                    this.Annotations.Add(new AnnotationMutableSuperObject(annotationSuperObject));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotableMutableSuperObject" /> class.
        /// </summary>
        public AnnotableMutableSuperObject()
        {
        }

        /// <summary>
        /// Gets a list of annotations that exist for this Annotable Object
        /// </summary>
        public ISet<IAnnotationMutableSuperObject> Annotations { get; private set; }
    }
}