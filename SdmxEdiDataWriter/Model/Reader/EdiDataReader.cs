// -----------------------------------------------------------------------
// <copyright file="EdiDataReader.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.EdiParser.Model.Reader
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.EdiParser.Model.Document;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Header;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    /// <summary>
    ///     The EDI data reader.
    /// </summary>
    public class EdiDataReader : EdiAbstractPositionalReader, IEdiDataReader
    {
        /// <summary>
        ///     The document position.
        /// </summary>
        private readonly IEdiDocumentPosition _documentPosition;

        /// <summary>
        ///     Initializes a new instance of the <see cref="EdiDataReader" /> class.
        /// </summary>
        /// <param name="dataFile">
        ///     The data file.
        /// </param>
        /// <param name="documentPosition">
        ///     The document position.
        /// </param>
        /// <param name="ediMetadata">
        ///     The EDI metadata.
        /// </param>
        public EdiDataReader(
            IReadableDataLocation dataFile, 
            IEdiDocumentPosition documentPosition, 
            IEdiMetadata ediMetadata)
            : base(dataFile, documentPosition, ediMetadata)
        {
            this._documentPosition = documentPosition;
        }

        /// <summary>
        ///     Gets the dataset attributes.
        /// </summary>
        /// <value>
        ///     The dataset attributes.
        /// </value>
        public IList<IKeyValue> DatasetAttributes
        {
            get
            {
                return this._documentPosition.DatasetAttributes;
            }
        }

        /// <summary>
        ///     Gets the data set header for the data that this reader is reading.
        /// </summary>
        /// <value>
        ///     The data set header object.
        /// </value>
        public IDatasetHeader DataSetHeaderObject
        {
            get
            {
                string datasetId = this._documentPosition.DatasetId;
                DatasetAction datasetAction = this._documentPosition.DatasetAction;
                string dsdId = this._documentPosition.DataStructureIdentifier;

                IStructureReference dsdRef = new StructureReferenceImpl(
                    this.MessageAgency, 
                    dsdId, 
                    MaintainableObject.DefaultVersion, 
                    SdmxStructureEnumType.Dsd);

                IDatasetStructureReference structureReference = new DatasetStructureReferenceCore(dsdRef);

                return new DatasetHeaderCore(datasetId, datasetAction, structureReference);
            }
        }

        /// <summary>
        ///     Gets the missing value.
        /// </summary>
        /// <value>
        ///     The missing value.
        /// </value>
        public string MissingValue
        {
            get
            {
                return this._documentPosition.MissingValue;
            }
        }

        /// <summary>
        ///     Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="managed">
        ///     <c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only
        ///     unmanaged resources.
        /// </param>
        protected override void Dispose(bool managed)
        {
            if (managed)
            {
                this.DataFile.Close();
            }

            base.Dispose(managed);
        }
    }
}