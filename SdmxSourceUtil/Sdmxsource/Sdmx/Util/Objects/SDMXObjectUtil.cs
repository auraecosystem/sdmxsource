// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SDMXObjectUtil.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The sdmx object util.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Objects
{
    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    /// The sdmx object util.
    /// </summary>
    public class SdmxObjectUtil
    {
        #region Static Fields

        /// <summary>
        /// The _false value.
        /// </summary>
        private static readonly TertiaryBool _falseValue = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.False);

        /// <summary>
        /// The _true value.
        /// </summary>
        private static readonly TertiaryBool _trueValue = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.True);

        /// <summary>
        /// The _unset value.
        /// </summary>
        private static readonly TertiaryBool _unsetValue = TertiaryBool.GetFromEnum(TertiaryBoolEnumType.Unset);

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Create tertiary from the specified <paramref name="isSet"/> and <paramref name="valueRen"/>
        /// </summary>
        /// <param name="isSet">
        /// The is set.
        /// </param>
        /// <param name="valueRen">
        /// The value.
        /// </param>
        /// <returns>
        /// The <see cref="TertiaryBool"/>.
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
        /// Create tertiary from the specified  and <paramref name="valueRen"/>
        /// </summary>
        /// <param name="valueRen">
        /// The value.
        /// </param>
        /// <returns>
        /// The corresponding <see cref="TertiaryBool"/> if <paramref name="valueRen"/> is not null; otherwise <see cref="TertiaryBoolEnumType.Unset"/>.
        /// </returns>
        public static TertiaryBool CreateTertiary(bool? valueRen)
        {
            if (!valueRen.HasValue)
            {
                return _unsetValue;
            }

            return valueRen.Value ? _trueValue : _falseValue;
        }

        #endregion
    }
}