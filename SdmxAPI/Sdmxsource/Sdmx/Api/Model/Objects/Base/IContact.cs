// -----------------------------------------------------------------------
// <copyright file="IContact.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Objects.Base
{
    using System.Collections.Generic;

    /// <summary>
    ///     Represents a contact (individual or organisation)
    /// </summary>
    public interface IContact : ISdmxObject
    {
        /// <summary>
        ///     Gets the departments of the contact
        /// </summary>
        IList<ITextTypeWrapper> Departments { get; }

        /// <summary>
        ///     Gets the email of the contact
        /// </summary>
        IList<string> Email { get; }

        /// <summary>
        ///     Gets the fax of the contact
        /// </summary>
        IList<string> Fax { get; }

        /// <summary>
        ///     Gets the id of the contact the id, or null if there is no id
        /// </summary>
        string Id { get; }

        /// <summary>
        ///     Gets the names of the contact list of names, or an empty list if none exist
        /// </summary>
        IList<ITextTypeWrapper> Name { get; }

        /// <summary>
        ///     Gets the roles of the contact
        /// </summary>
        IList<ITextTypeWrapper> Role { get; }

        /// <summary>
        ///     Gets the telephone of the contact
        /// </summary>
        IList<string> Telephone { get; }

        /// <summary>
        ///     Gets the uris of the contact
        /// </summary>
        IList<string> Uri { get; }

        /// <summary>
        ///     Gets the x400 of the contact
        /// </summary>
        IList<string> X400 { get; }
    }
}