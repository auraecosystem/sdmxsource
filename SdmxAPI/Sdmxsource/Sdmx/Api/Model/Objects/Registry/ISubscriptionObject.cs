// -----------------------------------------------------------------------
// <copyright file="ISubscriptionObject.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxAPI.
// 
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     Represents an SDMX Subscription
    /// </summary>
    public interface ISubscriptionObject : IMaintainableObject
    {
        #region Public Properties

        /// <summary>
        ///     Gets a list of HTTP addresses to POST any notifications to
        /// </summary>
        /// <value> </value>
        IList<string> HTTPPostTo { get; }

        /// <summary>
        ///     Gets a list of email addresses to mail any notifications to
        /// </summary>
        /// <value> </value>
        IList<string> MailTo { get; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can be modified, modifications to the mutable @object
        ///     are not reflected in the instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new ISubscriptionMutableObject MutableInstance { get; }

        /// <summary>
        ///     Gets a reference to the owner of this subscription
        /// </summary>
        /// <value> </value>
        ICrossReference Owner { get; }

        /// <summary>
        ///     Gets a list of structures that this subscription is subscribing to,
        ///     or in the case that this is subscribing to a provision or registration, returns the structure
        ///     reference that it is subscribing to the provision or registration by.
        /// </summary>
        /// <value> </value>
        IList<IStructureReference> References { get; }

        /// <summary>
        ///     Gets if this is a subscription for a structure event a provision event or a registration event
        /// </summary>
        /// <value> </value>
        SubscriptionEnumType SubscriptionType { get; }

        #endregion
    }
}