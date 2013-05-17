// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SdmxDataQueryFormat.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The sdmxdata query format implementation.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace SdmxQueryBuilder.Model
{

    #region Using Directives

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;

    #endregion

    /// <summary>
    /// TODO
    /// </summary>
    public class SdmxDataQueryFormat : IDataQueryFormat<SdmxDataQueryFormat>
    {

        #region Fields

        private readonly SdmxSchema _version;

        #endregion


        #region Constructors and Destructors

        /// <summary>
        /// Creates SdmxData query format from a version
        /// </summary>
        /// <param name="version">
        /// The version
        /// </param>
        public SdmxDataQueryFormat(SdmxSchema version)
        {
            this._version = version;

            if (version == null)
            {
                throw new ArgumentNullException("version");
            }
        }

        #endregion


        #region Public Properties

        /// <summary>
        /// Get the version
        /// </summary>
        public SdmxSchema Version
        {
            get
            {
                return _version;
            }
        }

        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// Get the version string
        /// </summary>
        /// <returns>
        /// The version string
        /// </returns>
        public override string ToString()
        {
            return _version.ToString();
        }

        #endregion

    }
}
