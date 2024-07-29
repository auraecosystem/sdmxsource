// -----------------------------------------------------------------------
// <copyright file="SdmxDateCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base
{
    using System;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Util.Date;

    /// <summary>
    ///     The sdmx sdmxDate core.
    /// </summary>
    public class SdmxDateCore : ISdmxDate
    {
        /// <summary>
        ///     The _date.
        /// </summary>
        private readonly DateTime _date;

        /// <summary>
        ///     The _date in sdmx.
        /// </summary>
        private readonly string _dateInSdmx;

        /// <summary>
        ///     The _time format.
        /// </summary>
        private readonly TimeFormat _timeFormat;
        
        /// <summary>
        /// Date with offset
        /// </summary>
        private readonly DateTimeOffset _dateWithOffset;

        /// <summary>
        ///      The _isStartPeriod
        /// </summary>
        private readonly bool _isStartPeriod;

        /// <summary>
        ///   The Range Type
        /// </summary>
        private readonly RangeType _rangeType;

        /// <summary>
        /// The _duration.
        /// </summary>
        private TimeDuration _duration;

        /// <summary>
        ///  The _normalizedDateInSdmx
        /// </summary>
        private string _normalizedDateInSdmx;

        /// <summary>
        ///  The _periodEndDate
        /// </summary>
        private DateTime _periodEndDate;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxDateCore" /> class.
        /// </summary>
        /// <param name="date">
        ///     The sdmxDate.
        /// </param>
        /// <param name="timeFormat">
        ///     The time format.
        /// </param>
        /// ///
        /// <exception cref="ArgumentNullException">
        ///     Throws ArgumentNullException.
        /// </exception>
        public SdmxDateCore(DateTimeOffset date, TimeFormat timeFormat)
            : this(date, timeFormat, true, RangeType.Inclusive)
        {          
        }

        /// <summary>
        ///    Initializes a new instance of the <see cref="SdmxDateCore" /> class.
        /// </summary>
        /// <param name="dateWithOffset"></param>
        /// <param name="timeFormat"></param>
        /// <param name="isStartPeriod"></param>
        /// <param name="rangeType"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="SdmxNotImplementedException"></exception>
        protected SdmxDateCore(DateTimeOffset dateWithOffset, TimeFormat timeFormat, bool isStartPeriod, RangeType rangeType)
        {
            if(dateWithOffset == null)
            {
                throw new ArgumentNullException(nameof(dateWithOffset));
            }
            if (timeFormat == null)
            {
                throw new ArgumentNullException(nameof(timeFormat));
            }
           
            this._isStartPeriod = isStartPeriod;
            this._rangeType = rangeType;
            this._dateWithOffset = dateWithOffset;
            this._timeFormat = timeFormat;

            if (this._timeFormat.Equals(TimeFormat.TimeRange))
            {
                throw new SdmxNotImplementedException("Use a different constructor for Time Range");
            }

            this._dateInSdmx = DateUtil.FormatDate(dateWithOffset, timeFormat, isStartPeriod);
            this._date = dateWithOffset.Date;

            if (timeFormat.IsoDuration != null)
            {
                this._duration = TimeDuration.Parse(this._timeFormat.IsoDuration);
            }
        }
      
        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxDateCore" /> class.
        /// </summary>
        /// <param name="date">
        ///     The sdmxDate.
        /// </param>
        /// <param name="timeFormat">
        ///     The time format.
        /// </param>
        /// ///
        /// <exception cref="ArgumentNullException">
        ///     Throws ArgumentNullException.
        /// </exception>
        public SdmxDateCore(DateTime? date, TimeFormatEnumType timeFormat)
            :this(date, timeFormat, true, RangeType.Inclusive)
        {
            
        }

        /// <summary>
        ///    Initializes a new instance of the <see cref="SdmxDateCore" /> class.
        /// </summary>
        /// <param name="date"></param>
        /// <param name="timeFormat"></param>
        /// <param name="isStartPeriod"></param>
        /// <param name="rangeType"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="SdmxNotImplementedException"></exception>
        protected SdmxDateCore(DateTime? date, TimeFormatEnumType timeFormat, bool isStartPeriod, RangeType rangeType)
        {
            if (!date.HasValue)
            {
                throw new ArgumentNullException("date");
            }

            this._isStartPeriod = isStartPeriod;
            this._rangeType = rangeType;
            this._date = date.Value;
            this._timeFormat = TimeFormat.GetFromEnum(timeFormat);
            if (this._timeFormat == TimeFormat.TimeRange)
            {
                throw new SdmxNotImplementedException("Use a different constructor for Time Range");
            }

            this._dateInSdmx = DateUtil.FormatDate(date.Value, timeFormat);
            //this._dateWithOffset = new DateTimeOffset(this._date);
            this._dateWithOffset = new DateTimeOffset(DateTime.SpecifyKind(this._date.ToUniversalTime(), DateTimeKind.Utc));

            if (_timeFormat.IsoDuration != null)
            {
                this._duration = TimeDuration.Parse(_timeFormat.IsoDuration);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxDateCore" /> class.
        /// </summary>
        /// <param name="dateInSdmx">
        ///     The sdmxDate in sdmx.
        /// </param>
        public SdmxDateCore(string dateInSdmx) 
            : this(dateInSdmx, true, RangeType.Inclusive)
        {           
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxDateCore" /> class.
        /// </summary>
        /// <param name="dateInSdmx"></param>
        /// <param name="isStartPeriod"></param>
        /// <param name="rangeType"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public SdmxDateCore(string dateInSdmx, bool isStartPeriod, RangeType rangeType = RangeType.Inclusive)
        {
            if (dateInSdmx == null)
            {
                throw new ArgumentNullException("dateInSdmx");
            }

            this._timeFormat = DateUtil.GetTimeFormatOfDate(dateInSdmx);
            this._dateInSdmx = dateInSdmx;
            this._isStartPeriod = isStartPeriod;
            this._rangeType = rangeType;
            bool isStartOfPeriod = NeedsFirstMomentOfPeriod(this._rangeType, this._isStartPeriod);
            DateTimeOffsetDuration dateTimeOffsetDuration = DateUtil.FormatDateOffSetDuration(dateInSdmx, isStartOfPeriod);
            this._dateWithOffset = dateTimeOffsetDuration.Date;
            this._date = _dateWithOffset.DateTime;
            this._duration = dateTimeOffsetDuration.Duration;
        
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxDateCore" /> class.
        /// </summary>
        /// <param name="dateInSdmx">
        ///     The sdmxDate in sdmx.
        /// </param>
        public SdmxDateCore(object dateInSdmx) 
            :this(dateInSdmx, true, RangeType.Inclusive)
        {
            
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxDateCore" /> class.
        /// </summary>
        /// <param name="dateInSdmx">
        ///     The sdmxDate in sdmx.
        /// </param>
        /// <param name="isStartPeriod"></param>
        /// <param name="rangeType"></param>
        protected SdmxDateCore(object dateInSdmx, bool isStartPeriod, RangeType rangeType)
        {
            if (dateInSdmx == null)
            {
                throw new ArgumentNullException("dateInSdmx");
            }

            _isStartPeriod = isStartPeriod;
            _rangeType = rangeType;
            bool startPeriod = NeedsFirstMomentOfPeriod(this._rangeType, this._isStartPeriod);

            this._dateWithOffset = DateUtil.FormatDateWithOffSet(dateInSdmx, startPeriod);
            this._date = this._dateWithOffset.UtcDateTime;

            var dateStr = dateInSdmx as string;
            if (dateStr != null)
            {
                this._timeFormat = DateUtil.GetTimeFormatOfDate(dateStr);
                this._dateInSdmx = dateStr;
            }
            else if (dateInSdmx is DateTimeOffset)
            {
                this._timeFormat = TimeFormat.GetFromEnum(TimeFormatEnumType.DateTime);

                this._dateInSdmx = DateUtil.FormatDate((DateTimeOffset)dateInSdmx, TimeFormatEnumType.DateTime);
            }
            else if (dateInSdmx is DateTime)
            {
                this._timeFormat = TimeFormat.GetFromEnum(TimeFormatEnumType.DateTime);
                this._dateInSdmx = DateUtil.FormatDate((DateTime)dateInSdmx, TimeFormatEnumType.DateTime);
            }

            if(_timeFormat.IsoDuration != null)
            {
                this._duration = TimeDuration.Parse(this._timeFormat.IsoDuration);
            }
        }

        /// <summary>
        ///     Gets the sdmxDate.
        /// </summary>
        public virtual DateTime Date
        {
            get
            {
                return this._date;
            }
        }

        /// <summary>
        ///     Gets the sdmxDate in sdmx format.
        /// </summary>
        public virtual string DateInSdmxFormat
        {
            get
            {
                return this._dateInSdmx;
            }
        }

        /// <summary>
        ///     Gets the time format of sdmxDate.
        /// </summary>
        public virtual TimeFormat TimeFormatOfDate
        {
            get
            {
                return this._timeFormat;
            }
        }

        /// <summary>
        ///    Get the Is Start Period
        /// </summary>
        public bool IsStartPeriod 
        {
            get
            {
                return _isStartPeriod;
            }
        }

        /// <summary>
        /// Gets the Duration of the SDMX Date
        /// </summary>
        public TimeDuration Duration
        {
            get
            {
                if (this._duration.AsTimeSpan() == TimeSpan.Zero && this._timeFormat.IsoDuration != null)
                {
                    this._duration = TimeDuration.Parse(this._timeFormat.IsoDuration);
                }

                return this._duration;
            }
        }

        /// <summary>
        /// Gets the date with ISO 8601 compatible offset
        /// </summary>
        public DateTimeOffset DateWithOffset
        {
            get
            {
                return this._dateWithOffset;
            }
        }

        /// <summary>
        ///     The equals.
        /// </summary>
        /// <param name="obj">
        ///     The agencySchemeMutable.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool Equals(object obj)
        {
            var that = obj as ISdmxDate;
            if (that != null)
            {
                return that.DateInSdmxFormat.Equals(this.DateInSdmxFormat);
            }

            return false;
        }

        /// <summary>
        ///     The get hash code.
        /// </summary>
        /// <returns> The <see cref="int" /> . </returns>
        public override int GetHashCode()
        {
            return this._dateInSdmx.GetHashCode();
        }

        /// <summary>
        ///     The is later.
        /// </summary>
        /// <param name="sdmxDate">
        ///     The sdmxDate.
        /// </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public virtual bool IsLater(ISdmxDate sdmxDate)
        {
            var dateTime = this.Date;
            return sdmxDate != null && ((dateTime.Ticks / 10000) > (sdmxDate.Date.Ticks / 10000));
        }

        /// <summary>
        ///   Check if is earlier
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public virtual bool IsEarlier(ISdmxDate date)
        {
            return this.Date.TimeOfDay < date.Date.TimeOfDay;
        }

        /// <summary>
        ///  Convert time format to SdmxDate
        /// </summary>
        /// <param name="format"></param>
        /// <returns></returns>
        public ISdmxDate Convert(TimeFormat format)
        {
            if (this._timeFormat == format)
            {
                return this;
            }

            DateTimeOffset currentDate = this._dateWithOffset;
            return new SdmxDateCore(currentDate, format, IsStartPeriod, _rangeType);
        }

        /// <summary>
        ///  Gets First moment of period
        /// </summary>
        public DateTimeOffset FirstMomentOfPeriod => DateUtil.FormatDateOffSetDuration(_dateInSdmx).Date;

        /// <summary>
        ///  Gets the NormalizedDateInSdmxFormat
        /// </summary>
        public string NormalizedDateInSdmxFormat
        {
            get
            {
               
                if (_normalizedDateInSdmx == null)
                {
                    if (this._rangeType == RangeType.Exclusive)
                    {
                        var numberOfPeriods = _isStartPeriod ? 1 : -1;
                        _normalizedDateInSdmx = PeriodicityFactory.Create(_timeFormat).AddPeriod(FirstMomentOfPeriod, numberOfPeriods);
                    }
                    else
                    {
                        _normalizedDateInSdmx = _dateInSdmx;
                    }
                }

                return _normalizedDateInSdmx;
            }
        }

        /// <summary>
        ///  Gets the Range Type
        /// </summary>
        public RangeType RangeType => this._rangeType;

        /// <summary>
        ///  Gets the Last moment of period
        /// </summary>
        public DateTimeOffset LastMomentOfPeriod => DateUtil.FormatDateOffSetDuration(_dateInSdmx, false).Date;

        /// <summary>
        /// Returns date + duration - 1 second
        /// </summary>
        public DateTime PeriodEndDate =>
            this.Date
                .AddYears(Duration.Years)
                .AddMonths(Duration.Months)
                .AddDays(Duration.Days)
                .AddHours(Duration.Hours)
                .AddMinutes(Duration.Minutes)
                .AddSeconds(Duration.Seconds - 1);
       
        /// <summary>
        /// A SDMX Date for any period which falls on or after the first moment of the period and before or
        /// on the last moment of the period e.g. "Between 2005-01-01 and 2005-01-31"
        /// </summary>
        /// <param name="dateInSdmx">A valid SDMX Period which will be used as it is. The GetDate()
        /// and GetDateWithOffset() will point to the start of the period</param>
        /// <returns>The SdmxDate</returns>
        public static ISdmxDate AsExactPeriod(string dateInSdmx)
        {
            // Any data which falls on or after the first moment of the period and before or on the last moment of the period
            return new SdmxDateCore(dateInSdmx, true, RangeType.Exact);
        }


        /// <summary>
        /// A SDMX Date for any period on or after the first moment of the period e.g. "Greater than or equals to 2005-01-01".
        /// </summary>
        /// <param name="dateInSdmx">A valid SDMX Period which will be used as it is. The <see cref="ISdmxDate.Date"/> 
        /// and <see cref="ISdmxDate.DateWithOffset"/> will point to the start of the period.</param>
        /// <returns>The <see cref="ISdmxDate"/>.</returns>
        public static ISdmxDate AsInclusiveStartPeriod(string dateInSdmx)
        {
            // Any data on or after the first moment of the period
            return new SdmxDateCore(dateInSdmx, true, RangeType.Inclusive);
        }

        /// <summary>
        ///  A SDMX Date for any period on or before the last moment of the period e.g. "Less than or equals to 2005-01-31"
        /// </summary>
        /// <param name="dateInSdmx"> a valid SDMX Period which will be used as it is. The <see cref="ISdmxDate.Date"/>
        ///  and the <see cref="ISdmxDate.DateWithOffset"/> will point to the of the period
        /// </param>
        /// <returns> The <see cref="ISdmxDate"/></returns>
        public static ISdmxDate AsInclusiveEndPeriod(string dateInSdmx)
        {
            // Any data on or before the last moment of the period
            return new SdmxDateCore(dateInSdmx, false, RangeType.Inclusive);
        }

        /// <summary>
        /// Represents a SDMX Date for any period on or before the last moment of the period, e.g., 
        /// "Less than or equal to 2005-01-31".
        /// </summary>
        /// <param name="dateWithOffset">The period as date time with timezone offset.</param>
        /// <param name="timeFormat">The target time format / frequency, e.g., Annual, Monthly.</param>
        /// <returns>The SDMX Date.</returns>

        public static ISdmxDate AsInclusiveEndPeriod(DateTimeOffset dateWithOffset, TimeFormat timeFormat)
        {
            if (timeFormat.IsoDuration != null)
            {
                DateTimeOffset offsetDateTime = GetEndPeriodOffSet(dateWithOffset.Millisecond, timeFormat);
                return new SdmxDateCore(offsetDateTime, timeFormat, false, RangeType.Inclusive);
            }
            return new SdmxDateCore(dateWithOffset, timeFormat, false, RangeType.Inclusive);
        }

        private static DateTimeOffset GetEndPeriodOffSet(long epochMilli, TimeFormat timeFormat)
        {
            DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeMilliseconds(epochMilli);
            TimeDuration duration = TimeDuration.Parse(timeFormat.IsoDuration);

            return dateTimeOffset
                .AddYears(duration.Years)
                .AddMonths(duration.Months)
                .AddDays(duration.Days)
                .AddHours(duration.Hours)
                .AddMinutes(duration.Minutes)
                .AddSeconds(duration.Seconds - 1);
        }
      
        /// <summary>
        ///  A SDMX Date for any period before the first moment of the period e.g. "Less than 2005-01-01".
        /// </summary>
        /// <param name="dateInSdmx">A valid SDMX Period which will be used as it is. The <see cref="ISdmxDate.Date"/> 
        ///  and <see cref="ISdmxDate.DateWithOffset"/> will point to the start of the period.</param>
        /// <returns>The <see cref="ISdmxDate"/>.</returns>
        public static ISdmxDate AsExclusiveEndPeriod(string dateInSdmx)
        {
            // Any data before the first moment of the period
            return new SdmxDateCore(dateInSdmx, false, RangeType.Exclusive);
        }

        /// <summary>
        ///  A SDMX Date for any period after the last moment of the period e.g. "Greater than 2005-01-31"
        /// </summary>
        /// <param name="dateInSdmx">A valid SDMX Period which will be used as it is. The <see cref="ISdmxDate.Date"/> 
        ///  and <see cref="ISdmxDate.DateWithOffset"/> will point to the start of the period.</param>
        /// <returns>The <see cref="ISdmxDate"/>.</returns>
        public static ISdmxDate AsExclusiveStartPeriod(string dateInSdmx)
        {
            // Any data after the last moment of the period
            return new SdmxDateCore(dateInSdmx, true, RangeType.Exclusive);
        }

        /// <summary>
        /// Gets a value indicating whether we need to have the first or last moment of a period.
        /// </summary>
        /// <param name="rangeType">The range type.</param>
        /// <param name="isStartPeriod">A value indicating if this is a start period.</param>
        /// <returns>true if we need the first moment, else false.</returns>
        private bool NeedsFirstMomentOfPeriod(RangeType rangeType, bool isStartPeriod)
        {
            switch (rangeType)
            {
                case RangeType.Inclusive:
                    // isStartPeriod: true -> Greater Than or Equal To -> Any data on or after the first moment of the period
                    // isStartPeriod: false -> Less Than or Equal To -> Any data on or before the last moment of the period
                    return isStartPeriod;
                case RangeType.Exclusive:
                    // isStartPeriod: true -> Greater Than -> Any data after the first moment of the period
                    // isStartPeriod: false -> Less Than -> Any data before the last moment of the period
                    return !isStartPeriod;
                case RangeType.Exact:
                    if (!isStartPeriod)
                    {
                        throw new SdmxSemmanticException("Exact support only in start period");
                    }
                    return true;
                default:
                    return true;
            }
        }
       
    }
}