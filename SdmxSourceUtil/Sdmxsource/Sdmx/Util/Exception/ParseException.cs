// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ParseException.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The parse innerException.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Util.Exception
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;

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

        ///////////// <summary>
        ///////////// Initializes a new instance of the <see cref="ParseException"/> class.
        ///////////// </summary>
        ///////////// <param name="exceptionCode">
        ///////////// The innerException code.
        ///////////// </param>
        ///////////// <param name="args">
        ///////////// The args.
        ///////////// </param>
        //////////public ParseException(ExceptionCode exceptionCode, params object[] args)
        //////////    : base(exceptionCode, null, null, args)
        //////////{
        //////////}

        ///////////// <summary>
        ///////////// Initializes a new instance of the <see cref="ParseException"/> class.
        ///////////// </summary>
        ///////////// <param name="innerException">
        ///////////// The innerException.
        ///////////// </param>
        ///////////// <param name="exceptionCode">
        ///////////// The innerException code.
        ///////////// </param>
        ///////////// <param name="args">
        ///////////// The args.
        ///////////// </param>
        //////////public ParseException(Exception innerException, ExceptionCode exceptionCode, params object[] args)
        //////////    : base(exceptionCode, null, innerException, args)
        //////////{
        //////////}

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