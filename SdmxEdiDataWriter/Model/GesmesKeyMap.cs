// -----------------------------------------------------------------------
// <copyright file="GesmesKeyMap.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxEdiParser.
//     SdmxEdiParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxEdiParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxEdiParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Estat.Sri.SdmxEdiDataWriter.Model
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Util.Objects;

    /// <summary>
    ///     Holds the position of a dimension in an ARR based on the order they appear in the DSD.
    /// </summary>
    internal class GesmesKeyMap : Dictionary<string, int>
    {
        /// <summary>
        ///     The log
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(GesmesKeyMap));

        /// <summary>
        ///     The DSD
        /// </summary>
        private readonly IDataStructureObject _keyFamily;

        /// <summary>
        ///     Initializes a new instance of the <see cref="GesmesKeyMap" /> class.
        /// </summary>
        /// <param name="keyFamily">
        ///     The key family.
        /// </param>
        public GesmesKeyMap(IDataStructureObject keyFamily)
            : base(StringComparer.Ordinal)
        {
            this._keyFamily = keyFamily;
            var dimensions = new List<IDimension>(this._keyFamily.DimensionList.Dimensions);
            dimensions.Sort(
                (x, y) =>
                    {
                        if (Equals(x, y))
                        {
                            return 0;
                        }

                        if (x.TimeDimension == y.TimeDimension && x.FrequencyDimension == y.FrequencyDimension)
                        {
                            return x.CompareTo(y);
                        }

                        // time dimension is always last
                        if (x.TimeDimension)
                        {
                            if (y.TimeDimension)
                            {
                                var errorMessage = string.Format(
                                    CultureInfo.InvariantCulture, 
                                    "Two TimeDimensions {0} {1}", 
                                    x, 
                                    y);
                                _log.Debug(errorMessage);
                                throw new SdmxSemmanticException(errorMessage);
                            }

                            return 1;
                        }

                        if (y.TimeDimension)
                        {
                            return -1;
                        }

                        // freq dimension is always first
                        if (x.FrequencyDimension)
                        {
                            if (y.FrequencyDimension)
                            {
                                var errorMessage = string.Format(
                                    CultureInfo.InvariantCulture, 
                                    "Two Frequencies {0} {1}", 
                                    x, 
                                    y);
                                _log.Debug(errorMessage);
                                throw new SdmxSemmanticException(errorMessage);
                            }

                            return -1;
                        }

                        if (y.FrequencyDimension)
                        {
                            return 1;
                        }

                        return x.CompareTo(y);
                    });
            for (int i = 0; i < dimensions.Count; i++)
            {
                IDimension dimension = dimensions[i];
                string conceptId = ConceptRefUtil.GetConceptId(dimension.ConceptRef);
                if (!dimension.TimeDimension)
                {
                    this.Add(conceptId, i);
                }
            }
        }
    }
}