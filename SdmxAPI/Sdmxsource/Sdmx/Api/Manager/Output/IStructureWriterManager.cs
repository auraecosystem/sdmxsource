// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IStructureWriterManager.cs" company="EUROSTAT">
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
// The structure writing manager is responsible for writing SdmxBean objects to an output stream as SDMX / EDI documents.
// <p/>
// The Interface gives options for the type of SDMX document to be output
// @author Matt Nelson
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Manager.Output
{
    #region Using directives

    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.Header;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    /// The structure writing manager is responsible for writing SdmxBean objects to an output stream as SDMX / EDI documents.
    /// <p/>
    /// The Interface gives options for the type of SDMX document to be output 
    /// </summary>
    public interface IStructureWriterManager
    {
        #region Public Methods and Operators

        /// <summary>
        /// Writes the contents of the beans out to the output stream in the format specified.
        /// <p/>
        /// Will write the header information contained within the SdmxBeans container if there is a header present.  If the header
        /// is not present a default header will be created
        /// </summary>
        /// <param name="sdmxObjects">
        /// The objects to write to the output stream
        /// </param>
        /// <param name="outputFormat">
        /// The output format of the message (required)
        /// </param>
        /// <param name="outPutStream">
        /// The stream to write to, the stream is closed on completion, this can be null if not required (i.e the outputFormat
        /// may contain a writer)
        /// </param>
        void WriteStructures(ISdmxObjects sdmxObjects, IStructureFormat outputFormat, Stream outPutStream);

        /// <summary>
        /// Writes the contents of the bean out to the output stream in the version specified.
        /// </summary>
        /// <param name="maintainableObject">
        /// The objects to write to the output stream
        /// </param>
        /// <param name="header">
        /// Header can be null, if null will create a default header
        /// </param>
        /// <param name="outputFormat">
        /// The output format of the message (required)
        /// </param>
        /// <param name="outPutStream">
        /// The stream to write to, the stream is NOT closed on completion, this can be null if not required (i.e the outputFormat
        /// may contain a writer)
        /// </param>
        void WriteStructure(IMaintainableObject maintainableObject, IHeader header, IStructureFormat outputFormat, Stream outPutStream);
        
        #endregion
    }
}
