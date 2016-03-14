// -----------------------------------------------------------------------
// <copyright file="ComplexVersionReferenceCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference.Complex
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference.Complex;

    #endregion

    /// <summary>
    ///     The complex annotation reference.
    /// </summary>
    [Serializable]
    public class ComplexVersionReferenceCore : IComplexVersionReference
    {
        /// <summary>
        ///     The return latest.
        /// </summary>
        private readonly TertiaryBool _returnLatest = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);

        /// <summary>
        ///     The valid from.
        /// </summary>
        private readonly ITimeRange _validFrom;

        /// <summary>
        ///     The valid to.
        /// </summary>
        private readonly ITimeRange _validTo;

        /// <summary>
        ///     The version.
        /// </summary>
        private readonly string _version;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ComplexVersionReferenceCore" /> class.
        /// </summary>
        /// <param name="returnLatest">
        ///     The return latest.
        /// </param>
        /// <param name="version">
        ///     The version.
        /// </param>
        /// <param name="validFrom">
        ///     The valid from.
        /// </param>
        /// <param name="validTo">
        ///     The valid to.
        /// </param>
        public ComplexVersionReferenceCore(
            TertiaryBool returnLatest, 
            string version, 
            ITimeRange validFrom, 
            ITimeRange validTo)
        {
            if (returnLatest != null)
            {
                this._returnLatest = returnLatest;
            }

            this._version = version;
            this._validFrom = validFrom;
            this._validTo = validTo;
        }

        /// <summary>
        ///     Gets the is return latest.
        /// </summary>
        public virtual TertiaryBool IsReturnLatest
        {
            get
            {
                return this._returnLatest;
            }
        }

        /// <summary>
        ///     Gets the version.
        /// </summary>
        public virtual string Version
        {
            get
            {
                return this._version;
            }
        }

        /// <summary>
        ///     Gets the version valid from.
        /// </summary>
        public virtual ITimeRange VersionValidFrom
        {
            get
            {
                return this._validFrom;
            }
        }

        /// <summary>
        ///     Gets the version valid to.
        /// </summary>
        public virtual ITimeRange VersionValidTo
        {
            get
            {
                return this._validTo;
            }
        }
    }
}