// -----------------------------------------------------------------------
// <copyright file="IMetadataTargetKeyValuesMutable.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry.IKeyValuesMutable" />
    public interface IMetadataTargetKeyValuesMutable : IKeyValuesMutable
    {
        /// <summary>
        ///     Gets the dataset references.
        /// </summary>
        /// <value>
        ///     The dataset references.
        /// </value>
        IList<IDataSetReferenceMutableObject> DatasetReferences { get; }

        /// <summary>
        ///     Gets the object references.
        /// </summary>
        /// <value>
        ///     The object references.
        /// </value>
        IList<IStructureReference> ObjectReferences { get; }

        /// <summary>
        ///     Adds the dataset reference.
        /// </summary>
        /// <param name="reference">The reference.</param>
        void AddDatasetReference(IDataSetReferenceMutableObject reference);

        /// <summary>
        ///     Adds the object reference.
        /// </summary>
        /// <param name="sref">The arguments preference.</param>
        void AddObjectReference(IStructureReference sref);
    }
}