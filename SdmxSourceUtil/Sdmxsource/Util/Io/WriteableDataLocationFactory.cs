// -----------------------------------------------------------------------
// <copyright file="WriteableDataLocationFactory.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    ///     The writable data location factory.
    /// </summary>
    public class WriteableDataLocationFactory : IWriteableDataLocationFactory
    {
        /// <summary>
        ///     Returns a write-able data location, where data can be written to for temporary purposes
        /// </summary>
        /// <returns>The <see cref="IWriteableDataLocation" /></returns>
        public IWriteableDataLocation GetTemporaryWriteableDataLocation()
        {
            return new WriteableDataLocationTmp();
        }
    }
}