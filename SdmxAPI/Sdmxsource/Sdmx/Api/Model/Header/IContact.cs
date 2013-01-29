// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IContact.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Contact contains contact information
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Header
{
    #region Using directives

    using System.Collections.Generic;

    #endregion

    /// <summary>
    ///     Contact contains contact information
    /// </summary>
    public interface IContact
    {
        #region Public Properties

        /// <summary>
        ///     Gets the departments.
        /// </summary>
        IDictionary<string, string> Departments { get; }

        /// <summary>
        ///     Gets the email.
        /// </summary>
        IList<string> Email { get; }

        /// <summary>
        ///     Gets the fax.
        /// </summary>
        IList<string> Fax { get; }

        /// <summary>
        ///     Gets the name.
        /// </summary>
        IDictionary<string, string> Name { get; }

        /// <summary>
        ///     Gets the role.
        /// </summary>
        IDictionary<string, string> Role { get; }

        /// <summary>
        ///     Gets the telephone.
        /// </summary>
        IList<string> Telephone { get; }

        /// <summary>
        ///     Gets the uri.
        /// </summary>
        IList<string> Uri { get; }

        /// <summary>
        ///     Gets the x 400.
        /// </summary>
        IList<string> X400 { get; }

        #endregion
    }
}