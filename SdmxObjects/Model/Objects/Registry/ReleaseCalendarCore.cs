// -----------------------------------------------------------------------
// <copyright file="ReleaseCalendarCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry
{
    using System;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The release calendar core.
    /// </summary>
    [Serializable]
    public class ReleaseCalendarCore : SdmxStructureCore, IReleaseCalendar
    {
        /// <summary>
        ///     The offset.
        /// </summary>
        private readonly string offset;

        /// <summary>
        ///     The periodicity.
        /// </summary>
        private readonly string periodicity;

        /// <summary>
        ///     The tolerance.
        /// </summary>
        private readonly string tolerance;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReleaseCalendarCore" /> class.
        /// </summary>
        /// <param name="mutable">
        ///     The mutable.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public ReleaseCalendarCore(IReleaseCalendarMutableObject mutable, IContentConstraintObject parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ReleaseCalendar), parent)
        {
            if (mutable != null)
            {
                this.offset = mutable.Offset;
                this.periodicity = mutable.Periodicity;
                this.tolerance = mutable.Tolerance;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReleaseCalendarCore" /> class.
        /// </summary>
        /// <param name="releaseCalendarType">
        ///     The release calendar type.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        public ReleaseCalendarCore(ReleaseCalendarType releaseCalendarType, IContentConstraintObject parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ReleaseCalendar), parent)
        {
            this.offset = releaseCalendarType.Offset;
            this.periodicity = releaseCalendarType.Periodicity;
            this.tolerance = releaseCalendarType.Tolerance;
        }

        /// <summary>
        ///     Gets the offset.
        /// </summary>
        public virtual string Offset
        {
            get
            {
                return this.offset;
            }
        }

        /// <summary>
        ///     Gets the periodicity.
        /// </summary>
        public virtual string Periodicity
        {
            get
            {
                return this.periodicity;
            }
        }

        /// <summary>
        ///     Gets the tolerance.
        /// </summary>
        public virtual string Tolerance
        {
            get
            {
                return this.tolerance;
            }
        }

        /// <summary>
        ///     The create mutable object.
        /// </summary>
        /// <returns> The <see cref="IReleaseCalendarMutableObject" /> . </returns>
        public virtual IReleaseCalendarMutableObject CreateMutableObject()
        {
            return new ReleaseCalendarMutableCore(this);
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                var that = (IReleaseCalendar)sdmxObject;
                if (!ObjectUtil.Equivalent(this.offset, that.Offset))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(this.periodicity, that.Periodicity))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(this.tolerance, that.Tolerance))
                {
                    return false;
                }

                return true;
            }

            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECT                 //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}