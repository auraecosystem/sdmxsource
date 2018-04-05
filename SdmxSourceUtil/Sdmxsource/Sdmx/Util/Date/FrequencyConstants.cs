// -----------------------------------------------------------------------
// <copyright file="FrequencyConstants.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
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
namespace Org.Sdmxsource.Sdmx.Util.Date
{
    /// <summary>
    ///     This class contains constants for Frequency CL_FREQ codes and prefixes
    /// </summary>
    public static class FrequencyConstants
    {
        /// <summary>
        ///     The biannual.
        /// </summary>
        public const char Biannual = 'S';

        /// <summary>
        ///     The null.
        /// </summary>
        public const char Null = '\0';

        /// <summary>
        ///     The quarterly.
        /// </summary>
        public const char Quarterly = 'Q';

        /// <summary>
        ///     The tri annual.
        /// </summary>
        public const char TriAnnual = 'T';

        /// <summary>
        ///     The weekly.
        /// </summary>
        public const char Weekly = 'W';

        /// <summary>
        /// Reporting day
        /// </summary>
        public const char ReportingDay = 'D';

        /// <summary>
        /// Reporting month
        /// </summary>
        public const char ReportingMonth = 'M';

        /// <summary>
        /// Reporting year
        /// </summary>
        public const char ReportingYear = 'A';
    }
}