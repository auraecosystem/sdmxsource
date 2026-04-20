// -----------------------------------------------------------------------
// <copyright file="StaxAnnotableWriterUtilV3.cs" company="EUROSTAT">
//   Date Created : 2023-06-08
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

using System.Collections.Generic;
    using System.Linq;
using Io.Sdmx.Format.Ml.Constant;
using Io.Sdmx.Utils.Core.Xml;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Util;

namespace Io.Sdmx.Format.Ml.Engine.Structure.Writer.V3.Util
{
    public class StaxAnnotableWriterUtilV3
    {
        public static void WriteObject(IAnnotableObject IannotableObject, StaxWriter writer)
        {
            WriteAnnotations(IannotableObject.Annotations, writer);
        }

        public static void WriteObject(IMaintainableObject maint, StaxWriter writer)
        {
            IList<IAnnotation> annotations = maint.Annotations;
            AddSdmx3Annotation(maint, annotations);
            WriteAnnotations(annotations, writer);
        }

        public static void WriteAnnotations(IList<IAnnotation> annotations, StaxWriter writer)
        {
            if (ObjectUtil.ValidCollection(annotations))
            {
                writer.WriteStartElement(SdmxNamespace.GetFromEnum(SdmxNamespaceEnumType.Common3).Namespace, "Annotations");
                foreach (IAnnotation annotation in annotations)
                {
                    WriteAnnotation(annotation, writer);
                }
                writer.WriteEndElement();
            }
        }

        private static void WriteAnnotation(IAnnotation IannotationObject, StaxWriter writer)
        {
            writer.WriteStartElement(SdmxNamespace.GetFromEnum(SdmxNamespaceEnumType.Common3).Namespace, "Annotation");
            writer.WriteAttribute("id", IannotationObject.Id);
            writer.WriteElement(SdmxNamespace.GetFromEnum(SdmxNamespaceEnumType.Common3).Namespace, "AnnotationTitle", IannotationObject.Title);
            writer.WriteElement(SdmxNamespace.GetFromEnum(SdmxNamespaceEnumType.Common3).Namespace, "AnnotationType", IannotationObject.Type);
            if (IannotationObject.Uri != null)
            {
                writer.WriteElement(SdmxNamespace.GetFromEnum(SdmxNamespaceEnumType.Common3).Namespace, "AnnotationURL", IannotationObject.Uri.ToString());
            }
            StaxTextWriterUtilV3.WriteTextTypes(IannotationObject.Text, writer, "AnnotationText");
            writer.WriteEndElement();
        }

        private static void AddSdmx3Annotation(IMaintainableObject maint, IList<IAnnotation> annotations)
        {
            var hasType = maint.HasAnnotationType(CustomV3Annotation.GetFromEnum(CustomV3AnnotationEnumType.NonFinalArtefact).Type);

            if (!maint.IsFixedVersion && VersionableUtil.IsValid2XOnly(maint.Version)
                    && !maint.Annotations.Any(ann=>(CustomV3Annotation.GetFromEnum(CustomV3AnnotationEnumType.NonFinalArtefact).Type).Equals(ann.Type)))
            {
                IAnnotationMutableObject nonFinalAnnotation = new AnnotationMutableCore();
                nonFinalAnnotation.Type = CustomV3Annotation.GetFromEnum(CustomV3AnnotationEnumType.NonFinalArtefact).Type;
                if (maint.IsFinal.IsTrue)
                {
                    nonFinalAnnotation.AddText("en", "false");
                }
                else
                {
                    nonFinalAnnotation.AddText("en", "true");
                }
                annotations.Add(new AnnotationObjectCore(nonFinalAnnotation, maint));
            }
        }
    }
}