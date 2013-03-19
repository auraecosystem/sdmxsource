// -----------------------------------------------------------------------
// <copyright file="IFooterMessage.cs" company="">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    /// <summary>
    /// Provides extra detail on close, used to inform users of things such as truncated messages, or errors while processing.
    /// </summary>
    public interface IFooterMessage
    {
        /// <summary>
        /// Mandatory Field - use to describe the error/warning
        /// </summary>
        string Code { get; }

        /// <summary>
        /// Optional - describes severity of problem
        /// </summary>
        Severity Severity { get; }

        /// <summary>
        /// Any text associated with the footer, there must be at least one text message
        /// </summary>
        IList<ITextTypeWrapper> FooterText { get; }
    }
}
