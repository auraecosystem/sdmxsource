// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ReportStructureXmlBuilder.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The report structure xml bean builder.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.common;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Metadatastructure;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The report structure xml bean builder.
    /// </summary>
    public class ReportStructureXmlBuilder : AbstractBuilder, IBuilder<ReportStructureType, IReportStructure>
    {
        #region Static Fields

        /// <summary>
        ///     The instance. TODO is singleton needed ???
        /// </summary>
        private static readonly ReportStructureXmlBuilder _instance = new ReportStructureXmlBuilder();

        #endregion

        #region Fields

        /// <summary>
        ///     The metadata attribute xml bean builder.
        /// </summary>
        private readonly MetadataAttributeXmlBuilder _metadataAttributeXmlBuilder;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        ///     Prevents a default instance of the <see cref="ReportStructureXmlBuilder" /> class from being created.
        /// </summary>
        private ReportStructureXmlBuilder()
        {
            this._metadataAttributeXmlBuilder = MetadataAttributeXmlBuilder.Instance;
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the instance.
        /// </summary>
        public static ReportStructureXmlBuilder Instance
        {
            get
            {
                return _instance;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Build <see cref="ReportStructureType"/> from <paramref name="buildFrom"/>.
        /// </summary>
        /// <param name="buildFrom">
        /// The build from.
        /// </param>
        /// <returns>
        /// The <see cref="ReportStructureType"/> from <paramref name="buildFrom"/> .
        /// </returns>
        public virtual ReportStructureType Build(IReportStructure buildFrom)
        {
            var builtObj = new ReportStructureType();
            string value = buildFrom.Id;
            if (!string.IsNullOrWhiteSpace(value))
            {
                builtObj.id = buildFrom.Id;
            }

            if (buildFrom.Uri != null)
            {
                builtObj.uri = buildFrom.Uri;
            }

            if (ObjectUtil.ValidString(buildFrom.Urn))
            {
                builtObj.urn = buildFrom.Urn;
            }

            var text = new TextType();
            builtObj.Name.Add(text);
            this.SetDefaultText(text);

            if (this.HasAnnotations(buildFrom))
            {
                builtObj.Annotations = this.GetAnnotationsType(buildFrom);
            }

            if (buildFrom.TargetMetadatas != null && buildFrom.TargetMetadatas.Count > 0)
            {
                builtObj.target = buildFrom.TargetMetadatas[0];
            }

            IList<IMetadataAttributeObject> metadataAttributes = buildFrom.MetadataAttributes;
            if (ObjectUtil.ValidCollection(metadataAttributes))
            {
                /* foreach */
                foreach (IMetadataAttributeObject currentMa in metadataAttributes)
                {
                    builtObj.MetadataAttribute.Add(this._metadataAttributeXmlBuilder.Build(currentMa));
                }
            }

            return builtObj;
        }

        #endregion
    }
}