// -----------------------------------------------------------------------
// <copyright file="ReferencePeriodMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The reference period mutable core.
    /// </summary>
    [Serializable]
    public class ReferencePeriodMutableCore : MutableCore, IReferencePeriodMutableObject
    {
        /// <summary>
        ///     The _end time.
        /// </summary>
        private DateTime? _endTime;

        /// <summary>
        ///     The _start time.
        /// </summary>
        private DateTime? _startTime;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReferencePeriodMutableCore" /> class.
        /// </summary>
        public ReferencePeriodMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ReferencePeriod))
        {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM IMMUTABLE OBJECT                 //////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReferencePeriodMutableCore" /> class.
        /// </summary>
        /// <param name="immutable">
        ///     The immutable.
        /// </param>
        public ReferencePeriodMutableCore(IReferencePeriod immutable)
            : base(immutable)
        {
            if (immutable.StartTime != null)
            {
                this._startTime = immutable.StartTime.Date;
            }

            if (immutable.EndTime != null)
            {
                this._endTime = immutable.EndTime.Date;
            }
        }

        /// <summary>
        ///     Gets or sets the end time.
        /// </summary>
        public virtual DateTime? EndTime
        {
            get
            {
                return this._endTime;
            }

            set
            {
                this._endTime = value;
            }
        }

        /// <summary>
        ///     Gets or sets the start time.
        /// </summary>
        public virtual DateTime? StartTime
        {
            get
            {
                return this._startTime;
            }

            set
            {
                this._startTime = value;
            }
        }
    }
}