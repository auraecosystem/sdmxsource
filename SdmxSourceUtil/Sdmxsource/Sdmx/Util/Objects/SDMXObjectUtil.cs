// -----------------------------------------------------------------------
// <copyright file="SDMXObjectUtil.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Util.Objects
{
    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    ///     The sdmx object util.
    /// </summary>
    public class SdmxObjectUtil
    {
        /// <summary>
        ///     The _false value.
        /// </summary>
        private static readonly TertiaryBool _falseValue = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.False);

        /// <summary>
        ///     The _true value.
        /// </summary>
        private static readonly TertiaryBool _trueValue = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.True);

        /// <summary>
        ///     The _unset value.
        /// </summary>
        private static readonly TertiaryBool _unsetValue = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);

        /// <summary>
        ///     Create tertiary from the specified <paramref name="isSet" /> and <paramref name="valueRen" />
        /// </summary>
        /// <param name="isSet">
        ///     The is set.
        /// </param>
        /// <param name="valueRen">
        ///     The value.
        /// </param>
        /// <returns>
        ///     The <see cref="TertiaryBool" />.
        /// </returns>
        public static TertiaryBool CreateTertiary(bool isSet, bool valueRen)
        {
            if (!isSet)
            {
                return _unsetValue;
            }

            return valueRen ? _trueValue : _falseValue;
        }

        /// <summary>
        ///     Create tertiary from the specified  and <paramref name="valueRen" />
        /// </summary>
        /// <param name="valueRen">
        ///     The value.
        /// </param>
        /// <returns>
        ///     The corresponding <see cref="TertiaryBool" /> if <paramref name="valueRen" /> is not null; otherwise
        ///     <see cref="TertiaryBoolEnumType.Unset" />.
        /// </returns>
        public static TertiaryBool CreateTertiary(bool? valueRen)
        {
            if (!valueRen.HasValue)
            {
                return _unsetValue;
            }

            return valueRen.Value ? _trueValue : _falseValue;
        }
    }
}