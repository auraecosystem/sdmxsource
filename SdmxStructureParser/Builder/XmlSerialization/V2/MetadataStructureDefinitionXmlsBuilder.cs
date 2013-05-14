// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MetadataStructureDefinitionXmlsBuilder.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The metadata structure definition xml beans builder.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2
{
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;

    /// <summary>
    ///     The metadata structure definition xml beans builder.
    /// </summary>
    public class MetadataStructureDefinitionXmlsBuilder : AbstractBuilder, IBuilder<MetadataStructureDefinitionType, IMetadataStructureDefinitionObject>
    {
        #region Public Methods and Operators

        /// <summary>
        /// Build <see cref="MetadataStructureDefinitionType"/> from <paramref name="buildFrom"/>.
        ///     NOT IMPLEMENTED.
        /// </summary>
        /// <param name="buildFrom">
        /// The build from.
        /// </param>
        /// <exception cref="SdmxNotImplementedException">
        /// Metadata Structure Definition at SMDX v2.0 - please use SDMX v2.1
        /// </exception>
        /// <returns>
        /// The <see cref="MetadataStructureDefinitionType"/> from <paramref name="buildFrom"/> .
        /// </returns>
        public virtual MetadataStructureDefinitionType Build(IMetadataStructureDefinitionObject buildFrom)
        {
            // FUNC 2.0 MSD? TODO ?
            throw new SdmxNotImplementedException(
                ExceptionCode.Unsupported, "Metadata Structure Definition at SMDX v2.0 - please use SDMX v2.1");

            //// MetadataStructureDefinitionType builtObj = MetadataStructureDefinitionType.Factory.newInstance();
            //// if(validString(buildFrom.getAgencyId())){
            ////   builtObj.setAgencyID(buildFrom.getAgencyId());
            //// }
            //// if(validString(buildFrom.getId())){
            ////  builtObj.setId(buildFrom.getId());
            //// }
            //// if(validString(buildFrom.getUri())){
            ////  builtObj.setUri(buildFrom.getUri());
            //// }
            //// if(validString(buildFrom.getUrn())){
            ////  builtObj.setUrn(buildFrom.getUrn());
            //// }
            //// if(validString(buildFrom.getVersion())){
            ////  builtObj.setVersion(buildFrom.getVersion());
            //// }
            //// if(buildFrom.getStartDate() != null) {
            ////  builtObj.setValidFrom(buildFrom.getStartDate());
            //// }
            //// if(buildFrom.getEndDate() != null) {
            ////  builtObj.setValidTo(buildFrom.getEndDate());
            //// }
            //// if(validCollection(buildFrom.getName())) {
            ////  builtObj.setNameArray(getTextType(buildFrom.getName()));
            //// }
            //// if(validCollection(buildFrom.getDescription())) {
            ////  builtObj.setDescriptionArray(getTextType(buildFrom.getDescription()));
            //// }
            //// if(hasAnnotations(buildFrom)) {
            ////  builtObj.setAnnotations(getAnnotationsType(buildFrom));
            //// }
            //// if(buildFrom.isExternalReference().isSet()) {
            ////  builtObj.setIsExternalReference(buildFrom.isExternalReference().isTrue());   
            //// }
            //// if(buildFrom.isFinal().isSet()) {
            ////  builtObj.setIsFinal(buildFrom.isFinal().isTrue());
            //// }
            //// for(IReportStructure currentRs : buildFrom.getReportStructures()) {
            ////  builtObj.getReportStructureList().add(reportStructureXmlBuilder.build(currentRs));
            //// }
            //// return builtObj;
        }

        #endregion
    }
}