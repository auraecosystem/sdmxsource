// -----------------------------------------------------------------------
// <copyright file="ISubscriptionParsingManager.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxStructureParser.
// 
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    ///     The SubscriptionParsingManager interface.
    /// </summary>
    public interface ISubscriptionParsingManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Process a SMDX document to retrieve the Subscriptions, these are expected to be in a SubmitSubscriptionRequest message
        /// </summary>
        /// <param name="dataLocation">
        /// The location of the SDMX document
        /// </param>
        /// <returns>
        /// The Subscriptions from <paramref name="dataLocation"/>
        /// </returns>
        IList<ISubscriptionObject> ParseSubscriptionXML(IReadableDataLocation dataLocation);

        #endregion
    }
}