// -----------------------------------------------------------------------
// <copyright file="IConstraintRetrievalManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Manager.Retrieval
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;

    #endregion

    /// <summary>
    ///     The constraint retrieval manager is used to retrieve constraints for the purpose of building a data query.
    /// </summary>
    public interface IConstraintRetrievalManager
    {
        /// <summary>
        ///     Gets a IContentConstraintObject defining the data that is allowed for the IConstrainableObject.
        ///     Will merge constraints attached to the child constrainableObject structures of the input constrainableObject.
        /// </summary>
        /// <param name="constrainableObject">
        ///     Constrainable Object
        /// </param>
        /// <returns>
        ///     The <see cref="IContentConstraintObject" /> .
        /// </returns>
        IContentConstraintObject GetConstraintDefiningAllowedData(IConstrainableObject constrainableObject);

        /// <summary>
        ///     Gets a IContentConstraintObject defining the data present for the IConstrainableObject.
        ///     Gets null if no constraint exists.
        /// </summary>
        /// <param name="constrainableObject">
        ///     Constrainable Object
        /// </param>
        /// <returns>
        ///     The <see cref="IContentConstraintObject" /> .
        /// </returns>
        IContentConstraintObject GetContentConstraintDefiningDataPresent(IConstrainableObject constrainableObject);
    }
}