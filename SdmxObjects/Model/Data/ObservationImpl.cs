// -----------------------------------------------------------------------
// <copyright file="ObservationImpl.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The observation impl.
    /// </summary>
    public class ObservationImpl : IObservation
    {
        /// <summary>
        ///     The _annotations.
        /// </summary>
        private readonly IList<IAnnotation> annotations = new List<IAnnotation>();

        /// <summary>
        ///     The attribute map.
        /// </summary>
        private readonly IDictionary<string, IKeyValue> attributeMap =
            new Dictionary<string, IKeyValue>(StringComparer.Ordinal);

        /// <summary>
        ///     The attributes.
        /// </summary>
        private readonly IList<IKeyValue> attributes = new List<IKeyValue>();

        /// <summary>
        ///     The cross section value.
        /// </summary>
        private readonly IKeyValue crossSectionValue;

        /// <summary>
        ///     The is cross section.
        /// </summary>
        private readonly bool isCrossSection;

        /// <summary>
        ///     The obs time.
        /// </summary>
        private readonly string obsTime;

        /// <summary>
        ///     The obs value.
        /// </summary>
        private readonly string obsValue;

        /// <summary>
        /// The _series key
        /// </summary>
        private readonly IKeyable _seriesKey;

        /// <summary>
        ///     The date.
        /// </summary>
        private DateTime? date;

        /// <summary>
        ///     The time format.
        /// </summary>
        private TimeFormat timeFormat;

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservationImpl" /> class.
        /// </summary>
        /// <param name="seriesKey">The series key.</param>
        /// <param name="obsTime">The obs time 0.</param>
        /// <param name="obsValue">The obs value 1.</param>
        /// <param name="attributes">The attributes 2.</param>
        /// <param name="crossSectionValue">The cross section value 3.</param>
        /// <param name="annotations">The annotaions.</param>
        /// <exception cref="ArgumentException">Series Key can not be null</exception>
        public ObservationImpl(
            IKeyable seriesKey, 
            string obsTime, 
            string obsValue, 
            IList<IKeyValue> attributes, 
            IKeyValue crossSectionValue, 
            params IAnnotation[] annotations)
        {
            this._seriesKey = seriesKey;
            this.obsValue = obsValue;
            this.obsTime = obsTime;

            if (seriesKey == null)
            {
                throw new ArgumentException("Series Key can not be null");
            }

            if (attributes != null)
            {
                this.attributes = new List<IKeyValue>(attributes);

                foreach (IKeyValue currentKv in attributes)
                {
                    this.attributeMap.Add(currentKv.Concept, currentKv);
                }
            }

            if (annotations != null)
            {
                foreach (IAnnotation currentAnnotation in annotations)
                {
                    this.annotations.Add(currentAnnotation);
                }
            }

            this.crossSectionValue = crossSectionValue;
            this.isCrossSection = crossSectionValue != null;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservationImpl" /> class.
        /// </summary>
        /// <param name="seriesKey">The series key.</param>
        /// <param name="obsTime">The obs time 0.</param>
        /// <param name="obsValue">The obs value 1.</param>
        /// <param name="attributes">The attributes 2.</param>
        /// <param name="annotations">The annotations.</param>
        /// <exception cref="ArgumentException">
        /// Series Key can not be null
        /// or
        /// Observation for Key ' + seriesKey + ' does not specify the observation time
        /// or
        /// Observation for Key ' + seriesKey + ' does not specify the observation concept: 
        ///                     + seriesKey.CrossSectionConcept
        /// </exception>
        public ObservationImpl(
            IKeyable seriesKey, 
            string obsTime, 
            string obsValue, 
            IList<IKeyValue> attributes, 
            params IAnnotation[] annotations)
        {
            this.obsValue = obsValue;
            this._seriesKey = seriesKey;

            if (seriesKey == null)
            {
                throw new ArgumentException("Series Key can not be null");
            }

            if (!ObjectUtil.ValidString(obsTime))
            {
                if (seriesKey.TimeSeries)
                {
                    throw new ArgumentException(
                        "Observation for Key '" + seriesKey + "' does not specify the observation time");
                }

                throw new ArgumentException(
                    "Observation for Key '" + seriesKey + "' does not specify the observation concept: "
                    + seriesKey.CrossSectionConcept);
            }

            this.obsTime = obsTime;
            if (attributes != null)
            {
                this.attributes = new List<IKeyValue>(attributes);
                foreach (IKeyValue currentKv in attributes)
                {
                    this.attributeMap.Add(currentKv.Concept, currentKv);
                }
            }

            if (annotations != null)
            {
                foreach (IAnnotation currentAnnotation in annotations)
                {
                    this.annotations.Add(currentAnnotation);
                }
            }

            this.isCrossSection = false;
        }

        /// <summary>
        ///     Gets a value indicating annotations.
        /// </summary>
        public virtual IList<IAnnotation> Annotations
        {
            get
            {
                return new List<IAnnotation>(this.annotations);
            }
        }

        /// <summary>
        ///     Gets the attributes.
        /// </summary>
        public virtual IList<IKeyValue> Attributes
        {
            get
            {
                return new List<IKeyValue>(this.attributes);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether cross section.
        /// </summary>
        public virtual bool CrossSection
        {
            get
            {
                return this.isCrossSection;
            }
        }

        /// <summary>
        ///     Gets the cross sectional value.
        /// </summary>
        public virtual IKeyValue CrossSectionalValue
        {
            get
            {
                return this.crossSectionValue;
            }
        }

        /// <summary>
        ///     Gets the obs as time date.
        /// </summary>
        public virtual DateTime? ObsAsTimeDate
        {
            get
            {
                if (this.obsTime == null)
                {
                    return null;
                }

                return this.date ?? (this.date = DateUtil.FormatDate(this.obsTime, true)); // TODO: Copy paste
            }
        }

        /// <summary>
        ///     Gets the observation value.
        /// </summary>
        public virtual string ObservationValue
        {
            get
            {
                return this.obsValue;
            }
        }

        /// <summary>
        ///     Gets the obs time.
        /// </summary>
        public virtual string ObsTime
        {
            get
            {
                return this.obsTime;
            }
        }

        /// <summary>
        ///     Gets the obs time format.
        /// </summary>
        public virtual TimeFormat ObsTimeFormat
        {
            get
            {
                if (this.obsTime == null)
                {
                    return default(TimeFormat) /* was: null */;
                }

                return this.timeFormat ?? (this.timeFormat = DateUtil.GetTimeFormatOfDate(this.obsTime));
            }
        }

        /// <summary>
        /// Gets the parent series key for this observation.  The returned object can not be null.
        /// </summary>
        public virtual IKeyable SeriesKey
        {
            get
            {
                return this._seriesKey;
            }
        }

        /// <summary>
        ///     The compare to.
        /// </summary>
        /// <param name="other">
        ///     The other.
        /// </param>
        /// <returns>
        ///     The <see cref="int" /> .
        /// </returns>
        public virtual int CompareTo(IObservation other)
        {
            if (this.obsTime == null)
            {
                if (other.ObsTime == null)
                {
                    return 0;
                }

                return -1;
            }

            if (other.ObsTime == null)
            {
                return 1;
            }

            if (this.obsTime.Length == other.ObsTime.Length)
            {
                return string.CompareOrdinal(this.obsTime, other.ObsTime);
            }

            DateTime? obsAsTimeDate = this.ObsAsTimeDate;
            if (obsAsTimeDate != null)
            {
                return obsAsTimeDate.Value.CompareTo(other.ObsAsTimeDate);
            }

            return -1;
        }

        /// <summary>
        /// Determines whether the specified <see cref="System.Object" />, is equal to this instance.
        /// </summary>
        /// <param name="obj">The <see cref="System.Object" /> to compare with this instance.</param>
        /// <returns>
        ///   <c>true</c> if the specified <see cref="System.Object" /> is equal to this instance; otherwise, <c>false</c>.
        /// </returns>
        public override bool Equals(object obj)
        {
            return obj.ToString().Equals(this.ToString());
        }

        /// <summary>
        ///     The get attribute.
        /// </summary>
        /// <param name="concept">
        ///     The concept.
        /// </param>
        /// <returns>
        ///     The <see cref="IKeyValue" /> .
        /// </returns>
        public virtual IKeyValue GetAttribute(string concept)
        {
            return this.attributeMap[concept];
        }

        /// <summary>
        /// Returns a hash code for this instance.
        /// </summary>
        /// <returns>
        /// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
        /// </returns>
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        /// <summary>
        ///     The to string.
        /// </summary>
        /// <returns> The <see cref="string" /> . </returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            string concat = string.Empty;

            foreach (IKeyValue kv in this.attributes)
            {
                sb.Append(concat + kv.Concept + ":" + kv.Code);
                concat = ",";
            }

            if (this.isCrossSection)
            {
                return "Obs " + this.crossSectionValue.Concept + ":" + this.crossSectionValue.Code + " = "
                       + this.obsValue + " - Attributes : " + sb;
            }

            return "Obs " + this.obsTime + " = " + this.obsValue + " - Attributes : " + sb;
        }
    }
}