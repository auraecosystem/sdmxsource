// -----------------------------------------------------------------------
// <copyright file="IGroupSuperObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    #endregion

    /// <summary>
    ///     A group is a subset of the dimensionality of the full key.  It is purely to attach attributes.
    /// </summary>
    public interface IGroupSuperObject : IIdentifiableSuperObject
    {
        /// <summary>
        ///     Gets the attachment constraint ref.
        /// </summary>
        ICrossReference AttachmentConstraintRef { get; }

        /// <summary>
        ///     Gets the dimension.
        /// </summary>
        IList<IDimensionSuperObject> Dimensions { get; }

        /// <summary>
        ///     The get dimension by id.
        /// </summary>
        /// <param name="conceptId">
        ///     The concept id.
        /// </param>
        /// <returns>
        ///     The <see cref="IDimensionSuperObject" /> .
        /// </returns>
        IDimensionSuperObject GetDimensionById(string conceptId);
    }
}