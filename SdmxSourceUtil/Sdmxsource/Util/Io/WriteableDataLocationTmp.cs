// --------------------------------------------------------------------------------------------------------------------
// <copyright file="WriteableDataLocationTmp.cs" company="EUROSTAT">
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
//   The writeable data location tmp.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Util.Io
{
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    /// The writeable data location tmp.
    /// </summary>
    public class WriteableDataLocationTmp : ReadableDataLocationTmp, IWriteableDataLocation
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="WriteableDataLocationTmp"/> class.
        /// </summary>
        public WriteableDataLocationTmp()
            : base(URIUtil.TempUriUtil.GetTempFile())
        {
            DeleteOnClose = true;
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the output stream.
        /// </summary>
        public Stream OutputStream
        {
            get
            {
                var output = this.InstanceFile.OpenWrite();
                this.AddDisposable(output);

                return output;
            }
        }

        #endregion
    }
}