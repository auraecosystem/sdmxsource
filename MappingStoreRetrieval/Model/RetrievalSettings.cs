// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RetrievalSettings.cs" company="Eurostat">
//   Date Created : 2013-02-22
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The retrieval settings.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Model
{
    using System.Collections.Generic;

    using Estat.Sri.MappingStoreRetrieval.Manager;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    /// The retrieval settings.
    /// </summary>
    public class RetrievalSettings
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RetrievalSettings"/> class. 
        /// </summary>
        /// <param name="crossReference">
        /// The cross Reference resolve manager. This has to match the <see cref="StructureQueryDetail.Full"/>
        /// </param>
        public RetrievalSettings(ICrossReferenceMutableRetrievalManager crossReference)
            : this(crossReference, StructureQueryDetail.Full)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RetrievalSettings"/> class. 
        /// </summary>
        /// <param name="crossReference">
        /// The cross Reference resolve manager. This has to match the <paramref name="queryDetail"/>
        /// </param>
        /// <param name="queryDetail">
        /// The query Detail. This has to match the <paramref name="crossReference"/>
        /// </param>
        public RetrievalSettings(ICrossReferenceMutableRetrievalManager crossReference, StructureQueryDetail queryDetail)
            : this(null, crossReference, queryDetail)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RetrievalSettings"/> class. 
        /// </summary>
        /// <param name="allowedDataflows">
        /// The allowed Dataflows. A value of <c>null</c> indicates that all dataflows are allowed.
        /// </param>
        /// <param name="crossReference">
        /// The cross Reference resolve manager. This has to match the <paramref name="queryDetail"/>
        /// </param>
        /// <param name="queryDetail">
        /// The query Detail. This has to match the <paramref name="crossReference"/>
        /// </param>
        public RetrievalSettings(ICollection<IMaintainableRefObject> allowedDataflows, ICrossReferenceMutableRetrievalManager crossReference, StructureQueryDetail queryDetail)
        {
            this.QueryDetail = queryDetail;
            this.CrossReference = crossReference;
            this.AllowedDataflows = allowedDataflows;
        }

        #region Public Properties

        /// <summary>
        /// Gets the allowed dataflows. 
        /// </summary>
        public ICollection<IMaintainableRefObject> AllowedDataflows { get; private set; }

        /// <summary>
        /// Gets the cross Reference resolve manager.
        /// </summary>
        public ICrossReferenceMutableRetrievalManager CrossReference { get; private set; }

        /// <summary>
        /// Gets a value indicating whether has allowed dataflows.
        /// </summary>
        public bool HasAllowedDataflows
        {
            get
            {
                return this.AllowedDataflows != null;
            }
        }

        /// <summary>
        /// Gets the <see cref="StructureQueryDetail"/> which controls if the output will include details or not.
        /// </summary>
        public StructureQueryDetail QueryDetail { get; private set; }

        #endregion
    }
}