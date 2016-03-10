// -----------------------------------------------------------------------
// <copyright file="ISubscriptionMutableObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     The SubscriptionMutableObject interface.
    /// </summary>
    public interface ISubscriptionMutableObject : IMaintainableMutableObject
    {
        /// <summary>
        ///     Gets the http post to.
        /// </summary>
        IList<string> HttpPostTo { get; }

        /// <summary>
        ///     Gets a representation of itself in a @object which can not be modified, modifications to the mutable @object
        ///     are not reflected in the returned instance of the IMaintainableObject.
        /// </summary>
        /// <value> </value>
        new ISubscriptionObject ImmutableInstance { get; }

        /// <summary>
        ///     Gets the mail to.
        /// </summary>
        IList<string> MailTo { get; }

        /// <summary>
        ///     Gets or sets the owner.
        /// </summary>
        IStructureReference Owner { get; set; }

        /// <summary>
        ///     Gets the references.
        /// </summary>
        IList<IStructureReference> References { get; }

        /// <summary>
        ///     Gets or sets the subscription type.
        /// </summary>
        SubscriptionEnumType SubscriptionType { get; set; }

        /// <summary>
        ///     The add reference.
        /// </summary>
        /// <param name="reference">
        ///     The reference.
        /// </param>
        void AddReference(IStructureReference reference);
    }
}