// -----------------------------------------------------------------------
// <copyright file="IWriterEngine.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxAPI.
// 
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Engine
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Header;

    #endregion

    /// <summary>
    ///     A WriterEngine is capable of writing messages
    /// </summary>
    public interface IWriterEngine : IDisposable
    {
        #region Public Methods and Operators

        /// <summary>
        /// (Optional) Writes a header to the message, any missing mandatory attributes are defaulted.  If a header is required for a message, then this
        ///     call should be the first call on a WriterEngine
        ///     <p/>
        ///     If this method is not called, and a message requires a header, a default header will be generated.
        /// </summary>
        /// <param name="header">
        /// The header.
        /// </param>
        void WriteHeader(IHeader header);

        #endregion
    }
}