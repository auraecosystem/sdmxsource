// -----------------------------------------------------------------------
// <copyright file="MaintainableUtil.cs" company="EUROSTAT">
//   Date Created : 2026-06-08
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
namespace Io.Sdmx.Utils.Sdmx.Structure
{
    using System.Collections.Generic;
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util;

    public class MaintainableUtil
    {

        private MaintainableUtil() 
        {
        }

        public static void CheckForNonFinalAnnotation(IMaintainableMutableObject maint)
        {
            if (VersionableUtil.IsValid2XOnly(maint.Version))
            {
                var nonFinalAnnotation = maint.Annotations
                    .FirstOrDefault(ann => CustomV3Annotation.GetFromEnum(CustomV3AnnotationEnumType.NonFinalArtefact).Type.Equals(ann.Type));

                if (nonFinalAnnotation != null)
                {
                    string annotationValue = nonFinalAnnotation.Text[0].Value;

                    if (annotationValue.Equals("false"))
                    {
                        maint.FinalStructure = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.True);
                    }
                    else if (annotationValue.Equals("true"))
                    {
                        maint.FinalStructure = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.False);
                    }

                    // Avoid saving annotation since final flag is already set
                    maint.Annotations.Remove(nonFinalAnnotation);
                }
            }
        }


        public static void AddSdmx3Annotation(IMaintainableObject maint, IList<IAnnotation> annotations)
        {
            if (!maint.IsFixedVersion && VersionableUtil.IsValid2XOnly(maint.Version)
                    && !maint.Annotations.Any(ann => CustomV3Annotation.GetFromEnum(CustomV3AnnotationEnumType.NonFinalArtefact).Type.Equals(ann.Type)))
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