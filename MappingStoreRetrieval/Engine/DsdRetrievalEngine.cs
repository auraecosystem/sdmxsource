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
    using Estat.Sri.MappingStoreRetrieval.Extensions;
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
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <param name="detail">
        /// The <see cref="StructureQueryDetail"/> which controls if the output will include details or not.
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
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <param name="detail">
        /// The <see cref="StructureQueryDetail"/> which controls if the output will include details or not.
        /// </param>
        /// <returns>
        /// The <see cref="IDataStructureMutableObject"/>.
        /// </returns>
        public override IDataStructureMutableObject RetrieveLatest(IMaintainableRefObject maintainableRef, StructureQueryDetail detail)
        {
            ISet<IDataStructureMutableObject> mutableObjects = this.GetDataStructureMutableObjects(maintainableRef, detail, this.SqlQueryInfoForLatest);
            return mutableObjects.GetOneOrNothing();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Returns the referenced from inner joins to use with <see cref="ArtefactParentsSqlBuilder"/>
        /// </summary>
        /// <param name="structureEnumType">
        /// The structure  type.
        /// </param>
        /// <returns>
        /// The referenced from inner joins
        /// </returns>
        protected override string GetReferencedFromInnerJoins(SdmxStructureEnumType structureEnumType)
        {
            string innerJoin = null;
            switch (structureEnumType)
            {
                case SdmxStructureEnumType.CodeList:
                    innerJoin = CodeListConstant.ReferencingFromDsd;
                    break;
                case SdmxStructureEnumType.ConceptScheme:
                    innerJoin = ConceptSchemeConstant.ReferencingFromDsd;
                    break;
            }

            return innerJoin;
        }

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
        /// Retrieve details for the specified <paramref name="artefact"/> with MAPPING STORE ARTEFACT.ART_ID equal to
        ///     <paramref name="sysId"/>
        /// </summary>
        /// <param name="artefact">
        /// The artefact.
        /// </param>
        /// <param name="sysId">
        /// The MAPPING STORE ARTEFACT.ART_ID value
        /// </param>
        /// <returns>
        /// The <see cref="IDataStructureMutableObject"/>.
        /// </returns>
        protected override IDataStructureMutableObject RetrieveDetails(IDataStructureMutableObject artefact, long sysId)
        {
            this.PopulateGroups(sysId, artefact);
            return this.FillComponents(artefact, sysId);
        }

        /// <summary>
        /// The populate attributes.
        /// </summary>
        /// <param name="groupAttributes">
        /// The group attributes.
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
        private static IComponentMutableObject PopulateAttributes(IDictionary<long, IAttributeMutableObject> groupAttributes, IDataStructureMutableObject parent, IDataRecord dataReader)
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
                    groupAttributes.Add(sysId, attribute);
                    break;
                case AttachmentLevelConstants.Observation:
                    attribute.AttachmentLevel = AttributeAttachmentLevel.Observation;
                    break;
                case AttachmentLevelConstants.Series:
                    attribute.AttachmentLevel = AttributeAttachmentLevel.DimensionGroup;

                    break;
                default:
                    throw new UnsupportedException(ExceptionCode.Unsupported, "Attachment:" + attachmentLevel);
            }

            IComponentMutableObject component = attribute;
            parent.AddAttribute(attribute);
            return component;
        }

        /// <summary>
        /// Retrieve codelist reference.
        /// </summary>
        /// <param name="dataReader">
        /// The data reader.
        /// </param>
        /// <param name="component">
        /// The component.
        /// </param>
        private static void RetrieveCodelistReference(IDataRecord dataReader, IComponentMutableObject component)
        {
            string codelist = DataReaderHelper.GetString(dataReader, "CODELIST_ID");
            if (!string.IsNullOrWhiteSpace(codelist))
            {
                string codelistAgency = DataReaderHelper.GetString(dataReader, "CODELIST_AGENCY");
                string codelistVersion = DataReaderHelper.GetString(dataReader, "CODELIST_VERSION");
                component.Representation = new RepresentationMutableCore { Representation = new StructureReferenceImpl(codelistAgency, codelist, codelistVersion, SdmxStructureEnumType.CodeList) };
            }

            // TODO : Add support for TextFormat when effort is allocated
            /*else {
                                TextFormatTypeBean textFormat = new TextFormatTypeBean();
                                textFormat.TextType = "String";
                                component.Representation = new RepresentationMutableCore() { TextFormat = ... }
                                component.TextFormat= textFormat;
                            }*/
        }

        /// <summary>
        /// Retrieve component type.
        /// </summary>
        /// <param name="parent">
        /// The parent.
        /// </param>
        /// <param name="dataReader">
        /// The data reader.
        /// </param>
        /// <param name="groupAttributes">
        /// The group attributes.
        /// </param>
        /// <param name="crossSectionalMeasures">
        /// The cross sectional measures.
        /// </param>
        /// <returns>
        /// The <see cref="IComponentMutableObject"/>.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Invalid DSD Component type.
        /// </exception>
        private static IComponentMutableObject RetrieveComponentType(
            IDataStructureMutableObject parent, 
            IDataRecord dataReader, 
            IDictionary<long, IAttributeMutableObject> groupAttributes, 
            ICollection<ICrossSectionalMeasureMutableObject> crossSectionalMeasures)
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
                                            FrequencyDimension = DataReaderHelper.GetBoolean(dataReader, "IS_FREQ_DIM"), 
                                            MeasureDimension = DataReaderHelper.GetBoolean(dataReader, "IS_MEASURE_DIM")
                                        };
                    component = dimension;
                    parent.AddDimension(dimension);
                    break;
                case SdmxComponentType.Attribute:
                    component = PopulateAttributes(groupAttributes, parent, dataReader);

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

                        component = crossSectionalMeasureBean;
                        crossSectionalMeasures.Add(crossSectionalMeasureBean);
                    }

                    break;
                default:
                    throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid DSD Component type.  Mapping Store Database,  COMPONENT.TYPE = '{0}'", type));
            }

            return component;
        }

        /// <summary>
        /// Retrieve the concept reference.
        /// </summary>
        /// <param name="dataReader">
        /// The data reader.
        /// </param>
        /// <param name="component">
        /// The component.
        /// </param>
        /// <returns>
        /// The concept reference
        /// </returns>
        private static string RetrieveConceptRef(IDataRecord dataReader, IComponentMutableObject component)
        {
            string conceptRef = DataReaderHelper.GetString(dataReader, "CONCEPTREF");
            string conceptSchemeRef = DataReaderHelper.GetString(dataReader, "CONCEPTSCHEME_ID");
            string conceptSchemeVersion = DataReaderHelper.GetString(dataReader, "CONCEPT_VERSION");
            string conceptSchemeAgency = DataReaderHelper.GetString(dataReader, "CONCEPT_AGENCY");
            component.ConceptRef = new StructureReferenceImpl(conceptSchemeAgency, conceptSchemeRef, conceptSchemeVersion, SdmxStructureEnumType.Concept, conceptRef);
            return conceptRef;
        }

        /// <summary>
        /// Retrieve cross sectional attachments.
        /// </summary>
        /// <param name="dataReader">
        /// The data reader.
        /// </param>
        /// <param name="crossDataSet">
        /// The list of components attached to cross-sectional data set.
        /// </param>
        /// <param name="conceptRef">
        /// The concept id.
        /// </param>
        /// <param name="crossGroup">
        /// The list of components attached to cross-sectional group.
        /// </param>
        /// <param name="crossSection">
        /// The list of components attached to cross-sectional section.
        /// </param>
        /// <param name="crossObs">
        /// The list of components attached to cross-sectional observation level
        /// </param>
        private static void RetrieveCrossSectionalAttachments(
            IDataReader dataReader, ISet<string> crossDataSet, string conceptRef, ISet<string> crossGroup, ISet<string> crossSection, ISet<string> crossObs)
        {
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

        /// <summary>
        /// Setup attribute attachment level.
        /// </summary>
        /// <param name="parent">
        /// The parent.
        /// </param>
        private static void SetupAttributeAttachmentLevel(IDataStructureMutableObject parent)
        {
            foreach (IAttributeMutableObject attribute in parent.AttributeList.Attributes)
            {
                switch (attribute.AttachmentLevel)
                {
                    case AttributeAttachmentLevel.Observation:
                        attribute.PrimaryMeasureReference = parent.PrimaryMeasure.ConceptRef.ChildReference.Id;
                        break;
                    case AttributeAttachmentLevel.DimensionGroup:
                        {
                            foreach (IDimensionMutableObject currentDimension in parent.Dimensions)
                            {
                                string dimensionId = currentDimension.ConceptRef.ChildReference.Id;
                                if (!currentDimension.TimeDimension && !attribute.DimensionReferences.Contains(dimensionId))
                                {
                                    attribute.DimensionReferences.Add(dimensionId);
                                }
                            }
                        }

                        break;
                }
            }
        }

        /// <summary>
        /// Setup cross sectional DSD.
        /// </summary>
        /// <param name="parent">
        /// The parent.
        /// </param>
        /// <param name="crossDataSet">
        /// The list of components attached to cross-sectional data set.
        /// </param>
        /// <param name="crossGroup">
        /// The list of components attached to cross-sectional group.
        /// </param>
        /// <param name="crossSection">
        /// The list of components attached to cross-sectional section.
        /// </param>
        /// <param name="crossObs">
        /// The list of components attached to cross-sectional observation level
        /// </param>
        /// <param name="crossSectionalMeasures">
        /// The cross sectional measures.
        /// </param>
        /// <returns>
        /// The <see cref="IDataStructureMutableObject"/>.
        /// </returns>
        private static IDataStructureMutableObject SetupCrossSectionalDsd(
            IDataStructureMutableObject parent, 
            ICollection<string> crossDataSet, 
            ICollection<string> crossGroup, 
            ICollection<string> crossSection, 
            ICollection<string> crossObs, 
            IEnumerable<ICrossSectionalMeasureMutableObject> crossSectionalMeasures)
        {
            if (
                !parent.Dimensions.Any(
                    o =>
                    !o.FrequencyDimension && !o.TimeDimension && !o.MeasureDimension && !crossDataSet.Contains(o.ConceptRef.ChildReference.Id) && !crossGroup.Contains(o.ConceptRef.ChildReference.Id)
                    && !crossSection.Contains(o.ConceptRef.ChildReference.Id) && !crossObs.Contains(o.ConceptRef.ChildReference.Id)))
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
                    IDimensionMutableObject measure = crossDsd.Dimensions.FirstOrDefault(o => o.MeasureDimension);
                    if (measure != null)
                    {
                        foreach (ICrossSectionalMeasureMutableObject crossSectionalMeasureMutableObject in crossSectionalMeasures)
                        {
                            crossSectionalMeasureMutableObject.MeasureDimension = measure.ConceptRef.ChildReference.Id;
                            crossDsd.CrossSectionalMeasures.Add(crossSectionalMeasureMutableObject);
                        }
                    }

                    DataStructureUtil.ConvertMeasureRepresentation(crossDsd);
                }
            }

            return parent;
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
            var crossSectionalMeasures = new List<ICrossSectionalMeasureMutableObject>();
            var crossDataSet = new HashSet<string>();
            var crossGroup = new HashSet<string>();
            var crossSection = new HashSet<string>();
            var crossObs = new HashSet<string>();
            var groupAttributes = new Dictionary<long, IAttributeMutableObject>();

            using (DbCommand command = this._commandBuilder.Build(new ItemSqlQuery(this._componentQueryInfo, parentSysId)))
            using (IDataReader dataReader = this.MappingStoreDb.ExecuteReader(command))
            {
                while (dataReader.Read())
                {
                    IComponentMutableObject component = RetrieveComponentType(parent, dataReader, groupAttributes, crossSectionalMeasures);

                    RetrieveCodelistReference(dataReader, component);
                    string conceptRef = RetrieveConceptRef(dataReader, component);

                    RetrieveCrossSectionalAttachments(dataReader, crossDataSet, conceptRef, crossGroup, crossSection, crossObs);
                }
            }

            if (parent.AttributeList != null)
            {
                this.SetupGroupAttributes(groupAttributes);

                SetupAttributeAttachmentLevel(parent);
            }

            parent = SetupCrossSectionalDsd(parent, crossDataSet, crossGroup, crossSection, crossObs, crossSectionalMeasures);

            return parent;
        }

        /// <summary>
        /// Retrieve the <see cref="IDataStructureMutableObject"/> from Mapping Store.
        /// </summary>
        /// <param name="maintainableRef">
        /// The maintainable reference which may contain ID, AGENCY ID and/or VERSION.
        /// </param>
        /// <param name="detail">
        /// The <see cref="StructureQueryDetail"/> which controls if the output will include details or not.
        /// </param>
        /// <param name="queryInfo">
        /// The query Info.
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IDataStructureMutableObject}"/>.
        /// </returns>
        private ISet<IDataStructureMutableObject> GetDataStructureMutableObjects(IMaintainableRefObject maintainableRef, StructureQueryDetail detail, SqlQueryInfo queryInfo)
        {
            var artefactSqlQuery = new ArtefactSqlQuery(queryInfo, maintainableRef);

            return this.RetrieveArtefacts(artefactSqlQuery, detail);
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

        /// <summary>
        /// Setup group attributes.
        /// </summary>
        /// <param name="sysIdAttributes">
        /// The sys id attributes.
        /// </param>
        private void SetupGroupAttributes(IEnumerable<KeyValuePair<long, IAttributeMutableObject>> sysIdAttributes)
        {
            foreach (KeyValuePair<long, IAttributeMutableObject> attr in sysIdAttributes)
            {
                this.FillAttachmentGroups(attr.Value, attr.Key);

                // TODO add support for Attachment Measure when Mapping Store supports it
            }
        }

        #endregion
    }
}