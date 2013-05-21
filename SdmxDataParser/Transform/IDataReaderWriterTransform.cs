// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataReaderWriterTransform.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   TODO
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.SdmxDataParser.Transform
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;

    #endregion


    /// <summary>
    /// TODO
    /// </summary>
    public interface IDataReaderWriterTransform
    {
        #region Public Methods and Operators

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="dataReaderEngine">
        /// The data reader engine
        /// </param>
        /// <param name="dataWriterEngine">
        /// The data writer engine
        /// </param>
        /// <param name="includeObs">
        /// The include observation
        /// </param>
        /// <param name="maxObs">
        /// The max observation
        /// </param>
        /// <param name="dateFrom">
        /// The date from
        /// </param>
        /// <param name="dateTo">
        /// The date to
        /// </param>
        /// <param name="copyHeader">
        /// The copy header
        /// </param>
        /// <param name="closeWriter">
        /// The close writer
        /// </param>
        void CopyToWriter(IDataReaderEngine dataReaderEngine, 
                          IDataWriterEngine dataWriterEngine, 
                          bool includeObs, 
                          int maxObs, 
                          DateTime dateFrom, 
                          DateTime dateTo, 
                          bool copyHeader, 
                          bool closeWriter);

        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="dataReaderEngine">
        /// The data reader engine
        /// </param>
        /// <param name="dataWriterEngine">
        /// The data writer engine
        /// </param>
        /// <param name="pivotDimension">
        /// The pivot dimension
        /// </param>
        /// <param name="includeObs">
        /// The include observation
        /// </param>
        /// <param name="maxObs">
        /// The max observation
        /// </param>
        /// <param name="dateFrom">
        /// The date from
        /// </param>
        /// <param name="dateTo">
        /// The date to
        /// </param>
        /// <param name="includeHeader">
        /// The include header
        /// </param>
        /// <param name="closeOnCompletion">
        /// The closeon completion
        /// </param>
        void CopyDatasetToWriter(IDataReaderEngine dataReaderEngine,
                                 IDataWriterEngine dataWriterEngine,
                                 string pivotDimension,
                                 bool includeObs,
                                 int maxObs,
                                 DateTime dateFrom,
                                 DateTime dateTo,
                                 bool includeHeader,
                                 bool closeOnCompletion);
        
        /// <summary>
        /// Copies the data held in the data reader engine to the data writer engine verbatium.
        /// <p/>
        /// This will make an initial call on the reader engine to reset the position back to the start to ensure a full copy
        /// <p/>
        /// The writer engine will be closed on completion, the reader engine will NOT be closed
        /// </summary>
        /// <param name="dataReaderEngine">
        /// The reader engine to read the data from
        /// </param>
        /// <param name="dataWriterEngine">
        /// The writer engine to write the data to
        /// </param>
        /// <param name="copyHeader">
        /// The copy header
        /// </param>
        /// <param name="closeWriter">
        /// The close writer
        /// </param>
        void CopyToWriter(IDataReaderEngine dataReaderEngine, 
                          IDataWriterEngine dataWriterEngine, 
                          bool copyHeader, 
                          bool closeWriter);

        /// <summary>
        /// Copies the data held in the data reader engine to the data writer engine - pivoting the data on the dimension supplied.
        /// <p/>
        /// This will make an initial call on the reader engine to reset the position back to the start to ensure a full copy
        /// <p/>
        /// The writer engine will be closed on completion, the reader engine will NOT be closed
        /// </summary>
        /// <param name="dataReaderEngine">
        /// The reader engine to read the data from
        /// </param>
        /// <param name="dataWriterEngine">
        /// The writer engine to write the data to
        /// </param>
        /// <param name="pivotDimension">
        /// The pivot dimension
        /// </param>
        /// <param name="closeWriter">
        /// The close writer
        /// </param>
        void CopyToWriter(IDataReaderEngine dataReaderEngine, 
                          IDataWriterEngine dataWriterEngine, 
                          string pivotDimension, 
                          bool closeWriter);

        /// <summary>
        /// Writes the keyable to the writer engine, if the key is a series then it will also write any observations under the series
        /// </summary>
        /// <param name="dataReaderEngine">
        /// The data reader engine
        /// </param>
        /// <param name="dataWriterEngine">
        /// The data writer engine
        /// </param>
        /// <param name="keyable">
        /// </param>
        /// <param name="maxObs">
        /// If 0 or null then do not output observations, if less then 0 then there is no limit, if greater then 0 then limit the max obs to this number
        /// </param>
        void WriteKeyableToWriter(IDataReaderEngine dataReaderEngine, 
                                  IDataWriterEngine dataWriterEngine, 
                                  IKeyable keyable, 
                                  int maxObs);
       
        /// <summary>
        /// Writes the keyable to the writer engine, if the key is a series then it will also write any observations under the series.
        /// <p/>
        /// Only writes the observations that fall between the two date parameters
        /// </summary>
        /// <param name="dataReaderEngine">
        /// The data reader engine
        /// </param>
        /// <param name="dataWriterEngine">
        /// The data writer engine
        /// </param>
        /// <param name="keyable">
        /// The keyable
        /// </param>
        /// <param name="maxObs">
        /// If 0 then do not output observations, if null or less then 0 then there is no limit, if greater then 0 then limit the max obs to this number
        /// </param>
        /// <param name="dateFrom">
        /// The date from
        /// </param>
        /// <param name="dateTo">
        /// The date to
        /// </param>
        void WriteKeyableToWriter(IDataReaderEngine dataReaderEngine, 
                                  IDataWriterEngine dataWriterEngine, 
                                  IKeyable keyable, 
                                  int maxObs, 
                                  DateTime dateFrom, 
                                  DateTime dateTo);

        /// <summary>
        /// Writes the observation to the writer engine
        /// </summary>
        /// <param name="dataWriterEngine">
        /// The data writer engine
        /// </param>
        /// <param name="keyable">
        /// The keyable
        /// </param>
        /// <param name="obs">
        /// The observation
        /// </param>
        void WriteObsToWriter(IDataWriterEngine dataWriterEngine, 
                              IKeyable keyable, 
                              IObservation obs);

        #endregion
    }
}
