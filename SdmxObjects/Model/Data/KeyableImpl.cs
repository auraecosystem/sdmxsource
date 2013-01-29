// --------------------------------------------------------------------------------------------------------------------
// <copyright file="KeyableImpl.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The keyable impl.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Util.Date;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///   The keyable impl.
    /// </summary>
    public class KeyableImpl : IKeyable
    {
        #region Fields

        /// <summary>
        ///   The _attribute map.
        /// </summary>
        private readonly IDictionary<string, IKeyValue> _attributeMap;

        /// <summary>
        ///   The _attributes.
        /// </summary>
        private readonly IList<IKeyValue> _attributes;

        /// <summary>
        ///   The _cross section concept.
        /// </summary>
        private readonly string _crossSectionConcept;

        /// <summary>
        ///   The _group name.
        /// </summary>
        private readonly string _groupName;

        /// <summary>
        ///   The _is time series.
        /// </summary>
        private readonly bool _isTimeSeries;

        /// <summary>
        ///   The _key.
        /// </summary>
        private readonly IList<IKeyValue> _key;

        /// <summary>
        ///   The _key map.
        /// </summary>
        private readonly IDictionary<string, string> _keyMap;

        /// <summary>
        ///   The _obs time.
        /// </summary>
        private readonly string _obsTime;

        /// <summary>
        ///   The _series.
        /// </summary>
        private readonly bool _series;

        /// <summary>
        ///   The _time format.
        /// </summary>
        private readonly TimeFormat _timeFormat;

        /// <summary>
        ///   The _date.
        /// </summary>
        private DateTime? _date;

        /// <summary>
        ///   The _shot code.
        /// </summary>
        private string _shotCode;

        /// <summary>
        ///   The _unique id.
        /// </summary>
        private string _uniqueId; // Generated on equals/hashcode

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyableImpl"/> class.
        /// </summary>
        /// <param name="key0">
        /// The key 0. 
        /// </param>
        /// <param name="attributes1">
        /// The attributes 1. 
        /// </param>
        /// <param name="timeFormat2">
        /// The time format 2. 
        /// </param>
        /// <param name="crossSectionConcept3">
        /// The cross section concept 3. 
        /// </param>
        /// <param name="obsTime4">
        /// The obs time 4. 
        /// </param>
        /// <exception cref="ValidationException">
        /// Throws Validate exception.
        /// </exception>
        public KeyableImpl(
            IList<IKeyValue> key0, 
            IList<IKeyValue> attributes1, 
            TimeFormat timeFormat2, 
            string crossSectionConcept3, 
            string obsTime4)
            : this(key0, attributes1, null, timeFormat2)
        {
            this._isTimeSeries = false;
            this._crossSectionConcept = crossSectionConcept3;
            this._obsTime = obsTime4;
            if (obsTime4 == null)
            {
                throw new ValidationException("Cross sectional dataset missing time value for key : " + this);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyableImpl"/> class.
        /// </summary>
        /// <param name="key0">
        /// The key 0. 
        /// </param>
        /// <param name="attributes1">
        /// The attributes 1. 
        /// </param>
        /// <param name="timeFormat2">
        /// The time format 2. 
        /// </param>
        public KeyableImpl(IList<IKeyValue> key0, IList<IKeyValue> attributes1, TimeFormat timeFormat2)
            : this(key0, attributes1, null, timeFormat2)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyableImpl"/> class.
        /// </summary>
        /// <param name="key0">
        /// The key 0. 
        /// </param>
        /// <param name="attributes1">
        /// The attributes 1. 
        /// </param>
        /// <param name="groupName2">
        /// The group name 2. 
        /// </param>
        public KeyableImpl(IList<IKeyValue> key0, IList<IKeyValue> attributes1, string groupName2)
            : this(key0, attributes1, groupName2, default(TimeFormat))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyableImpl"/> class.
        /// </summary>
        /// <param name="key0">
        /// The key 0. 
        /// </param>
        /// <param name="attributes1">
        /// The attributes 1. 
        /// </param>
        /// <param name="groupName2">
        /// The group name 2. 
        /// </param>
        /// <param name="timeFormat3">
        /// The time format 3. 
        /// </param>
        public KeyableImpl(
            IList<IKeyValue> key0, IList<IKeyValue> attributes1, string groupName2, TimeFormat timeFormat3)
        {
            this._attributes = new List<IKeyValue>();
            this._key = new List<IKeyValue>();
            this._attributeMap = new Dictionary<string, IKeyValue>();
            this._keyMap = new Dictionary<string, string>();
            this._isTimeSeries = true;
            this._series = string.IsNullOrWhiteSpace(groupName2);

            if (attributes1 != null)
            {
                this._attributes = attributes1;

                foreach (IKeyValue currentKv in attributes1)
                {
                    this._attributeMap.Add(currentKv.Concept, currentKv);
                }
            }

            if (key0 != null)
            {
                this._key = key0;
                foreach (IKeyValue currentKv4 in key0)
                {
                    this._keyMap.Add(currentKv4.Concept, currentKv4.Code);
                }
            }

            this._groupName = groupName2;
            this._timeFormat = timeFormat3;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets the attributes.
        /// </summary>
        public virtual IList<IKeyValue> Attributes
        {
            get
            {
                return new List<IKeyValue>(this._attributes);
            }
        }

        /// <summary>
        ///   Gets the cross section concept.
        /// </summary>
        public virtual string CrossSectionConcept
        {
            get
            {
                return this._crossSectionConcept;
            }
        }

        /// <summary>
        ///   Gets the group name.
        /// </summary>
        public virtual string GroupName
        {
            get
            {
                return this._groupName;
            }
        }

        /// <summary>
        ///   Gets the key.
        /// </summary>
        public virtual IList<IKeyValue> Key
        {
            get
            {
                return new List<IKeyValue>(this._key);
            }
        }

        /// <summary>
        ///   Gets the obs as time date.
        /// </summary>
        public virtual DateTime? ObsAsTimeDate
        {
            get
            {
                if (this._isTimeSeries)
                {
                    return null;
                }

                return this._date ?? (this._date = DateUtil.FormatDate(this._obsTime));
            }
        }

        /// <summary>
        ///   Gets the obs time.
        /// </summary>
        public virtual string ObsTime
        {
            get
            {
                return this._obsTime;
            }
        }

        /// <summary>
        ///   Gets a value indicating whether series.
        /// </summary>
        public virtual bool Series
        {
            get
            {
                return this._series;
            }
        }

        /// <summary>
        ///   Gets the short code.
        /// </summary>
        public virtual string ShortCode
        {
            get
            {
                if (this._shotCode == null)
                {
                    this.GenerateUniqueId();
                }

                return this._shotCode;
            }
        }

        /// <summary>
        ///   Gets the time format.
        /// </summary>
        public virtual TimeFormat TimeFormat
        {
            get
            {
                return this._timeFormat;
            }
        }

        /// <summary>
        ///   Gets a value indicating whether time series.
        /// </summary>
        public virtual bool TimeSeries
        {
            get
            {
                return this._isTimeSeries;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The equals.
        /// </summary>
        /// <param name="obj">
        /// The obj. 
        /// </param>
        /// <returns>
        /// The <see cref="bool"/> . 
        /// </returns>
        public override bool Equals(object obj)
        {
            if (obj == this)
            {
                return true;
            }

            if (obj is KeyableImpl)
            {
                if (this._uniqueId == null)
                {
                    this.GenerateUniqueId();
                }

                var that = (KeyableImpl)obj;
                if (that._uniqueId == null)
                {
                    that.GenerateUniqueId();
                }

                return this._uniqueId.Equals(that._uniqueId);
            }

            return false;
        }

        /// <summary>
        /// The get attribute.
        /// </summary>
        /// <param name="concept">
        /// The concept. 
        /// </param>
        /// <returns>
        /// The <see cref="IKeyValue"/> . 
        /// </returns>
        public virtual IKeyValue GetAttribute(string concept)
        {
            return this._attributeMap[concept];
        }

        /// <summary>
        ///   The get hash code.
        /// </summary>
        /// <returns> The <see cref="int" /> . </returns>
        public override int GetHashCode()
        {
            if (this._uniqueId == null)
            {
                this.GenerateUniqueId();
            }

            return this._uniqueId.GetHashCode();
        }

        /// <summary>
        /// The get key value.
        /// </summary>
        /// <param name="dimensionId">
        /// The dimension id. 
        /// </param>
        /// <returns>
        /// The <see cref="string"/> . 
        /// </returns>
        public virtual string GetKeyValue(string dimensionId)
        {
            return this._keyMap[dimensionId];
        }

        /// <summary>
        ///   The to string.
        /// </summary>
        /// <returns> The <see cref="string" /> . </returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            if (this._series)
            {
                sb.Append("Series : \n");
            }
            else
            {
                sb.Append("Group : " + this._groupName + " \n");
            }

            string concat = string.Empty;

            foreach (IKeyValue kv in this._key)
            {
                sb.Append(concat);
                sb.Append(kv.Concept);
                sb.Append(":");
                sb.Append(kv.Code);
                concat = ",";
            }

            if (!this._isTimeSeries)
            {
                sb.Append(concat);
                sb.Append(this.ObsTime);
            }

            return "Key " + sb;
        }

        #endregion

        #region Methods

        /// <summary>
        ///   The generate unique id.
        /// </summary>
        private void GenerateUniqueId()
        {
            this._shotCode = string.Empty;
            string concat = string.Empty;
            var sb = new StringBuilder();

            foreach (IKeyValue kv in this.Key)
            {
                this._shotCode += concat + kv.Code;
                concat = ":";
                sb.Append(kv.Concept + concat + kv.Code);
            }

            foreach (IKeyValue kv0 in this.Attributes)
            {
                sb.Append(kv0.Concept + concat + kv0.Code);
            }

            sb.Append(this._series);
            if (this._groupName != null)
            {
                sb.Append(this._groupName);
            }

            this._uniqueId = sb.ToString();
        }

        #endregion
    }
}