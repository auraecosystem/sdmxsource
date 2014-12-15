// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MetadataAttributeXmlBuilder.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The metadata attribute xml bean builder.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V2
{
    using System;
    using System.Collections;
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The metadata attribute xml bean builder.
    /// </summary>
    public class MetadataAttributeXmlBuilder : AbstractBuilder, IBuilder<MetadataAttributeType, IMetadataAttributeObject>
    {
        #region Static Fields

        /// <summary>
        ///     The instance. TODO is a singleton needed ???
        /// </summary>
        private static readonly MetadataAttributeXmlBuilder _instance = new MetadataAttributeXmlBuilder();

        #endregion

        #region Constructors and Destructors

        /// <summary>
        ///     Prevents a default instance of the <see cref="MetadataAttributeXmlBuilder" /> class from being created.
        /// </summary>
        private MetadataAttributeXmlBuilder()
        {
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the instance.
        /// </summary>
        public static MetadataAttributeXmlBuilder Instance
        {
            get
            {
                return _instance;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Build <see cref="MetadataAttributeType"/> from <paramref name="buildFrom"/>.
        /// </summary>
        /// <param name="buildFrom">
        /// The build from.
        /// </param>
        /// <returns>
        /// The <see cref="MetadataAttributeType"/> from <paramref name="buildFrom"/> .
        /// </returns>
        public virtual MetadataAttributeType Build(IMetadataAttributeObject buildFrom)
        {
            var stack = new Stack<Tuple<IMetadataAttributeObject, MetadataAttributeType>>();

            var rootObj = new MetadataAttributeType();
            stack.Push(Tuple.Create(buildFrom, rootObj));
            while (stack.Count > 0)
            {
                var builtObj = new MetadataAttributeType();

                if (this.HasAnnotations(buildFrom))
                {
                    builtObj.Annotations = this.GetAnnotationsType(buildFrom);
                }

                // extension: set usageStatus
                var minOccurs = buildFrom.MinOccurs.GetValueOrDefault(0);
                builtObj.usageStatus = minOccurs > 0 ? UsageStatusTypeConstants.Mandatory : UsageStatusTypeConstants.Conditional;

                if (buildFrom.ConceptRef != null)
                {
                    IMaintainableRefObject maintRef = buildFrom.ConceptRef.MaintainableReference;
                    string value = maintRef.AgencyId;
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        builtObj.conceptSchemeAgency = maintRef.AgencyId;
                    }

                    string value1 = maintRef.MaintainableId;
                    if (!string.IsNullOrWhiteSpace(value1))
                    {
                        builtObj.conceptSchemeRef = maintRef.MaintainableId;
                    }

                    string value2 = buildFrom.ConceptRef.ChildReference.Id;
                    if (!string.IsNullOrWhiteSpace(value2))
                    {
                        builtObj.conceptRef = buildFrom.ConceptRef.ChildReference.Id;
                    }

                    string value3 = maintRef.Version;
                    if (!string.IsNullOrWhiteSpace(value3))
                    {
                        builtObj.conceptVersion = maintRef.Version;
                    }
                }

                // extension: set coded representation
                if (buildFrom.HasCodedRepresentation())
                {
                    var maintainableRef = buildFrom.Representation.Representation;
                    if (maintainableRef.HasMaintainableId())
                    {
                        builtObj.representationScheme = maintainableRef.MaintainableId;
                    }

                    if (maintainableRef.HasAgencyId())
                    {
                        builtObj.representationSchemeAgency = maintainableRef.AgencyId;
                    }
                }

                if (buildFrom.Representation != null && buildFrom.Representation.TextFormat != null)
                {
                    var textFormatType = new TextFormatType();
                    this.PopulateTextFormatType(textFormatType, buildFrom.Representation.TextFormat);
                    builtObj.TextFormat = textFormatType;
                }

                // extension: iterate recursively metadata attributes
                if (ObjectUtil.ValidCollection(buildFrom.MetadataAttributes))
                {
                    // TODO check the order of the elements inside a metadata attribute

                }
            }

            return rootObj;
        }

        #endregion
    }
}