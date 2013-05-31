// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BaseReadableDataLocation.cs" company="EUROSTAT">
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
//   The base readable data location.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Util.Io
{
    using System;
    using System.Collections.Concurrent;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    /// The base readable data location.
    /// </summary>
    public abstract class BaseReadableDataLocation : IReadableDataLocation
    {
        #region Fields

        /// <summary>
        /// The disposables
        /// </summary>
        private readonly ConcurrentQueue<IDisposable> _disposables = new ConcurrentQueue<IDisposable>();

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets a guaranteed new input stream on each Property call.  
        /// The input stream will be reading the same underlying data source.
        /// </summary>
        public abstract Stream InputStream { get; }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Closes (and removes if appropriate) any resources that are held open
        /// </summary>
        public void Close()
        {
            this.Dispose();
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        /// <filterpriority>2</filterpriority>
        public void Dispose()
        {
            this.Dispose(true);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds a disposable.
        /// </summary>
        /// <param name="disposable">
        /// The disposable. 
        /// </param>
        protected void AddDisposable(IDisposable disposable)
        {
            this._disposables.Enqueue(disposable);
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        /// <param name="dispose">
        /// If set to true managed resources will be disposed as well. 
        /// </param>
        /// <filterpriority>2</filterpriority>
        protected virtual void Dispose(bool dispose)
        {
            if (dispose)
            {
                while (this._disposables.Count > 0)
                {
                    IDisposable disposable;
                    if (this._disposables.TryDequeue(out disposable))
                    {
                        disposable.Dispose();
                    }
                }
            }
        }

        #endregion
    }
}