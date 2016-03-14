// -----------------------------------------------------------------------
// <copyright file="RestStructureQueryFactory.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Factory
{
    #region Using Directives

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Builder;
    using Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Model;

    #endregion

    /// <summary>
    ///     If the required format is RestQueryFormat, then will returns a builder that can build REST
    /// </summary>
    public class RestStructureQueryFactory : IStructureQueryFactory
    {
        /// <summary>
        /// The _structure query builder rest
        /// </summary>
        private readonly StructureQueryBuilderRest _structureQueryBuilderRest = new StructureQueryBuilderRest();

        /// <summary>
        /// Returns a StructureQueryBuilder only if this factory understands the StructureQueryFormat.  If the format is
        /// unknown, null will be returned
        /// </summary>
        /// <typeparam name="T">generic type parameter</typeparam>
        /// <param name="format">the format</param>
        /// <returns>
        /// StructureQueryBuilder is this factory knows how to build this query format, or null if it doesn't
        /// </returns>
        public IStructureQueryBuilder<T> GetStructureQueryBuilder<T>(IStructureQueryFormat<T> format)
        {
            if (format is RestQueryFormat)
            {
                return (IStructureQueryBuilder<T>)this._structureQueryBuilderRest;
            }

            return null;
        }
    }
}