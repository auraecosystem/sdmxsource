// -----------------------------------------------------------------------
// <copyright file="ISentinelValueMutableObject.cs" company="EUROSTAT">
//   Date Created : 2021-10-19
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base
{
    using System.Collections.Generic;

    /// <summary>
    /// This interface defines the structure of a sentinel value. A sentinel is a value that has a special meaning within the
    /// text format representation of a component. The value is associated with a multi-lingual name and description.
    /// Introduced in SDMX 3.0.0
    /// </summary>
    public interface ISentinelValueMutableObject : IMutableObject
    {
        /// <summary>
        /// Gets or sets the sentinel value being described
        /// </summary>
        string Value { get; set; }

        /// <summary>
        /// Gets or sets a list of names for this component - will return an empty list if no Names exist.
        /// <p/>
        /// <b>NOTE: </b>The list is a copy so modifying the returned list will not
        /// be reflected in the IdentifiableBean instance
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Names { get; set; }

        /// <summary>
        /// Gets or sets a list of descriptions for this component
        /// <p/>
        /// <b>NOTE: </b>The list is a copy so modifying the returned list will not
        /// be reflected in the IdentifiableBean instance
        /// </summary>
        IList<ITextTypeWrapperMutableObject> Descriptions { get; set; }

        /// <summary>
        /// Adds a name, edits the current value if the locale already exists
        /// </summary>
        /// <param name="locale">The locale identification</param>
        /// <param name="name">The name</param>
        void AddName(string locale, string name);

        /// <summary>
        /// Adds a description, edits the current value if the locale already exists
        /// </summary>
        /// <param name="locale">The locale identification</param>
        /// <param name="name">The description></param>
        void AddDescription(string locale, string name);
    }
}
