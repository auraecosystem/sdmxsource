// -----------------------------------------------------------------------
// <copyright file="EdiReaderDataEngine.cs" company="Eurostat">
//   Date Created : 2014-07-22
//   Copyright (c) 2014 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.EdiParser.Engine.Reader
{
    using System.Collections.Generic;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.EdiParser.Model.Reader;
    using Org.Sdmxsource.Sdmx.EdiParser.Util;

    /// <summary>
    /// The SDMX-EDI (aka GESMES/TS) data reader.
    /// </summary>
    public class EdiReaderDataEngine : IDataReaderEngine
    {
        /// <summary>
        /// The sibling group
        /// </summary>
        private string _siblingGroup = EDIUtil.SiblingGroupId;

        /// <summary>
        /// The _disposed
        /// </summary>
        private bool _disposed;

        private IObservation currentObs;

        private IEdiDataReader ediDataReader;

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);

        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="managed"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        protected virtual void Dispose(bool managed)
        {
            if (!this._disposed)
            {
                if (managed)
                {
                    
                }

                this._disposed = true;
            }
        }

        /// <summary>
        ///     Gets the header information for the current dataset.  This may contain references to the data structure, dataflow, or provision agreement that this data is for
        /// </summary>
        /// <value> </value>
        public IDatasetHeader CurrentDatasetHeader
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the current Keyable entry in the dataset, if there has been no initial call to moveNextKeyable, then null will be returned.
        /// </summary>
        /// <value> </value>
        public IKeyable CurrentKey
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        /// Gets the dataflow that this reader engine is currently reading data for.
        /// This is not guaranteed to return a DataflowBean, as it may be unknown or not applicable, in this case null will be returned
        /// Note this will return null unless there has been a call to moveNextDataset(), this Dataflow returned by this method call may change when reading a new dataset
        /// </summary>
        public IDataflowObject Dataflow
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the current Observation for the current Key-able.
        ///     <p />
        ///     Gets null if any of the following conditions are met:
        ///     <ul>
        ///         <li><see cref="IDataReaderEngine.CurrentKey"/> returns null</li>
        ///         <li><see cref="IDataReaderEngine.CurrentKey"/> returns a Key-able which defines a GroupKey</li>
        ///         <li><see cref="IDataReaderEngine.MoveNextKeyable"/> has been called with no subsequent call to <see cref="IDataReaderEngine.MoveNextObservation"/></li>
        ///         <li><see cref="IDataReaderEngine.MoveNextObservation"/> was called and returned false</li>
        ///     </ul>
        /// </summary>
        /// <value> the next observation value </value>
        public IObservation CurrentObservation
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the data structure definition that this reader engine is currently reading data for
        ///     <p />
        ///     Note this will return null unless there has been a call to moveNextDataset(), this KeyFamily returned by this method call may change when reading a new dataset
        /// </summary>
        /// <value> </value>
        public IDataStructureObject DataStructure
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the attributes available for the current dataset
        /// </summary>
        /// <value> a copy of the list, returns an empty list if there are no dataset attributes </value>
        public IList<IKeyValue> DatasetAttributes
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the current dataset index the iterator position is at within the data source.
        ///     <p />
        ///     Index starts at -1, (no datasets have been read)
        /// </summary>
        /// <value> </value>
        public int DatasetPosition
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the header of the datasource that this reader engine is reading data for.  The header is related to the message and not an individual dataset
        /// </summary>
        /// <value> </value>
        public IHeader Header
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the current Keyable index the iterator position is at within the Data Set
        ///     <p />
        ///     Index starts at -1 - (no Keys have been Read)
        /// </summary>
        public int KeyablePosition
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Gets the current Observation index the iterator position is at within the current Keyable being read.
        ///     <p />
        ///     Index starts at -1 (no observations have been read - meaning getCurrentObservation() will return null
        /// </summary>
        /// <value> </value>
        public int ObsPosition
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        /// Gets the provision agreement that this data is for.
        /// </summary>
        /// <value>
        /// The provision agreement.
        /// </value>
        /// <remarks>This is not guaranteed to return a ProvisionAgreementBean, as it may be unknown or not applicable, in this case null will be returned
        /// Note this will return null unless there has been a call to <see cref="IDataReaderEngine.MoveNextDataset"/>, this Provision Agreement returned by this method call may change when reading a new dataset
        /// </remarks>
        public IProvisionAgreementObject ProvisionAgreement
        {
            get
            {
                throw new System.NotImplementedException();
            }
        }

        /// <summary>
        ///     Closes the reader engine, and releases all resources.
        /// </summary>
        public void Close()
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Copies the entire dataset that the reader is reading, to the output stream (irrespective of current position)
        /// </summary>
        /// <param name="outputStream">
        /// output stream to copy data to
        /// </param>
        public void CopyToOutputStream(Stream outputStream)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        ///     Creates a copy of this data reader engine, the copy is another iterator over the same source data
        /// </summary>
        /// <returns>
        ///     The <see cref="IDataReaderEngine" /> .
        /// </returns>
        public IDataReaderEngine CreateCopy()
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        ///     Gets a value indicating whether the there are any more datasets in the data source
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public bool MoveNextDataset()
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        ///     Gets a value indicating whether the there are any more keys in the dataset
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public bool MoveNextKeyable()
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        ///     If this reader is in a series, this will return true if the series has any more observation values.
        /// </summary>
        /// <returns> true if series has more observation values </returns>
        public bool MoveNextObservation()
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        ///     Moves the read position back to the start of the Data Set (<see cref="IDataReaderEngine.KeyablePosition"/> moved back to -1)
        /// </summary>
        public void Reset()
        {
            throw new System.NotImplementedException();
        }
    }
}