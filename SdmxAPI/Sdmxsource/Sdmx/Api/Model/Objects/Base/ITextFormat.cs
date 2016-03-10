// -----------------------------------------------------------------------
// <copyright file="ITextFormat.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;

    #endregion

    /// <summary>
    ///     ITextFormat gives information about the restrictions on a text value
    /// </summary>
    public interface ITextFormat : ISdmxObject
    {
        /// <summary>
        ///     Gets the number of decimal places, if the type is number
        ///     <p />
        ///     If null, then interpret as N/A
        /// </summary>
        /// <value> </value>
        long? Decimals { get; }

        /// <summary>
        ///     Gets the latest end time the value can take -
        /// </summary>
        /// <value> null if not defined </value>
        ISdmxDate EndTime { get; }

        /// <summary>
        ///     Gets the end value of text field that the value must take
        ///     <p />
        ///     If null, then interpret as N/A
        /// </summary>
        /// <value> </value>
        decimal? EndValue { get; }

        /// <summary>
        ///     Gets the interval of for the text values, this is typical given if isInterval() is true
        ///     <p />
        ///     If null, then interpret as N/A
        /// </summary>
        /// <value> </value>
        decimal? Interval { get; }

        /// <summary>
        ///     Gets the maximum length of text field that the value must take
        ///     <p />
        ///     If null, then interpret as N/A
        /// </summary>
        /// <value> </value>
        long? MaxLength { get; }

        /// <summary>
        ///     Gets the maximum value that the numerical value must take
        ///     <p />
        ///     If null, then interpret as N/A
        /// </summary>
        /// <value> </value>
        decimal? MaxValue { get; }

        /// <summary>
        ///     Gets the minimum length of text field that the value must take
        ///     <p />
        ///     If null, then interpret as N/A
        /// </summary>
        /// <value> </value>
        long? MinLength { get; }

        /// <summary>
        ///     Gets the maximum value that the numerical value must take
        ///     <p />
        ///     If null, then interpret as N/A
        /// </summary>
        /// <value> </value>
        decimal? MinValue { get; }

        /// <summary>
        ///     Gets the is multi lingual.
        /// </summary>
        TertiaryBool Multilingual { get; }

        /// <summary>
        ///     Gets the pattern that the reported value must adhere to
        /// </summary>
        /// <value> </value>
        string Pattern { get; }

        /// <summary>
        /// Gets whether the values are intended to be ordered, and it may work in combination with the interval attribute
        /// If null, then interpret as N/A
        /// </summary>
        /// <value>
        /// The sequence
        /// </value>
        TertiaryBool Sequence { get; }

        /// <summary>
        ///     Gets the earliest start time the value can take -
        /// </summary>
        /// <value> null if not defined </value>
        ISdmxDate StartTime { get; }

        /// <summary>
        ///     Gets the start value of text field that the value must take
        ///     <p />
        ///     If null, then interpret as N/A
        /// </summary>
        /// <value> </value>
        decimal? StartValue { get; }

        /// <summary>
        ///     Gets the type the values the text value can take
        /// </summary>
        /// <value> null if not defined </value>
        TextType TextType { get; }

        /// <summary>
        ///     Gets the interval of for the text values, this is typically given if isInterval() is true
        ///     <p />
        ///     If null, then interpret as N/A
        /// </summary>
        /// <value> </value>
        string TimeInterval { get; }
    }
}