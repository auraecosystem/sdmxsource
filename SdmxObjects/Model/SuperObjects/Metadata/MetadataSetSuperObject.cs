// -----------------------------------------------------------------------
// <copyright file="MetadataSetSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Metadata;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     MetadataSetSuperObject class
    /// </summary>
    public class MetadataSetSuperObject : SuperObject, IMetadataSetSuperObject
    {
        /// <summary>
        ///     The built from
        /// </summary>
        private readonly IMetadataSet _builtFrom;

        /// <summary>
        ///     The data provider
        /// </summary>
        private readonly IDataProvider _dataProvider;

        /// <summary>
        ///     The metadata structure
        /// </summary>
        private readonly IMetadataStructureDefinitionObject _metadataStructure;

        /// <summary>
        ///     The reports
        /// </summary>
        private readonly List<IMetadataReportSuperObject> _reports = new List<IMetadataReportSuperObject>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataSetSuperObject" /> class.
        /// </summary>
        /// <param name="builtFrom">The built from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        public MetadataSetSuperObject(IMetadataSet builtFrom, IIdentifiableRetrievalManager retrievalManager)
            : base(builtFrom)
        {
            this._builtFrom = builtFrom;
            _metadataStructure =
                retrievalManager.GetIdentifiableObject<IMetadataStructureDefinitionObject>(builtFrom.MsdReference);
            if (builtFrom.DataProviderReference != null)
            {
                _dataProvider = retrievalManager.GetIdentifiableObject<IDataProvider>(builtFrom.DataProviderReference);
            }

            if (builtFrom.Reports != null)
            {
                foreach (IMetadataReport currentMR in builtFrom.Reports)
                {
                    IReportStructure rs = GetReportStructure(currentMR, _metadataStructure.ReportStructures);
                    _reports.Add(new MetadataReportSuperObject(rs, currentMR, retrievalManager));
                }
            }
        }

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        /// <value>
        ///     The built from.
        /// </value>
        public new IMetadataSet BuiltFrom
        {
            get
            {
                return _builtFrom;
            }
        }

        /// <summary>
        ///     Gets the composite objects.
        /// </summary>
        /// <value>
        ///     The composite objects.
        /// </value>
        public new ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                ISet<IMaintainableObject> returnSet = base.CompositeObjects;

                returnSet.Add(_metadataStructure);

                if (_dataProvider != null)
                {
                    returnSet.Add(_dataProvider.MaintainableParent);
                }

                if (_reports != null)
                {
                    foreach (IMetadataReportSuperObject report in _reports)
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
        ///     Gets DataProvider
        /// </summary>
        public IDataProvider DataProvider
        {
            get
            {
                return _dataProvider;
            }
        }

        /// <summary>
        ///     Gets  the metadata structure that defines the structure of this metadata set.
        ///     Mandatory
        /// </summary>
        public IMetadataStructureDefinitionObject MetadataStructure
        {
            get
            {
                return _metadataStructure;
            }
        }

        /// <summary>
        ///     Gets the publication period
        /// </summary>
        public object PublicationPeriod
        {
            get
            {
                return _builtFrom.PublicationPeriod;
            }
        }

        /// <summary>
        ///     Gets the four digit ISo 8601 year of publication
        /// </summary>
        public ISdmxDate PublicationYear
        {
            get
            {
                return _builtFrom.PublicationYear;
            }
        }

        /// <summary>
        ///     Gets  the inclusive start time of the data reported in the metadata set
        /// </summary>
        public ISdmxDate ReportingBeginDate
        {
            get
            {
                return _builtFrom.ReportingBeginDate;
            }
        }

        /// <summary>
        ///     Gets the inclusive end time of the data reported in the metadata set
        /// </summary>
        public ISdmxDate ReportingEndDate
        {
            get
            {
                return _builtFrom.ReportingEndDate;
            }
        }

        /// <summary>
        /// Gets the reports.
        /// </summary>
        public IList<IMetadataReportSuperObject> Reports
        {
            get
            {
                return new List<IMetadataReportSuperObject>(_reports);
            }
        }

        /// <summary>
        ///     Gets the inclusive start time of the validity of the info in the metadata set
        /// </summary>
        public ISdmxDate ValidFromDate
        {
            get
            {
                return _builtFrom.ValidFromDate;
            }
        }

        /// <summary>
        ///     Gets the inclusive end time of the validity of the info in the metadata set
        /// </summary>
        public ISdmxDate ValidToDate
        {
            get
            {
                return _builtFrom.ValidToDate;
            }
        }

        /// <summary>
        /// Gets the report structure.
        /// </summary>
        /// <param name="currentMR">The current report.</param>
        /// <param name="reportStructures">The report structures.</param>
        /// <returns>The report structure</returns>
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

            throw new SdmxSemmanticException("Can not find reference to report structure with id " + currentMR.Id);
        }
    }
}