// -----------------------------------------------------------------------
// <copyright file="EDIUtil.cs" company="Eurostat">
//   Date Created : 2014-07-22
//   Copyright (c) 2014 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.EdiParser.Util
{
    using System;

    using Estat.Sri.SdmxEdiDataWriter.Helper;

    /// <summary>
    /// EDI related utilities.
    /// </summary>
    /// <seealso cref="GesmesHelper"/>
    public static class EDIUtil
    {
        /// <summary>
        /// The sibling group identifier
        /// </summary>
        private static string _siblingGroupId = "Sibling";

        /// <summary>
        /// Gets or sets the sibling group identifier.
        /// </summary>
        /// <value>
        /// The sibling group identifier.
        /// </value>
        public static string SiblingGroupId
        {
            get
            {
                return _siblingGroupId;
            }

            set
            {
                _siblingGroupId = value;
            }
        }
    }
}