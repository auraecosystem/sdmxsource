// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DsdRetrievalEngine.cs" company="Eurostat">
//   Date Created : 2013-02-12
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The DSD retrieval engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Engine
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Globalization;
    using System.Linq;

    using Estat.Sri.MappingStoreRetrieval.Builder;
    using Estat.Sri.MappingStoreRetrieval.Constants;
    using Estat.Sri.MappingStoreRetrieval.Helper;
    using Estat.Sri.MappingStoreRetrieval.Manager;
    using Estat.Sri.MappingStoreRetrieval.Model;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     The DSD retrieval engine.
    /// </summary>
    internal class DsdRetrievalEngine : ArtefactRetrieverEngine<IDataStructureMutableObject>
    {
        #region Static Fields

        /// <summary>
        ///     The _cross DSD builder.
        /// </summary>
        private static readonly CrossDsdBuilder _crossDsdBuilder = new CrossDsdBuilder();

        #endregion

        #region Fields

        /// <summary>
        ///     The _attribute group query info.
        /// </summary>
        private readonly SqlQueryInfo _attributeGroupQueryInfo;

        /// <summary>
        ///     The _command builder.
        /// </summary>
        private readonly ItemCommandBuilder _commandBuilder;

        /// <summary>
        ///     The _component query info.
        /// </summary>
        private readonly SqlQueryInfo _componentQueryInfo;

        /// <summary>
        ///     The _group query info.
        /// </summary>
        private readonly SqlQueryInfo _groupQueryInfo;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DsdRetrievalEngine"/> class.
        ///     Initializes a new instance of the <see cref="DataflowRetrievalEngine"/> class.
        /// </summary>
        /// <param name="mappingStoreDb">
        /// The mapping store DB.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="mappingStoreDb"/> is null.
        /// </exception>
        public DsdRetrievalEngine(Database mappingStoreDb)
            : base(mappingStoreDb, DsdConstant.TableInfo)
        {
            var sqlQueryBuilder = new ReferencedSqlQueryBuilder(this.MappingStoreDb, null);
            this._attributeGroupQueryInfo = sqlQueryBuilder.Build(DsdConstant.AttributeAttachmentGroupQueryFormat);
            this._groupQueryInfo = sqlQueryBuilder.Build(DsdConstant.GroupQueryFormat);
            this._componentQueryInfo = sqlQueryBuilder.Build(DsdConstant.ComponentQueryFormat);
            this._commandBuilder = new ItemCommandBuilder(this.MappingStoreDb);
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Retrieve the <see cref="IDataStructureMutableObject"/> from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        /// The maintainable ref.
        /// </param>
        /// <param name="detail">
        /// The detail.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IDataStructureMutableObject}"/>.
        /// </returns>
        public override ISet<IDataStructureMutableObject> Retrieve(IMaintainableRefObject maintainableRef, StructureQueryDetail detail)
        {
            return this.GetDataStructureMutableObjects(maintainableRef, detail, this.SqlQueryInfoForAll);
        }

        /// <summary>
        /// Retrieve the <see cref="IDataStructureMutableObject"/> with the latest version group by ID and AGENCY from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        /// The maintainable ref.
        /// </param>
        /// <param name="detail">
        /// The detail.
        /// </param>
        /// <returns>
        /// The <see cref="IDataStructureMutableObject"/>.
        /// </returns>
        public override IDataStructureMutableObject RetrieveLatest(IMaintainableRefObject maintainableRef, StructureQueryDetail detail)
        {
            ISet<IDataStructureMutableObject> mutableObjects = this.GetDataStructureMutableObjects(maintainableRef, detail, this.SqlQueryInfoForLatest);
            return this.GetOneOrNothing(mutableObjects);
        }

        #endregion

        #region Methods

        /// <summary>
        ///     Create a new instance of <see cref="IDataStructureMutableObject" />.
        /// </summary>
        /// <returns>
        ///     The <see cref="IDataStructureMutableObject" />.
        /// </returns>
        protected override IDataStructureMutableObject CreateArtefact()
        {
            return new DataStructureMutableCore();
        }

        /// <summary>
        /// The populate attributes.
        /// </summary>
        /// <param name="sysIdAttributes">
        /// The sys id attributes.
        /// </param>
        /// <param name="parent">
        /// The parent.
        /// </param>
        /// <param name="dataReader">
        /// The data reader.
        /// </param>
        /// <returns>
        /// The <see cref="IComponentMutableObject"/>.
        /// </returns>
        /// <exception cref="UnsupportedException">
        /// Unsupported attachment level at COMPONENT.ATT_ASS_LEVEL
        /// </exception>
        private static IComponentMutableObject PopulateAttributes(IDictionary<long, IAttributeMutableObject> sysIdAttributes, IDataStructureMutableObject parent, IDataRecord dataReader)
        {
            var attribute = new AttributeMutableCore { AssignmentStatus = DataReaderHelper.GetString(dataReader, "ATT_STATUS") };

            // TODO pending support already in Java
            ////attribute.TimeFormat = DataReaderHelper.GetBoolean(dataReader, "ATT_IS_TIME_FORMAT")
            ////                           ? "true"
            ////                           : "false";
            string attachmentLevel = DataReaderHelper.GetString(dataReader, "ATT_ASS_LEVEL");

            switch (attachmentLevel)
            {
                case AttachmentLevelConstants.DataSet:
                    attribute.AttachmentLevel = AttributeAttachmentLevel.DataSet;
                    break;
                case AttachmentLevelConstants.Group:
                    attribute.AttachmentLevel = AttributeAttachmentLevel.Group;
                    long sysId = DataReaderHelper.GetInt64(dataReader, "COMP_ID");
                    sysIdAttributes.Add(sysId, attribute);
                    break;
                case AttachmentLevelConstants.Observation:
                    attribute.AttachmentLevel = AttributeAttachmentLevel.Observation;
                    attribute.PrimaryMeasureReference = parent.PrimaryMeasure.Id;
                    break;
                case AttachmentLevelConstants.Series:
                    attribute.AttachmentLevel = AttributeAttachmentLevel.DimensionGroup;
                    {
                        foreach (IDimensionMutableObject currentDimension in parent.Dimensions)
                        {
                            string dimensionId = currentDimension.ConceptRef.ChildReference.Id;
                            if (!currentDimension.TimeDimension && !attribute.DimensionReference.Contains(dimensionId))
                            {
                                attribute.DimensionReference.Add(dimensionId);
                            }
                        }
                    }

                    break;
                default:
                    throw new UnsupportedException(ExceptionCode.Unsupported, "Attachment:" + attachmentLevel);
            }

            IComponentMutableObject component = attribute;
            parent.AddAttribute(attribute);
            return component;
        }

        /// <summary>
        /// Fill the given attribute with the Attachment Groups
        /// </summary>
        /// <param name="attribute">
        /// The attribute that needs to be populated
        /// </param>
        /// <param name="compId">
        /// The primary key of the attribute in Mapping Store
        /// </param>
        /// <remarks>
        /// TODO merge with Component query
        /// </remarks>
        private void FillAttachmentGroups(IAttributeMutableObject attribute, long compId)
        {
            using (DbCommand command = this._commandBuilder.Build(new ItemSqlQuery(this._attributeGroupQueryInfo, compId)))
            {
                using (IDataReader dataReader = this.MappingStoreDb.ExecuteReader(command))
                {
                    while (dataReader.Read())
                    {
                        attribute.AttachmentGroup = DataReaderHelper.GetString(dataReader, "ID");
                    }
                }
            }
        }

        /// <summary>
        /// The fill component properties.
        /// </summary>
        /// <param name="sysIdAttributes">
        /// The sys id attributes.
        /// </param>
        /// <param name="command">
        /// The DB command.
        /// </param>
        /// <param name="parent">
        /// The parent.
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// Invalid DSD component type
        /// </exception>
        /// <returns>
        /// The <see cref="IDataStructureMutableObject"/>.
        /// </returns>
        private IDataStructureMutableObject FillComponentProperties(IDictionary<long, IAttributeMutableObject> sysIdAttributes, DbCommand command, IDataStructureMutableObject parent)
        {
            var crossSectionalMeasures = new List<ICrossSectionalMeasureMutableObject>();
            var crossDataSet = new HashSet<string>();
            var crossGroup = new HashSet<string>();
            var crossSection = new HashSet<string>();
            var crossObs = new HashSet<string>();
            IDimensionMutableObject measure = null;

            using (IDataReader dataReader = this.MappingStoreDb.ExecuteReader(command))
            {
                int isFreqIndex = dataReader.GetOrdinal("IS_FREQ_DIM");
                int isMeasureIndex = dataReader.GetOrdinal("IS_MEASURE_DIM");

                while (dataReader.Read())
                {
                    string type = DataReaderHelper.GetString(dataReader, "TYPE");
                    SdmxComponentType componentType;
                    if (!Enum.TryParse(type, out componentType))
                    {
                        componentType = SdmxComponentType.None;
                    }

                    IComponentMutableObject component;
                    switch (componentType)
                    {
                        case SdmxComponentType.Dimension:
                            var dimension = new DimensionMutableCore
                                                {
                                                    FrequencyDimension = DataReaderHelper.GetBoolean(dataReader, isFreqIndex), 
                                                    MeasureDimension = DataReaderHelper.GetBoolean(dataReader, isMeasureIndex)
                                                };
                            if (dimension.MeasureDimension)
                            {
                                measure = dimension;
                            }

                            component = dimension;
                            parent.AddDimension(dimension);
                            break;
                        case SdmxComponentType.Attribute:
                            component = PopulateAttributes(sysIdAttributes, parent, dataReader);

                            break;
                        case SdmxComponentType.TimeDimension:
                            var timeDimension = new DimensionMutableCore { TimeDimension = true };
                            component = timeDimension;
                            parent.AddDimension(timeDimension);
                            break;
                        case SdmxComponentType.PrimaryMeasure:
                            var primaryMeasure = new PrimaryMeasureMutableCore();
                            component = primaryMeasure;
                            parent.PrimaryMeasure = primaryMeasure;
                            break;
                        case SdmxComponentType.CrossSectionalMeasure:
                            {
                                var crossSectionalMeasureBean = new CrossSectionalMeasureMutableCore { Code = DataReaderHelper.GetString(dataReader, "XS_MEASURE_CODE") };
                                if (measure != null)
                                {
                                    crossSectionalMeasureBean.MeasureDimension = measure.ConceptRef.ChildReference.Id;
                                }

                                component = crossSectionalMeasureBean;
                                crossSectionalMeasures.Add(crossSectionalMeasureBean);
                            }

                            break;
                        default:
                            throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid DSD Component type.  Mapping Store Database,  COMPONENT.TYPE = '{0}'", type));
                    }

                    string codelist = DataReaderHelper.GetString(dataReader, "CODELIST_ID");
                    if (!string.IsNullOrWhiteSpace(codelist))
                    {
                        string codelistAgency = DataReaderHelper.GetString(dataReader, "CODELIST_AGENCY");
                        string codelistVersion = DataReaderHelper.GetString(dataReader, "CODELIST_VERSION");
                        component.Representation = new RepresentationMutableCore
                                                       {
                                                           Representation =
                                                               new StructureReferenceImpl(codelistAgency, codelist, codelistVersion, SdmxStructureEnumType.CodeList)
                                                       };
                    }

                    // TODO : Add support for TextFormat when effort is allocated
                    /*else {
                                TextFormatTypeBean textFormat = new TextFormatTypeBean();
                                textFormat.TextType = "String";
                                component.Representation = new RepresentationMutableCore() { TextFormat = ... }
                                component.TextFormat= textFormat;
                            }*/
                    string conceptRef = DataReaderHelper.GetString(dataReader, "CONCEPTREF");
                    string conceptSchemeRef = DataReaderHelper.GetString(dataReader, "CONCEPTSCHEME_ID");
                    string conceptSchemeVersion = DataReaderHelper.GetString(dataReader, "CONCEPT_VERSION");
                    string conceptSchemeAgency = DataReaderHelper.GetString(dataReader, "CONCEPT_AGENCY");
                    component.ConceptRef = new StructureReferenceImpl(conceptSchemeAgency, conceptSchemeRef, conceptSchemeVersion, SdmxStructureEnumType.Category, conceptRef);

                    TertiaryBool crossSectionalAttachDataSet = DataReaderHelper.GetTristate(dataReader, "XS_ATTLEVEL_DS");
                    if (crossSectionalAttachDataSet.IsTrue)
                    {
                        crossDataSet.Add(conceptRef);
                    }

                    TertiaryBool crossSectionalAttachGroup = DataReaderHelper.GetTristate(dataReader, "XS_ATTLEVEL_GROUP");
                    if (crossSectionalAttachGroup.IsTrue)
                    {
                        crossGroup.Add(conceptRef);
                    }

                    TertiaryBool crossSectionalAttachSection = DataReaderHelper.GetTristate(dataReader, "XS_ATTLEVEL_SECTION");
                    if (crossSectionalAttachSection.IsTrue)
                    {
                        crossSection.Add(conceptRef);
                    }

                    TertiaryBool crossSectionalAttachObservation = DataReaderHelper.GetTristate(dataReader, "XS_ATTLEVEL_OBS");
                    if (crossSectionalAttachObservation.IsTrue)
                    {
                        crossObs.Add(conceptRef);
                    }
                }

                if (
                    !parent.Dimensions.Any(
                        o =>
                        !o.FrequencyDimension && !o.TimeDimension && !o.MeasureDimension && !crossDataSet.Contains(o.ConceptRef.ChildReference.Id)
                        && !crossGroup.Contains(o.ConceptRef.ChildReference.Id) && !crossSection.Contains(o.ConceptRef.ChildReference.Id) && !crossObs.Contains(o.ConceptRef.ChildReference.Id)))
                {
                    if (parent.AttributeList == null
                        || !parent.AttributeList.Attributes.Any(
                            o =>
                            !crossDataSet.Contains(o.ConceptRef.ChildReference.Id) && !crossGroup.Contains(o.ConceptRef.ChildReference.Id) && !crossSection.Contains(o.ConceptRef.ChildReference.Id)
                            && !crossObs.Contains(o.ConceptRef.ChildReference.Id)))
                    {
                        ICrossSectionalDataStructureMutableObject crossDsd = _crossDsdBuilder.Build(parent);
                        parent = crossDsd;
                        crossDsd.CrossSectionalAttachDataSet.AddAll(crossDataSet);
                        crossDsd.CrossSectionalAttachSection.AddAll(crossSection);
                        crossDsd.CrossSectionalAttachGroup.AddAll(crossGroup);
                        crossDsd.CrossSectionalAttachObservation.AddAll(crossObs);
                        crossDsd.CrossSectionalMeasures.AddAll(crossSectionalMeasures);
                        DataStructureUtil.ConvertMeasureRepresentation(crossDsd);
                    }
                }
            }

            return parent;
        }

        /// <summary>
        /// Fill the components of a KeyFamilyBean object
        /// </summary>
        /// <param name="parent">
        /// The KeyFamilyBean to populate
        /// </param>
        /// <param name="parentSysId">
        /// The DSD.DSD_ID PrimaryKey
        /// </param>
        /// <returns>
        /// The <see cref="IDataStructureMutableObject"/> which will be the same as <paramref name="parent"/> unless the DSD is cross sectional.
        /// </returns>
        private IDataStructureMutableObject FillComponents(IDataStructureMutableObject parent, long parentSysId)
        {
            var sysIdAttributes = new Dictionary<long, IAttributeMutableObject>();

            using (DbCommand command = this._commandBuilder.Build(new ItemSqlQuery(this._componentQueryInfo, parentSysId)))
            {
                parent = this.FillComponentProperties(sysIdAttributes, command, parent);
            }

            foreach (KeyValuePair<long, IAttributeMutableObject> attr in sysIdAttributes)
            {
                this.FillAttachmentGroups(attr.Value, attr.Key);

                // TODO add support for Attachment Measure when Mapping Store supports it
            }

            return parent;
        }

        /// <summary>
        /// Retrieve the <see cref="IDataStructureMutableObject"/> from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        /// The maintainable ref.
        /// </param>
        /// <param name="detail">
        /// The detail.
        /// </param>
        /// <param name="queryInfo">
        /// The query Info.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IDataStructureMutableObject}"/>.
        /// </returns>
        private ISet<IDataStructureMutableObject> GetDataStructureMutableObjects(IMaintainableRefObject maintainableRef, StructureQueryDetail detail, SqlQueryInfo queryInfo)
        {
            var dataflowMutableObjects = new HashSet<IDataStructureMutableObject>();
            var artefactSqlQuery = new ArtefactSqlQuery(queryInfo, maintainableRef);

            foreach (KeyValuePair<long, IDataStructureMutableObject> retrieveArtefact in this.RetrieveArtefacts(artefactSqlQuery))
            {
                long sysId = retrieveArtefact.Key;
                IDataStructureMutableObject artefact = retrieveArtefact.Value;
                switch (detail)
                {
                    case StructureQueryDetail.Full:
                    case StructureQueryDetail.ReferencedStubs:
                        this.PopulateGroups(sysId, artefact);
                        artefact = this.FillComponents(artefact, sysId);
                        break;
                }

                if (artefact.Name.Count == 0)
                {
                    artefact.AddName("en", artefact.Id);
                }

                dataflowMutableObjects.Add(artefact);
            }

            return dataflowMutableObjects;
        }

        /// <summary>
        /// Retrieve the Groups from mapping store and populate <paramref name="artefact"/>
        /// </summary>
        /// <param name="parentSysId">
        /// The DSD primary key in the Mapping Store Database
        /// </param>
        /// <param name="artefact">
        /// The <see cref="IDataStructureMutableObject"/> to add the groups
        /// </param>
        private void PopulateGroups(long parentSysId, IDataStructureMutableObject artefact)
        {
            using (DbCommand command = this._commandBuilder.Build(new ItemSqlQuery(this._groupQueryInfo, parentSysId)))
            {
                using (IDataReader dataReader = this.MappingStoreDb.ExecuteReader(command))
                {
                    long prevGroupId = -1;
                    IGroupMutableObject group = null;
                    while (dataReader.Read())
                    {
                        long currGroupId = DataReaderHelper.GetInt64(dataReader, "GR_ID");
                        if (group == null || currGroupId != prevGroupId)
                        {
                            group = new GroupMutableCore { Id = DataReaderHelper.GetString(dataReader, "GROUP_ID") };
                            artefact.AddGroup(group);
                            prevGroupId = currGroupId;
                        }

                        group.DimensionRef.Add(DataReaderHelper.GetString(dataReader, "DIMENSION_REF"));
                    }
                }
            }
        }

        #endregion
    }
}