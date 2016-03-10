// -----------------------------------------------------------------------
// <copyright file="AnnotationSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Util.Objects;

    /// <summary>
    ///     AnnotationSuperObject
    /// </summary>
    public class AnnotationSuperObject : IAnnotationSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="AnnotationSuperObject" /> class.
        /// </summary>
        /// <param name="annotation">The annotation.</param>
        public AnnotationSuperObject(IAnnotation annotation)
        {
            Title = annotation.Title;
            Url = annotation.Uri;
            Type = annotation.Type;
            Texts = LocaleUtil.BuildLocalMap(annotation.Text);
        }

        public string Text { get; private set; }

        public IDictionary<CultureInfo, string> Texts { get; private set; }

        public string Title { get; private set; }

        public string Type { get; private set; }

        public Uri Url { get; private set; }

        public string GetText(CultureInfo locale)
        {
            return Title;
        }
    }
}