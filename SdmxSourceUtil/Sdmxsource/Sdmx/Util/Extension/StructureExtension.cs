// -----------------------------------------------------------------------
// <copyright file="StructureExtension.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Util.Extension
{
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///     The structure extensions methods.
    /// </summary>
    public static class StructureExtension
    {
        /// <summary>
        /// Changes the stars <c>*</c>  to null.
        /// </summary>
        /// <param name="reference">The reference.</param>
        /// <returns>the structure reference</returns>
        public static IStructureReference ChangeStarsToNull(this IStructureReference reference)
        {
            if (reference == null)
            {
                return null;
            }

            if (!reference.HasAgencyId() && !reference.HasMaintainableId() && !reference.HasVersion())
            {
                return reference;
            }

            if (SdmxConstants.RestWildcard.Equals(reference.AgencyId)
                || SdmxConstants.RestWildcard.Equals(reference.MaintainableId)
                || SdmxConstants.RestWildcard.Equals(reference.Version))
            {
                string agencyId = SdmxConstants.RestWildcard.Equals(reference.AgencyId) ? null : reference.AgencyId;
                string version = SdmxConstants.RestWildcard.Equals(reference.Version) ? null : reference.Version;
                string id = SdmxConstants.RestWildcard.Equals(reference.MaintainableId)
                                ? null
                                : reference.MaintainableId;
                if (reference.HasChildReference())
                {
                    return new StructureReferenceImpl(
                        agencyId, 
                        id, 
                        version, 
                        reference.TargetReference, 
                        reference.IdentifiableIds);
                }

                return new StructureReferenceImpl(agencyId, id, version, reference.TargetReference);
            }

            return reference;
        }

        /// <summary>
        ///     Returns the id from the leaf <see cref="IIdentifiableRefObject" />
        /// </summary>
        /// <param name="identifiableRefObject">
        ///     The <see cref="IIdentifiableRefObject" />.
        /// </param>
        /// <returns>
        ///     The the id from the leaf <see cref="IIdentifiableRefObject" /> from the specified
        ///     <paramref name="identifiableRefObject" />; otherwise null.
        /// </returns>
        public static string GetLastId(this IIdentifiableRefObject identifiableRefObject)
        {
            if (identifiableRefObject == null)
            {
                return null;
            }

            while (identifiableRefObject.ChildReference != null)
            {
                identifiableRefObject = identifiableRefObject.ChildReference;
            }

            return identifiableRefObject.Id;
        }
    }
}