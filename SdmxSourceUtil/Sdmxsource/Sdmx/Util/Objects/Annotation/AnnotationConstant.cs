// -----------------------------------------------------------------------
// <copyright file="AnnotationConstant.cs" company="EUROSTAT">
//   Date Created : 2015-02-20
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtil.
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Util.Objects.Annotation
{
    /// <summary>
    ///     AnnotationConstant class
    /// </summary>
    public static class AnnotationConstant
    {
        /// <summary>
        ///     The code time dimension annotation title
        /// </summary>
        public const string CodeTimeDimensionTitle = "CODED_TIME_DIMENSION";
        /// <summary>
        /// Annotation contains reference to MSD in a Title
        /// </summary>
        public const string Metadata = "Metadata";
        /// <summary>
        /// Annotation contains reference to Hierarchical codelist in a Text
        /// </summary>
        public const string HCL_ANNOTATION_TYPE = "HIER_CONTEXT";
        /// <summary>
        /// Annotation for notifing that the structure is not compatible with the request
        /// </summary>
        public const string SdmxStandard = "SdmxStandard";
    }
}