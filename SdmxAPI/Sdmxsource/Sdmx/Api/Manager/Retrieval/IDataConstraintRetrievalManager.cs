// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataConstraintRetrievalManager.cs" company="EUROSTAT">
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
// <summary>
//   The DataConstraintRetrievalManager manages the retrieval of data constraints for a given constrainable artefact
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Data.Query;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The DataConstraintRetrievalManager manages the retrieval of data constraints for a given constrainable artefact
    /// </summary>
    public interface IDataConstraintRetrievalManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// The cube region takes into account whether data exists for a concept/code combination based
        ///     on the selected codes in the data query, the constraint codes are determined from what has been attached to the
        ///     constrainable artifact if it is given, if the constrainable artifact is null, then the key family from the data query
        ///     will be used as the constrainable artifact.
        ///     <p/>
        ///     A set of valid keys is returned based on the data query passed in, which contains concept/code selections,
        ///     in this way the result is `what is still a valid selection based on the selections that have already been made`
        /// </summary>
        /// <param name="dataQuery">
        /// The data Query.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IKeyValue}"/> .
        /// </returns>
        ISet<IKeyValue> FilterKeysUsingCubeRegion(IDataQuery dataQuery);

        /// <summary>
        /// Gets all the valid key values for this constrainable Object
        /// </summary>
        /// <param name="constrainable">
        /// The constrainable.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IKeyValue}"/> .
        /// </returns>
        ISet<IKeyValue> GetAllValidKeyValues(IConstrainableObject constrainable);

        /// <summary>
        /// Gets the end date for the constrainable Object
        /// </summary>
        /// <param name="constrainable">
        /// The constrainable.
        /// </param>
        /// <returns>
        /// The <see cref="DateTime"/> .
        /// </returns>
        DateTime GetDataEndDate(IConstrainableObject constrainable);

        /// <summary>
        /// Gets the start date for the constrainable Object
        /// </summary>
        /// <param name="constrainable">
        /// The constrainable.
        /// </param>
        /// <returns>
        /// The <see cref="DateTime"/> .
        /// </returns>
        DateTime GetDataStartDate(IConstrainableObject constrainable);

        /// <summary>
        /// Gets a value indicating whether the there are constraints available for this constrainable Object
        /// </summary>
        /// <param name="constrainable">
        /// The constrainable.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/> .
        /// </returns>
        bool HasConstraint(IConstrainableObject constrainable);

        #endregion
    }
}