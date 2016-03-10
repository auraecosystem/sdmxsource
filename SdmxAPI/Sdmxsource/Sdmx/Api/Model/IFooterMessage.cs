// -----------------------------------------------------------------------
// <copyright file="IFooterMessage.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    ///     Provides extra detail on close, used to inform users of things such as truncated messages, or errors while
    ///     processing.
    /// </summary>
    public interface IFooterMessage
    {
        /// <summary>
        ///     Gets the code. Mandatory Field - use to describe the error/warning
        /// </summary>
        string Code { get; }

        /// <summary>
        ///     Gets the footer text. Any text associated with the footer, there must be at least one text message
        /// </summary>
        IList<ITextTypeWrapper> FooterText { get; }

        /// <summary>
        ///     Gets the severity. Optional - describes severity of problem
        /// </summary>
        Severity Severity { get; }
    }
}