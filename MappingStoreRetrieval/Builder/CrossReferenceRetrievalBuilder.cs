// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CrossReferenceRetrievalBuilder.cs" company="Eurostat">
//   Date Created : 2013-03-04
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The cross reference retrieval builder.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Builder
{
    using System.Collections.Generic;
    using System.Configuration;

    using Estat.Sri.MappingStoreRetrieval.Manager;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Mutable;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     The cross reference retrieval builder.
    /// </summary>
    public class CrossReferenceRetrievalBuilder : ICrossReferenceRetrievalBuilder
    {
        #region Fields

        /// <summary>
        /// The _allowed dataflows.
        /// </summary>
        private readonly ICollection<IMaintainableRefObject> _allowedDataflows;

        /// <summary>
        /// The _connection string.
        /// </summary>
        private readonly ConnectionStringSettings _connectionString;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CrossReferenceRetrievalBuilder"/> class. 
        /// </summary>
        /// <param name="connectionString">
        /// The connection String.
        /// </param>
        /// <param name="allowedDataflows">
        /// The allowed Dataflows.
        /// </param>
        public CrossReferenceRetrievalBuilder(ConnectionStringSettings connectionString, ICollection<IMaintainableRefObject> allowedDataflows)
        {
            this._connectionString = connectionString;
            this._allowedDataflows = allowedDataflows;
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Builds <see cref="ICrossReferenceMutableRetrievalManager"/> from <paramref name="buildFrom"/>
        /// </summary>
        /// <param name="buildFrom">
        /// The <see cref="ISdmxMutableObjectRetrievalManager"/>
        /// </param>
        /// <returns>
        /// The <see cref="ICrossReferenceMutableRetrievalManager"/>
        /// </returns>
        /// <exception cref="BuilderException">
        /// - If anything goes wrong during the build process
        /// </exception>
        public ICrossReferenceMutableRetrievalManager Build(ISdmxMutableObjectRetrievalManager buildFrom)
        {
            return new CrossReferenceRetrievalManager(buildFrom, this._connectionString, this._allowedDataflows, StructureQueryDetail.Full);
        }

        /// <summary>
        /// Build a <see cref="ICrossReferenceMutableRetrievalManager"/> from the specified <paramref name="retrievalManager"/> for retrieving stub artefacts
        /// </summary>
        /// <param name="retrievalManager">
        /// The retrieval manager.
        /// </param>
        /// <returns>
        /// The <see cref="ICrossReferenceMutableRetrievalManager"/>.
        /// </returns>
        public ICrossReferenceMutableRetrievalManager BuildStub(ISdmxMutableObjectRetrievalManager retrievalManager)
        {
            return new CrossReferenceRetrievalManager(retrievalManager, this._connectionString, this._allowedDataflows, StructureQueryDetail.AllStubs);
        }

        #endregion
    }
}