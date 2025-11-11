// -----------------------------------------------------------------------
// <copyright file="GesmesArrayCell.cs" company="EUROSTAT">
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
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

using Org.Sdmxsource.Sdmx.EdiParser.Constants;
using Org.Sdmxsource.Sdmx.EdiParser.Helper;
using Org.Sdmxsource.Sdmx.Util.Date;

namespace Estat.Sri.SdmxEdiDataWriter.Model
{
    /// <summary>
    ///     This class holds a series GESMES/TS array
    /// </summary>
    internal class GesmesArrayCell
    {
        /// <summary>
        ///     Colon separator
        /// </summary>
        private static readonly string _separatorColon = EdiConstants.Colon.ToString(CultureInfo.InvariantCulture);

        /// <summary>
        ///     Holds the ARR++ with dimensions
        /// </summary>
        private readonly StringBuilder _arrKeys = new StringBuilder();

        /// <summary>
        ///     The dimension values
        /// </summary>
        private readonly string[] _dimensionValues;

        /// <summary>
        ///     The dimension position inside the ARR segment
        /// </summary>
        private readonly GesmesKeyMap _map;

        /// <summary>
        ///     The observations {time period, value, status, confidentiality, pre-break} list
        /// </summary>
        private readonly List<GesmesObservation> _observations = new List<GesmesObservation>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="GesmesArrayCell" /> class.
        /// </summary>
        /// <param name="map">
        ///     The dimension position inside the ARR segment
        /// </param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="map" /> is null
        /// </exception>
        public GesmesArrayCell(GesmesKeyMap map)
        {
            if (map == null)
            {
                throw new ArgumentNullException("map");
            }

            _map = map;

            _dimensionValues = new string[map.Count];
            Observation = new GesmesObservation();
        }

        /// <summary>
        ///     Gets the dimension values
        /// </summary>
        public string[] DimensionValues
        {
            get
            {
                return _dimensionValues;
            }
        }

        /// <summary>
        ///     Gets the frequency.
        /// </summary>
        public string Frequency
        {
            get
            {
                return _dimensionValues.Length > 0 ? _dimensionValues[0] : null;
            }
        }

        /// <summary>
        ///     Gets the GESMES Observation
        /// </summary>
        public GesmesObservation Observation { get; private set; }

        /// <summary>
        ///     Gets or sets the time format for single observation.
        /// </summary>
        public string TimeFormat { get; set; }

        /// <summary>
        ///     Gets or sets the time format for time range.
        /// </summary>
        public string TimeFormatRange { get; set; }

        /// <summary>
        ///     Add dimension value
        /// </summary>
        /// <param name="dimension">
        ///     The dimension id/conceptRef
        /// </param>
        /// <param name="value">
        ///     The dimension value
        /// </param>
        public void AddDimensionValue(string dimension, string value)
        {
            int pos;
            if (_map.TryGetValue(dimension, out pos))
            {
                _dimensionValues[pos] = value;
            }
        }

        /// <summary>
        ///     Clear keys and observation
        /// </summary>
        public void Clear()
        {
            for (int i = 0; i < _dimensionValues.Length; i++)
            {
                _dimensionValues[i] = null;
            }

            TimeFormat = null;
            TimeFormatRange = null;
            _arrKeys.Length = 0;
            ClearObservation();
            _observations.Clear();
        }

        /// <summary>
        ///     Clear observation
        /// </summary>
        public void ClearObservation()
        {
            Observation = new GesmesObservation();
        }

        /// <summary>
        ///     Add new observation. The current is added to an internal list and then cleared.
        /// </summary>
        public void PushObservation()
        {
            _observations.Add(Observation);
            ClearObservation();
        }

        /// <summary>
        ///     Streams the dimensions and OBS to ARR series segment
        /// </summary>
        /// <param name="gesmesWriter">
        ///     The GESMES Writer.
        /// </param>
        public void StreamToGesmes(TextWriter gesmesWriter)
        {
            WriteArrKeys(gesmesWriter);
            gesmesWriter.Write(Observation.TimePeriod);
            gesmesWriter.Write(_separatorColon);
            gesmesWriter.Write(TimeFormat);
            Observation.StreamToGesmes(gesmesWriter, _separatorColon);
            gesmesWriter.WriteLine(EdiConstants.EndTag);
        }

        /// <summary>
        ///     Streams the dimensions and observation to ARR series segment
        /// </summary>
        /// <param name="gesmesWriter">
        ///     The GESMES Writer.
        /// </param>
        /// <param name="gesmes">
        ///     The GESMES period
        /// </param>
        public void StreamToGesmesTimeRange(TextWriter gesmesWriter, GesmesPeriod gesmes)
        {
            if (_observations.Count == 0)
            {
                throw new InvalidOperationException(
                    " PushObservation must be used to add observations to ToTimeRangeArray");
            }

            WriteArrKeys(gesmesWriter);
            _observations.Sort(
                (observation, observation1) => observation.TimePeriodValue.CompareTo(observation1.TimePeriodValue));

            string minTimePeriod = _observations[0].TimePeriod;
            string maxTimePeriod = _observations[_observations.Count - 1].TimePeriod;

            gesmesWriter.Write(minTimePeriod);
            gesmesWriter.Write(maxTimePeriod);

            gesmesWriter.Write(_separatorColon);

            gesmesWriter.Write(TimeFormatRange);

            string plusSeparator = EdiConstants.Plus.ToString(CultureInfo.InvariantCulture);
            string prefixSeparator = EdiConstants.Colon.ToString(CultureInfo.InvariantCulture);
            int lastperiod = _observations[0].TimePeriodValue;

            for (int i = 0; i < _observations.Count; i++)
            {
                GesmesObservation observation = _observations[i];
                int diff = gesmes.Diff(observation.TimePeriodValue, lastperiod);
                if (diff > 1)
                {
                    gesmesWriter.Write(new string(EdiConstants.Plus[0], diff - 1));
                }

                lastperiod = observation.TimePeriodValue;
                observation.StreamToGesmes(gesmesWriter, prefixSeparator);
                prefixSeparator = plusSeparator;
            }

            gesmesWriter.WriteLine(EdiConstants.EndTag);
        }

        /// <summary>
        ///     Optionally build and write the <see cref="_arrKeys" /> to <paramref name="gesmesWriter" />
        /// </summary>
        /// <param name="gesmesWriter">
        ///     The GESMES writer
        /// </param>
        private void WriteArrKeys(TextWriter gesmesWriter)
        {
            if (_arrKeys.Length == 0)
            {
                GesmesHelper.StartSegment(_arrKeys, EdiConstants.ArrTag)
                    .Append(EdiConstants.Plus)
                    .Append(string.Join(_separatorColon, _dimensionValues));
                _arrKeys.Append(_separatorColon);
            }

            gesmesWriter.Write(_arrKeys);
        }
    }
}