/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/
using System;
using System.Collections.Generic;

using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Metadata;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata
{
    class MetadataSetSuperObject : SuperObject, IMetadataSetSuperObject
    {
        #region Fields

        /// <summary>
        /// The serial version uid
        /// </summary>
        private static long serialVersionUID = 7206438606756205144L;

        /// <summary>
        /// The metadata structure
        /// </summary>
        private IMetadataStructureDefinitionObject metadataStructure;

        /// <summary>
        /// The data provider
        /// </summary>
        private IDataProvider dataProvider;

        /// <summary>
        /// The reports
        /// </summary>
        private List<IMetadataReportSuperObject> reports = new List<IMetadataReportSuperObject>();

        /// <summary>
        /// The built from
        /// </summary>
        private IMetadataSet builtFrom;
        
        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataSetSuperObject"/> class.
        /// </summary>
        /// <param name="builtFrom">The built from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        public MetadataSetSuperObject(IMetadataSet builtFrom,
                IIdentifiableRetrievalManager retrievalManager)
            : base(builtFrom)
        {
            this.builtFrom = builtFrom;
            metadataStructure = retrievalManager.GetIdentifiableObject<IMetadataStructureDefinitionObject>(builtFrom.MsdReference);
            if (builtFrom.DataProviderReference != null)
            {
                dataProvider = retrievalManager.GetIdentifiableObject<IDataProvider>(builtFrom.DataProviderReference);
            }
            if (builtFrom.Reports != null)
            {
                foreach (IMetadataReport currentMR in builtFrom.Reports)
                {
                    IReportStructure rs = GetReportStructure(currentMR, metadataStructure.ReportStructures);
                    reports.Add(new MetadataReportSuperObject(rs, currentMR, retrievalManager));
                }
            }
        }
        
        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the composite objects.
        /// </summary>
        /// <value>
        /// The composite objects.
        /// </value>
        public new ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                ISet<IMaintainableObject> returnSet = base.CompositeObjects;

                returnSet.Add(metadataStructure);

                if (dataProvider != null)
                {
                    returnSet.Add(dataProvider.MaintainableParent);
                }
                if (reports != null)
                {
                    foreach (IMetadataReportSuperObject report in reports)
                    {
                        foreach (IMaintainableObject co in report.CompositeObjects)
                        {
                            returnSet.Add(co);
                        }
                    }
                }
                return returnSet;
            }
        }

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public new IMetadataSet BuiltFrom
        {
            get { return builtFrom; }
        }

        /// <summary>
        /// Gets DataProvider
        /// </summary>
        public IDataProvider DataProvider
        {
            get { return dataProvider; }
        }

        /// <summary>
        /// Gets  the metadata structure that defines the structure of this metadata set.
        /// Mandatory
        /// </summary>
        public IMetadataStructureDefinitionObject MetadataStructure
        {
            get { return metadataStructure; }
        }

        /// <summary>
        /// Gets the publication period
        /// </summary>
        public object PublicationPeriod
        {
            get { return builtFrom.PublicationPeriod; }
        }

        /// <summary>
        /// Gets the four digit ISo 8601 year of publication
        /// </summary>
        public ISdmxDate PublicationYear
        {
            get { return builtFrom.PublicationYear; }
        }

        /// <summary>
        /// Gets  the inclusive start time of the data reported in the metadata set
        /// </summary>
        public ISdmxDate ReportingBeginDate
        {
            get { return builtFrom.ReportingBeginDate; }
        }

        /// <summary>
        /// Gets the inclusive end time of the data reported in the metadata set
        /// </summary>
        public ISdmxDate ReportingEndDate
        {
            get { return builtFrom.ReportingEndDate; }
        }

        public IList<IMetadataReportSuperObject> Reports
        {
            get { return new List<IMetadataReportSuperObject>(reports); }
        }

        /// <summary>
        /// Gets the inclusive start time of the validity of the info in the metadata set
        /// </summary>
        public ISdmxDate ValidFromDate
        {
            get { return builtFrom.ValidFromDate; }
        }

        /// <summary>
        /// Gets the inclusive end time of the validity of the info in the metadata set
        /// </summary>
        public ISdmxDate ValidToDate
        {
            get { return builtFrom.ValidToDate; }
        }
        
        #endregion

        #region Methods

        /// <summary>
        /// Gets the report structure.
        /// </summary>
        /// <param name="currentMR">The current mr.</param>
        /// <param name="reportStructures">The report structures.</param>
        /// <returns></returns>
        /// <exception cref="SdmxSemmanticException">Can not find reference to report structure with id  + currentMR.id</exception>
        private IReportStructure GetReportStructure(IMetadataReport currentMR, IList<IReportStructure> reportStructures)
        {
            foreach (IReportStructure currentRS in reportStructures)
            {
                if (currentRS.Id.Equals(currentMR.Id))
                {
                    return currentRS;
                }
            }
            throw new SdmxSemmanticException("Can not find reference to report structure with id " + currentMR.id);
        } 
        #endregion
    }
}
