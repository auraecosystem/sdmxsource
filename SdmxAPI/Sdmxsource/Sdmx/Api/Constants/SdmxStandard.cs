// -----------------------------------------------------------------------
// <copyright file="SdmxStandard.cs" company="EUROSTAT">
//   Date Created : 2023-3-7
//   Copyright (c) 2023 by the European Union. 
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

using System;
using System.Collections.Generic;
using System.Text;

namespace Org.Sdmxsource.Sdmx.Api.Constants
{
    /// <summary>
    /// This enumeration contains only the SDMX standard versions. Not specific version of various formats.
    /// </summary>
    public enum SdmxStandard
    {
        /// <summary>
        ///     Null value; Can be used to check if the value is not set;
        /// </summary>
        Null = 0,

        /// <summary>
        ///     SDMX v1.0
        /// </summary>
        VersionOne,

        /// <summary>
        ///     SDMX v2.0
        /// </summary>
        VersionTwo,

        /// <summary>
        ///     SDMX v2.1
        /// </summary>
        VersionTwoPointOne,

        /// <summary>
        ///     SDMX Version 3.0.0
        /// </summary>
        VersionThree
    }
}
