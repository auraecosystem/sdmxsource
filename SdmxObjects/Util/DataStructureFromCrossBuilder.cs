// -----------------------------------------------------------------------
// <copyright file="DataStructureFromCrossBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Util
{
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure;

    /// <summary>
    ///     The data structure from cross builder.
    /// </summary>
    public class DataStructureFromCrossBuilder : IDataStructureFromCrossBuilder
    {
        /// <summary>
        ///     Builds an object of type <see cref="IDataStructureMutableObject" /> from the specified
        ///     <paramref name="buildFrom" />
        /// </summary>
        /// <param name="buildFrom">
        ///     An <see cref="ICrossSectionalDataStructureMutableObject" /> object to build the output object from
        /// </param>
        /// <returns>
        ///     Object of type <see cref="IDataStructureMutableObject" />
        /// </returns>
        public IDataStructureMutableObject Build(ICrossSectionalDataStructureMutableObject buildFrom)
        {
            var imutableDsd = new DataStructureObjectCore(buildFrom);
            return new DataStructureMutableCore(imutableDsd);
        }
    }
}