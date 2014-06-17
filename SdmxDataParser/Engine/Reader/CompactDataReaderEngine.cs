// -----------------------------------------------------------------------
// <copyright file="CompactDataReaderEngine.cs" company="Eurostat">
//   Date Created : 2014-06-17
//   Copyright (c) 2014 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.DataParser.Engine.Reader
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Xml;

    using Estat.Sri.SdmxXmlConstants;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Sdmx.Util.Xml;

    public class CompactDataReaderEngine : AbstractSdmxDataReaderEngine
    {
        /// <summary>
        /// The _groups
        /// </summary>
        private IList<string> _groups = new List<string>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractSdmxDataReaderEngine"/> class.
        /// </summary>
        /// <param name="dataLocation">
        /// The data Location.
        /// </param>
        /// <param name="objectRetrieval">
        /// The SDMX Object Retrieval. giving the ability to retrieve DSDs for the datasets this
        ///     reader engine is reading.  This can be null if there is only one relevant DSD - in which case the
        ///     <paramref name="defaultDsd"/> should be provided.
        /// </param>
        /// <param name="defaultDataflow">
        /// The default Dataflow. (Optional)
        /// </param>
        /// <param name="defaultDsd">
        /// The default DSD. The default DSD to use if the <paramref name="objectRetrieval"/> is null, or
        ///     if the bean retrieval does not return the DSD for the given dataset.
        /// </param>
        /// <exception cref="System.ArgumentException">
        /// AbstractDataReaderEngine expects either a ISdmxObjectRetrievalManager or a
        ///     IDataStructureObject to be able to interpret the structures
        /// </exception>
        public CompactDataReaderEngine(IReadableDataLocation dataLocation, IDataflowObject defaultDataflow, IDataStructureObject defaultDsd)
            : this(dataLocation, null, defaultDataflow, defaultDsd)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractSdmxDataReaderEngine"/> class.
        /// </summary>
        /// <param name="dataLocation">
        /// The data Location.
        /// </param>
        /// <param name="objectRetrieval">
        /// The SDMX Object Retrieval. giving the ability to retrieve DSDs for the datasets this
        ///     reader engine is reading.  This can be null if there is only one relevant DSD - in which case the
        ///     <paramref name="defaultDsd"/> should be provided.
        /// </param>
        /// <param name="defaultDataflow">
        /// The default Dataflow. (Optional)
        /// </param>
        /// <param name="defaultDsd">
        /// The default DSD. The default DSD to use if the <paramref name="objectRetrieval"/> is null, or
        ///     if the bean retrieval does not return the DSD for the given dataset.
        /// </param>
        /// <exception cref="System.ArgumentException">
        /// AbstractDataReaderEngine expects either a ISdmxObjectRetrievalManager or a
        ///     IDataStructureObject to be able to interpret the structures
        /// </exception>
        public CompactDataReaderEngine(IReadableDataLocation dataLocation, ISdmxObjectRetrievalManager objectRetrieval, IDataflowObject defaultDataflow, IDataStructureObject defaultDsd)
            : base(dataLocation, objectRetrieval, defaultDataflow, defaultDsd)
        {
            this.Reset();
        }

        /// <summary>
        ///     Creates a copy of this data reader engine, the copy is another iterator over the same source data
        /// </summary>
        /// <returns>
        ///     The <see cref="IDataReaderEngine" /> .
        /// </returns>
        public override IDataReaderEngine CreateCopy()
        {
            return new CompactDataReaderEngine(this.DataLocation, this.ObjectRetrieval,  this.DefaultDataflow, this.DefaultDsd);
        }

        /// <summary>
        /// Populates the group contents.
        /// </summary>
        /// <param name="groupObject">The group object.</param>
        /// <param name="groups">The groups.</param>
        private void PopulateGroupContents(IGroup groupObject, IList<string> groups)
        {
            foreach (var dimensionId in groupObject.DimensionRefs)
            {
                groups.Add(dimensionId);
            }
        }

        /// <summary>
        /// Gets the component unique identifier.
        /// </summary>
        /// <param name="component">The component.</param>
        /// <returns>the component unique identifier.</returns>
        private string GetComponentId(IComponent component)
        {
            if (component == null)
            {
                return null;
            }

            if (this.IsTwoPointOne)
            {
                return component.Id;
            }

            return ConceptRefUtil.GetConceptId(component.ConceptRef);
        }

        /// <summary>
        /// Next the specified include obs.
        /// </summary>
        /// <param name="includeObs">
        /// if set to <c>true</c> [include obs].
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        protected override bool Next(bool includeObs)
        {
            while (this.Parser.Read())
            {
                switch (this.Parser.NodeType)
                {
                        case XmlNodeType.Element:
                         string nodeName = this.Parser.LocalName;
                        if (ElementNameTable.Series.Is(nodeName))
                        {
                            StaxUtil.JumpToNode(this.RunAheadParser, ElementNameTable.Series.FastToString(), null);
                            this.DatasetPositionInternal = Api.Constants.DatasetPosition.Series;
                            return true;
                        }
                        
                        if (!this.IsTwoPointOne && this._groups.Contains(nodeName))
                        {
                            this.DatasetPositionInternal = Api.Constants.DatasetPosition.Group;
                            this.GroupId = nodeName;
                            return true;
                        }

                        if (this.IsTwoPointOne && ElementNameTable.Group.Is(nodeName))
                        {
                            this.DatasetPositionInternal = Api.Constants.DatasetPosition.Group;
                            this.GroupId = this.Parser.GetAttribute("type", XmlConstants.XmlSchemaNS);
                            return true;
                        }

                        // TODO
                }
            }
        }
    }
}