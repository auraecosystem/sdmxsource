// -----------------------------------------------------------------------
// <copyright file="BaseReadableDataLocation.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Util.Io
{
    using System;
    using System.Collections.Concurrent;
    using System.IO;

    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    ///     The base readable data location.
    /// </summary>
    public abstract class BaseReadableDataLocation : IReadableDataLocation
    {
        /// <summary>
        ///     The disposables
        /// </summary>
        private readonly ConcurrentQueue<IDisposable> _disposables = new ConcurrentQueue<IDisposable>();

        /// <summary>
        ///     Gets a guaranteed new input stream on each Property call.
        ///     The input stream will be reading the same underlying data source.
        /// </summary>
        public abstract Stream InputStream { get; }

        /// <summary>
        ///     Gets or sets the name. If this ReadableDataLocation originated from a file, then this will be the original file name,
        ///     regardless of where the stream is held.
        ///     This may return null if it is not relevant.
        /// </summary>
        /// <value>
        ///     The name.
        /// </value>
        public string Name { get; protected set; }

        /// <summary>
        ///     Closes (and removes if appropriate) any resources that are held open
        /// </summary>
        public void Close()
        {
            this.Dispose();
        }

        /// <summary>
        ///     Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        /// <filterpriority>2</filterpriority>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        ///     Adds a disposable.
        /// </summary>
        /// <param name="disposable">
        ///     The disposable.
        /// </param>
        protected void AddDisposable(IDisposable disposable)
        {
            this._disposables.Enqueue(disposable);
        }

        /// <summary>
        ///     Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        /// <param name="dispose">
        ///     If set to true managed resources will be disposed as well.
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
    }
}