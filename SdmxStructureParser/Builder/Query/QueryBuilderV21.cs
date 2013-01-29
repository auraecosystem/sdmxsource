// --------------------------------------------------------------------------------------------------------------------
// <copyright file="QueryBuilderV21.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The query bean builder v 21.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.Query
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Registry;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///     The query bean builder v 21.
    /// </summary>
    public class QueryBuilderV21
    {
        #region Public Methods and Operators

        /// <summary>
        /// Builds a list of provision references from a version 2.1 registry query registration request message
        /// </summary>
        /// <param name="queryRegistrationRequestType">
        /// The query Registration Request Type.
        /// </param>
        /// <returns>
        /// provision references
        /// </returns>
        public IStructureReference Build(QueryRegistrationRequestType queryRegistrationRequestType)
        {
            if (queryRegistrationRequestType != null)
            {
                if (queryRegistrationRequestType.All != null)
                {
                    return
                        new StructureReferenceImpl(
                            SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ProvisionAgreement));
                }

                DataflowReferenceType dataflowRef = queryRegistrationRequestType.Dataflow;
                DataProviderReferenceType dataProviderRef = queryRegistrationRequestType.DataProvider;
                ProvisionAgreementReferenceType provRef = queryRegistrationRequestType.ProvisionAgreement;
                MetadataflowReferenceType mdfRef = queryRegistrationRequestType.Metadataflow;

                if (dataProviderRef != null)
                {
                    return RefUtil.CreateReference(dataProviderRef);
                }

                if (provRef != null)
                {
                    return RefUtil.CreateReference(provRef);
                }

                if (dataflowRef != null)
                {
                    return RefUtil.CreateReference(dataflowRef);
                }

                if (mdfRef != null)
                {
                    return RefUtil.CreateReference(mdfRef);
                }
            }

            return null;
        }

        #endregion
    }
}