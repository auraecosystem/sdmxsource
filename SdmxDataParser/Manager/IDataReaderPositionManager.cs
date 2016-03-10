// -----------------------------------------------------------------------
// <copyright file="IDataReaderPositionManager.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.DataParser.Manager
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;

    #endregion

    /// <summary>
    ///     Moves the data reader position backwards or forwards
    /// </summary>
    public interface IDataReaderPositionManager
    {
        /// <summary>
        ///     Moves the data reader engine to the observation at the given index, from the key obtained by the given index
        /// </summary>
        /// <param name="dataReaderEngine">
        ///     The data reader engine
        /// </param>
        /// <param name="datasetIndex">
        ///     The dataset to read the key for
        /// </param>
        /// <param name="keyPosition">
        ///     The key index that the observation belongs to
        /// </param>
        /// <param name="obsNum">
        ///     The observation index in the key
        /// </param>
        /// <returns>
        ///     The observation
        /// </returns>
        IObservation MoveToObs(IDataReaderEngine dataReaderEngine, int datasetIndex, int keyPosition, int obsNum);

        /// <summary>
        ///     Moves the data reader engine to the position at the given index
        /// </summary>
        /// <param name="dataReaderEngine">
        ///     The data reader engine
        /// </param>
        /// <param name="datasetIndex">
        ///     The dataset to read the key for
        /// </param>
        /// <param name="keyPosition">
        ///     The key index in the dataset
        /// </param>
        /// <returns>
        ///     The position
        /// </returns>
        IKeyable MoveToPosition(IDataReaderEngine dataReaderEngine, int datasetIndex, int keyPosition);
    }
}