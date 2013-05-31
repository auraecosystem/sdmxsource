// -----------------------------------------------------------------------
// <copyright file="IContactMutableObject.cs" company="">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public interface IContactMutableObject : IMutableObject
    {
        /// <summary>
        /// Returns or sets the id of the contact
        /// </summary>
        string Id { get; set; }

        /**
         * Returns the names of the contact
         * @return list of names, or an empty list if none exist
         */
        /// <summary>
        /// 
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Name  { get; set; }

        /// <summary>
        /// Adds a new name to the list, creates a new list if it is null
        /// </summary>
        /// <param name="name"></param>
        void AddName(ITextTypeWrapperMutableObject name);

       
        /// <summary>
        /// Returns  or sets the roles of the contact
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Role { get; set; }

        /// <summary>
        /// Adds a new role to the list, creates a new list if it is null
        /// </summary>
        /// <param name="role"></param>
        void AddRole(ITextTypeWrapperMutableObject role);


        /// <summary>
        /// Gets or sets the departments of the contact
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Departments { get; set; }

        /// <summary>
        /// Adds a new department to the list, creates a new list if it is null
        /// </summary>
        /// <param name="dept"></param>
        void AddDepartment(ITextTypeWrapperMutableObject dept);

        /// <summary>
        /// Gets the email of the contact
        /// </summary>
        IList<string> Email { get; set; } 

        /// <summary>
        /// Adds a new email to the list, creates a new list if it is null
        /// </summary>
        /// <param name="email"></param>
        void AddEmail(string email);

        /// <summary>
        /// Gets the fax of the contact
        /// </summary>
        IList<string> Fax { get; set; }

        /// <summary>
        /// Adds a new fax to the list, creates a new list if it is null
        /// </summary>
        /// <param name="fax"></param>
        void AddFax(string fax);

        /// <summary>
        /// Gets the telephone of the contact
        /// </summary>
        IList<string> Telephone { get; set; }

        /// <summary>
        /// Adds a new telephone to the list, creates a new list if it is null
        /// </summary>
        /// <param name="telephone"></param>
        void AddTelephone(string telephone);
        /**
         * Returns the uris of the contact
         * @return list of uris, or an empty list if none exist
         */
        /// <summary>
        /// 
        /// </summary>
        IList<string> Uri { get; set; }

        /// <summary>
        /// Adds a new uri to the list, creates a new list if it is null
        /// </summary>
        /// <param name="uri"></param>
        void AddUri(string uri);

        /// <summary>
        /// Returns the x400 of the contact
        /// </summary>
        IList<string> X400 { get; set; }

        /// <summary>
        /// Adds a new X400 to the list, creates a new list if it is null
        /// </summary>
        /// <param name="x400"></param>
        void AddX400(string x400);
    }
}
