// -----------------------------------------------------------------------
// <copyright file="StructureQueryBuilderRest.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxQueryBuilder.Builder
{
    #region Using Directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.Util.Extension;

    #endregion

    /// <summary>
    /// StructureQueryBuilderRest class
    /// </summary>
    public class StructureQueryBuilderRest : IStructureQueryBuilder<string>
    {
        /// <summary>
        ///     Builds a StructureQuery that matches the passed in format
        /// </summary>
        /// <param name="structureQuery">
        ///     The query
        /// </param>
        /// <returns>
        ///     The string
        /// </returns>
        public string BuildStructureQuery(IRestStructureQuery structureQuery)
        {
            if (structureQuery == null)
            {
                throw new ArgumentNullException("structureQuery");
            }

            string returnUrl = string.Empty;

            // the ChangeStarsToNull is needed because of a bug in SdmxSource 1.1.4 Java (and possibly in 1.2.3). 
            // Test TestQueryBuilder.TestRestStructureQueryRoundTrip
            IStructureReference structureReference = structureQuery.StructureReference.ChangeStarsToNull();

            if (structureReference.MaintainableStructureEnumType == SdmxStructureEnumType.Any)
            {
                returnUrl += "structure/";
            }
            else if (structureReference.MaintainableStructureEnumType == SdmxStructureEnumType.OrganisationScheme)
            {
                returnUrl += "organisationscheme/";
            }
            else
            {
                returnUrl += structureReference.MaintainableStructureEnumType.UrnClass.ToLower() + "/";
            }

            IMaintainableRefObject maintainableRefObject = structureReference.MaintainableReference;

            if (!string.IsNullOrWhiteSpace(maintainableRefObject.AgencyId))
            {
                returnUrl += maintainableRefObject.AgencyId + "/";
            }
            else
            {
                returnUrl += "all/";
            }

            if (!string.IsNullOrWhiteSpace(maintainableRefObject.MaintainableId))
            {
                returnUrl += maintainableRefObject.MaintainableId + "/";
            }
            else
            {
                returnUrl += "all/";
            }

            IStructureQueryMetadata structureQueryMetadata = structureQuery.StructureQueryMetadata;
            if (structureQueryMetadata.IsReturnLatest)
            {
                returnUrl += "latest/";
            }
            else if (!string.IsNullOrWhiteSpace(maintainableRefObject.Version))
            {
                returnUrl += maintainableRefObject.Version + "/";
            }
            else
            {
                returnUrl += "all/";
            }

            string concat = "?";
            if (structureQueryMetadata.SpecificStructureReference != null)
            {
                returnUrl += concat + "references="
                             + structureQueryMetadata.SpecificStructureReference.UrnClass.ToLower();
                concat = "&";
            }
            else if (structureQueryMetadata.StructureReferenceDetail != null)
            {
                returnUrl += concat + "references=" + structureQueryMetadata.StructureReferenceDetail;
                concat = "&";
            }

            if (structureQueryMetadata.StructureQueryDetail != null)
            {
                returnUrl += concat + "detail=" + structureQueryMetadata.StructureQueryDetail;
                concat = "&";
            }

            return returnUrl;
        }
    }
}