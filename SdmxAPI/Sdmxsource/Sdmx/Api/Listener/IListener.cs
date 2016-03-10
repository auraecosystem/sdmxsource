// -----------------------------------------------------------------------
// <copyright file="IListener.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Listener
{
    /// <summary>
    ///     A class that can listen for actions and be invoked.
    /// </summary>
    /// <typeparam name="T">
    ///     The type to listen
    /// </typeparam>
    public interface IListener<in T>
    {
        /// <summary>
        ///     Listens for changes to object of type T and is notified on change and is passed in T.
        /// </summary>
        /// <param name="obj">
        ///     The type of object to listen to.
        /// </param>
        void Invoke(T obj);
    }
}