// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IErrorList.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Contains a list of error messages
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     Contains a list of error messages
    /// </summary>
    public interface IErrorList
    {
        #region Public Properties

        /// <summary>
        ///     Gets a copy of the list, the first in the list is the last error in the stack, the last item in the list is the
        ///     originating error message
        /// </summary>
        /// <value> </value>
        IList<string> ErrorMessage { get; }

        /// <summary>
        ///     Gets a value indicating whether the is just a warning
        /// </summary>
        /// <value> </value>
        bool Warning { get; }

        #endregion
    }
}