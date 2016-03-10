// -----------------------------------------------------------------------
// <copyright file="ReleaseCalendarMutableCore.cs" company="EUROSTAT">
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
    ///     The release calendar mutable core.
    /// </summary>
    [Serializable]
    public class ReleaseCalendarMutableCore : MutableCore, IReleaseCalendarMutableObject
    {
        /// <summary>
        ///     The offset.
        /// </summary>
        private string offset;

        /// <summary>
        ///     The periodicity.
        /// </summary>
        private string periodicity;

        /// <summary>
        ///     The tolerance.
        /// </summary>
        private string tolerance;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReleaseCalendarMutableCore" /> class.
        /// </summary>
        public ReleaseCalendarMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ReleaseCalendar))
        {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM IMMUTABLE OBJECT                 //////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReleaseCalendarMutableCore" /> class.
        /// </summary>
        /// <param name="immutable">
        ///     The immutable.
        /// </param>
        public ReleaseCalendarMutableCore(IReleaseCalendar immutable)
            : base(immutable)
        {
            this.periodicity = immutable.Periodicity;
            this.offset = immutable.Offset;
            this.tolerance = immutable.Tolerance;
        }

        /// <summary>
        ///     Gets or sets the offset.
        /// </summary>
        public virtual string Offset
        {
            get
            {
                return this.offset;
            }

            set
            {
                this.offset = value;
            }
        }

        /// <summary>
        ///     Gets or sets the periodicity.
        /// </summary>
        public virtual string Periodicity
        {
            get
            {
                return this.periodicity;
            }

            set
            {
                this.periodicity = value;
            }
        }

        /// <summary>
        ///     Gets or sets the tolerance.
        /// </summary>
        public virtual string Tolerance
        {
            get
            {
                return this.tolerance;
            }

            set
            {
                this.tolerance = value;
            }
        }
    }
}