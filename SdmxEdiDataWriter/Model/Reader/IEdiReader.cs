// -----------------------------------------------------------------------
// <copyright file="IEdiReader.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2015 by the European Commission, represented by Eurostat. 
// 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
// 
//     This file is part of SdmxEdiParser.
// 
//     SdmxEdiParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
// 
//     SdmxEdiParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
// 
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxEdiParser.  If not, see <http://www.gnu.org/licenses/>.
//     
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.EdiParser.Model.Reader
{
    using Org.Sdmxsource.Sdmx.EdiParser.Constants;

    /// <summary>
    ///     The EDI Reader interface.
    /// </summary>
    public interface IEdiReader : IFileReader
    {
        #region Public Properties

        /// <summary>
        ///     Gets the type of the line.
        /// </summary>
        /// <value>
        ///     The type of the line.
        /// </value>
        EdiPrefix LineType { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        ///     Parses the current line as text
        /// </summary>
        /// <returns>the current line as text</returns>
        string ParseTextString();

        #endregion
    }
}