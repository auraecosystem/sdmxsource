// -----------------------------------------------------------------------
// <copyright file="GesmesKeyMap.cs" company="EUROSTAT">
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
                                _log.Error(errorMessage);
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
                                _log.Error(errorMessage);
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