// --------------------------------------------------------------------------------------------------------------------
// <copyright file="EmailValidation.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The email validation.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Util.Email
{
    using System;
    using System.Text.RegularExpressions;

    /// <summary>
    /// The email validation.
    /// </summary>
    public class EmailValidation
    {
        #region Static Fields

        /// <summary>
        /// The e-mail validator
        /// </summary>
        private static readonly Regex _regex = new Regex("^.+@.+\\.[a-z]+$", RegexOptions.IgnoreCase);

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The validate email.
        /// </summary>
        /// <param name="email">
        /// The email.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        public static bool ValidateEmail(string email)
        {
            if (email == null)
            {
                // Null is not a valid e-mail address
                return false;
            }

            // Define what comprises a legal e-mail address
            return _regex.IsMatch(email);
        }

        #endregion
    }
}