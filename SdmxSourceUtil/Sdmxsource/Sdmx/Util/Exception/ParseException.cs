// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ParseException.cs" company="EUROSTAT">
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
//   The parse innerException.
// </summary>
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