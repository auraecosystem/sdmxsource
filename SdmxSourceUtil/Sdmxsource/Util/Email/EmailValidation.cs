// -----------------------------------------------------------------------
// <copyright file="EmailValidation.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxSourceUtil.
// 
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Util.Email
{
    using System;
    using System.Net.Mail;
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
            if (string.IsNullOrEmpty(email)) return false;

            try
            {
                var mailAddress = new MailAddress(email);
            }
            catch (FormatException)
            {
                return false;
            }

            return true;
        }

        #endregion
    }
}