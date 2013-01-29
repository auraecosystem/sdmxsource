// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataStructureXmlBuilder.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The data structure xml bean builder.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;
    using Org.Sdmxsource.Util;

    /// <summary>
    ///     The data structure xml bean builder.
    /// </summary>
    public class DataStructureXmlBuilder : MaintainableAssembler, IBuilder<DataStructureType, IDataStructureObject>
    {
        #region Fields

        /// <summary>
        ///     The attribute xml assembler.
        /// </summary>
        private readonly AttributeXmlAssembler _attributeXmlAssembler = new AttributeXmlAssembler();

        /// <summary>
        ///     The dimension xml assembler.
        /// </summary>
        private readonly DimensionXmlAssembler _dimensionXmlAssembler = new DimensionXmlAssembler();

        /// <summary>
        ///     The group xml assembler.
        /// </summary>
        private readonly GroupXmlAssembler _groupXmlAssembler = new GroupXmlAssembler();

        /// <summary>
        ///     The measure dimension xml assembler.
        /// </summary>
        private readonly MeasureDimensionXmlAssembler _measureDimensionXmlAssembler = new MeasureDimensionXmlAssembler();

        /// <summary>
        ///     The primary measure xml assembler.
        /// </summary>
        private readonly PrimaryMeasureXmlAssembler _primaryMeasureXmlAssembler = new PrimaryMeasureXmlAssembler();

        /// <summary>
        ///     The time dimension xml assembler.
        /// </summary>
        private readonly TimeDimensionXmlAssembler _timeDimensionXmlAssembler = new TimeDimensionXmlAssembler();

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// The build.
        /// </summary>
        /// <param name="buildFrom">
        /// The build from.
        /// </param>
        /// <returns>
        /// The <see cref="DataStructureType"/>.
        /// </returns>
        public virtual DataStructureType Build(IDataStructureObject buildFrom)
        {
            var builtObj = new DataStructureType();
            this.AssembleMaintainable(builtObj, buildFrom);

            DataStructureComponents components = null;

            IList<IDimension> dimensions = buildFrom.GetDimensions();
            if (dimensions.Count > 0)
            {
                components = new DataStructureComponents();
                builtObj.DataStructureComponents = components;
                var dimensionList = new DimensionList();
                components.DimensionList = dimensionList;
                this.ProcessDimensionList(dimensionList.Content, buildFrom.DimensionList);
            }

            if (ObjectUtil.ValidCollection(buildFrom.Groups))
            {
                if (components == null)
                {
                    components = new DataStructureComponents();
                    builtObj.DataStructureComponents = components;
                }

                /* foreach */
                foreach (IGroup currentGroup in buildFrom.Groups)
                {
                    var item = new Group();
                    components.Group.Add(item);
                    this._groupXmlAssembler.Assemble(item.Content, currentGroup);
                }
            }

            if (buildFrom.Attributes.Count > 0)
            {
                if (components == null)
                {
                    components = new DataStructureComponents();
                    builtObj.DataStructureComponents = components;
                }

                var contents = new AttributeListType();
                components.AttributeList = new AttributeList(contents);

                this.ProcessAttribtueList(contents, buildFrom.AttribtueList);
            }

            if (buildFrom.PrimaryMeasure != null)
            {
                if (components == null)
                {
                    components = new DataStructureComponents();
                    builtObj.DataStructureComponents = components;
                }

                var content = new MeasureListType();
                components.MeasureList = new MeasureList(content);
                this.ProcessMeasureList(content, buildFrom.MeasureList);
            }

            return builtObj;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The process attribute list.
        /// </summary>
        /// <param name="attributeListType">
        /// The attribute list type.
        /// </param>
        /// <param name="attributeList">
        /// The attribute list.
        /// </param>
        private void ProcessAttribtueList(AttributeListType attributeListType, IAttributeList attributeList)
        {
            this.AssembleIdentifiable(attributeListType, attributeList);
            if (attributeList.Attribtues != null)
            {
                /* foreach */
                foreach (IAttributeObject currentAttribute in attributeList.Attribtues)
                {
                    var content = new AttributeType();
                    attributeListType.Attribute.Add(new Attribute(content));
                    this._attributeXmlAssembler.Assemble(content, currentAttribute);
                }
            }
        }

        /// <summary>
        /// The process dimension list.
        /// </summary>
        /// <param name="dimensionListType">
        /// The dimension list type.
        /// </param>
        /// <param name="dimensionList">
        /// The dimension list.
        /// </param>
        private void ProcessDimensionList(DimensionListType dimensionListType, IDimensionList dimensionList)
        {
            this.AssembleIdentifiable(dimensionListType, dimensionList);
            if (dimensionList.Dimensions != null)
            {
                /* foreach */
                foreach (IDimension currentDimension in dimensionList.Dimensions)
                {
                    if (currentDimension.MeasureDimension)
                    {
                        var content = new MeasureDimensionType();
                        dimensionListType.MeasureDimension.Add(new MeasureDimension(content));
                        this._measureDimensionXmlAssembler.Assemble(content, currentDimension);
                    }
                    else if (currentDimension.TimeDimension)
                    {
                        var content = new TimeDimensionType();
                        dimensionListType.TimeDimension.Add(new TimeDimension(content));
                        this._timeDimensionXmlAssembler.Assemble(content, currentDimension);
                    }
                    else
                    {
                        var content = new DimensionType();
                        dimensionListType.Dimension.Add(new Dimension(content));
                        this._dimensionXmlAssembler.Assemble(content, currentDimension);
                    }
                }
            }
        }

        /// <summary>
        /// The process measure list.
        /// </summary>
        /// <param name="measureListType">
        /// The measure list type.
        /// </param>
        /// <param name="measureList">
        /// The measure list.
        /// </param>
        private void ProcessMeasureList(MeasureListType measureListType, IMeasureList measureList)
        {
            this.AssembleIdentifiable(measureListType, measureList);
            if (measureList.PrimaryMeasure != null)
            {
                var content = new PrimaryMeasureType();
                measureListType.Component.Add(new PrimaryMeasure(content));
                this._primaryMeasureXmlAssembler.Assemble(content, measureList.PrimaryMeasure);
            }
        }

        #endregion
    }
}