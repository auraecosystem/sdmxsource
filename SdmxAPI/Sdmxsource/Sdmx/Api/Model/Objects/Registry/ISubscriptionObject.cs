// -----------------------------------------------------------------------
// <copyright file="ISubscriptionObject.cs" company="EUROSTAT">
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
    }
}