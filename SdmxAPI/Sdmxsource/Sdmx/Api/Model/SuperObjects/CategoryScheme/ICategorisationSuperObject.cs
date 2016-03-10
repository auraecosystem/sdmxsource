// -----------------------------------------------------------------------
// <copyright file="ICategorisationSuperObject.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;

    #endregion

    /// <summary>
    ///     The CategorisationObjectBase interface.
    /// </summary>
    public interface ICategorisationSuperObject : IMaintainableSuperObject
    {
        /// <summary>
        ///     Gets the built from.
        /// </summary>
        new ICategorisationObject BuiltFrom { get; }

        /// <summary>
        ///     Gets the category that is categorising the structure - this can not be null
        /// </summary>
        /// <value> </value>
        ICategoryObject Category { get; }

        /// <summary>
        ///     Gets a the structure that this is categorising - this can not be null
        /// </summary>
        /// <value> </value>
        IIdentifiableObject Structure { get; }
    }
}