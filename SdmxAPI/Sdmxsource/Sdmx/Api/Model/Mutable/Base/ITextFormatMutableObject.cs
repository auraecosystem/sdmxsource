// -----------------------------------------------------------------------
// <copyright file="ITextFormatMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Constants;

    #endregion

    /// <summary>
    ///     The TextFormatMutableObject interface.
    /// </summary>
    public interface ITextFormatMutableObject : IMutableObject
    {
        /// <summary>
        ///     Gets or sets the decimals.
        /// </summary>
        long? Decimals { get; set; }

        /// <summary>
        ///     Gets or sets the end value.
        /// </summary>
        decimal? EndValue { get; set; }

        /// <summary>
        ///     Gets or sets the interval.
        /// </summary>
        decimal? Interval { get; set; }

        /// <summary>
        ///     Gets or sets the max length.
        /// </summary>
        long? MaxLength { get; set; }

        /// <summary>
        ///     Gets or sets the max value.
        /// </summary>
        decimal? MaxValue { get; set; }

        /// <summary>
        ///     Gets or sets the min length.
        /// </summary>
        long? MinLength { get; set; }

        /// <summary>
        ///     Gets or sets the min value.
        /// </summary>
        decimal? MinValue { get; set; }

        /// <summary>
        ///     Gets or sets the multi lingual.
        /// </summary>
        TertiaryBool Multilingual { get; set; }

        /// <summary>
        ///     Gets or sets the pattern.
        /// </summary>
        string Pattern { get; set; }

        /// <summary>
        ///     Gets or sets the sequence.
        /// </summary>
        TertiaryBool Sequence { get; set; }

        /// <summary>
        ///     Gets or sets the start value.
        /// </summary>
        decimal? StartValue { get; set; }

        /// <summary>
        ///     Gets or sets the text type.
        /// </summary>
        TextType TextType { get; set; }

        /// <summary>
        ///     Gets or sets the time interval.
        /// </summary>
        string TimeInterval { get; set; }
    }
}