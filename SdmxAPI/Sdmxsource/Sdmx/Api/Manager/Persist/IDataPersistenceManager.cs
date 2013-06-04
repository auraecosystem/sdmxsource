// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataPersistenceManager.cs" company="EUROSTAT">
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
//   Manages the persistence of data obtained from a DataReaderEngine
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Manager.Persist
{
    #region Using directives

    using Org.Sdmxsource.Sdmx.Api.Engine;

    #endregion

    /// <summary>
    ///     Manages the persistence of data obtained from a DataReaderEngine
    /// </summary>
    public interface IDataPersistenceManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Persists the data obtainable from the DataReaderEngine
        /// </summary>
        /// <param name="dataReader">
        /// - the reader to read the data in
        /// </param>
        void Persist(IDataReaderEngine dataReader);

        #endregion
    }
}