// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IErrorWriterManager.cs" company="EUROSTAT">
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
//  Responsible for writing error messages in the format given
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Output
{
    #region Using directives

    using System;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Model;

    #endregion

    /// <summary>
    /// Responsible for writing error messages in the format given
    /// </summary>
    public interface IErrorWriterManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Writes the exception to the output stream
        /// </summary>
        /// <param name="ex">
        /// The exception
        /// </param>
        /// <param name="outPutStream">
        /// The stream to write the error response to
        /// </param>
        /// <param name="outputFormat">
        /// The format to write the error message in
        /// </param>
        /// <returns>
        /// The HTTP status code based on the error type
        /// </returns>
        int WriteError(Exception ex, Stream outPutStream, IErrorFormat outputFormat);

        #endregion

    }
}
