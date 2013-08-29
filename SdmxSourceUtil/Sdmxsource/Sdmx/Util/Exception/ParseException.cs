// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ParseException.cs" company="Eurostat">
//   Date Created : 2013-04-01
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   // 
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Exception
{
    #region Using directives

    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;

    #endregion


    /// <summary>
    /// The parse innerException.
    /// </summary>
    [Serializable]
    public class ParseException : SdmxException
    {
        #region Fields

        /// <summary>
        /// The action.
        /// </summary>
        private readonly DatasetActionEnumType action;

        /// <summary>
        /// The artifact.
        /// </summary>
        private readonly ArtifactType artifact;

        /// <summary>
        /// The is query.
        /// </summary>
        private readonly bool isQuery;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ParseException"/> class.
        /// </summary>
        /// <param name="innerException">
        /// The innerException.
        /// </param>
        /// <param name="action_0">
        /// The action_0.
        /// </param>
        /// <param name="isQuery_1">
        /// The is query_1.
        /// </param>
        /// <param name="artifact_2">
        /// The artifact_2.
        /// </param>
        /// <param name="args">
        /// The args.
        /// </param>
        public ParseException(
            Exception innerException, DatasetActionEnumType action_0, bool isQuery_1, ArtifactType artifact_2, params object[] args)
            : base(innerException, null, null, args)
        {
            this.action = action_0;
            this.isQuery = isQuery_1;
            this.artifact = artifact_2;
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the action.
        /// </summary>
        public DatasetActionEnumType Action
        {
            get
            {
                return this.action;
            }
        }

        /// <summary>
        /// Gets the artifact.
        /// </summary>
        public ArtifactType Artifact
        {
            get
            {
                return this.artifact;
            }
        }

        /// <summary>
        /// Gets the error type.
        /// </summary>
        public override string ErrorType
        {
            get
            {
                return "Parse Exception";
            }
        }

        /// <summary>
        /// Gets a value indicating whether query.
        /// </summary>
        public bool Query
        {
            get
            {
                return this.isQuery;
            }
        }

        #endregion
    }
}