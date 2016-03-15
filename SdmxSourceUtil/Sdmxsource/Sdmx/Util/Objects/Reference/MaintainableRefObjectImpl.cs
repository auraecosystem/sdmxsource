// -----------------------------------------------------------------------
// <copyright file="MaintainableRefObjectImpl.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Util.Objects.Reference
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     The maintainable ref object impl.
    /// </summary>
    [Serializable]
    public class MaintainableRefObjectImpl : IMaintainableRefObject
    {
        /// <summary>
        ///     The _agency id.
        /// </summary>
        private string _agencyId;

        /// <summary>
        ///     The _id.
        /// </summary>
        private string _id;

        /// <summary>
        ///     The _version.
        /// </summary>
        private string _version;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MaintainableRefObjectImpl" /> class.
        /// </summary>
        public MaintainableRefObjectImpl()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MaintainableRefObjectImpl" /> class.
        /// </summary>
        /// <param name="agencyId">
        ///     The agency id.
        /// </param>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <param name="version">
        ///     The version1.
        /// </param>
        public MaintainableRefObjectImpl(string agencyId, string id, string version)
        {
            // DO NOT SET EMPTY STRINGS
            if (!string.IsNullOrWhiteSpace(agencyId))
            {
                this._agencyId = agencyId;
            }

            if (!string.IsNullOrWhiteSpace(id))
            {
                this._id = id;
            }

            if (!string.IsNullOrWhiteSpace(version))
            {
                this._version = version;
            }
        }

        /// <summary>
        ///     Gets or sets the agency id.
        /// </summary>
        public virtual string AgencyId
        {
            get
            {
                return this._agencyId;
            }

            set
            {
                this._agencyId = !string.IsNullOrWhiteSpace(value) ? value : null;
            }
        }

        /// <summary>
        ///     Gets or sets the maintainable id.
        /// </summary>
        public virtual string MaintainableId
        {
            get
            {
                return this._id;
            }

            set
            {
                this._id = !string.IsNullOrWhiteSpace(value) ? value : null;
            }
        }

        /// <summary>
        ///     Gets or sets the version1.
        /// </summary>
        public virtual string Version
        {
            get
            {
                return this._version;
            }

            set
            {
                this._version = !string.IsNullOrWhiteSpace(value) ? value : null;
            }
        }

        /// <summary>
        ///     Determines whether the specified <see cref="IMaintainableRefObject" /> is equal to the current
        ///     <see cref="MaintainableRefObjectImpl" />.
        /// </summary>
        /// <returns>
        ///     true if the specified <see cref="IMaintainableRefObject" /> is equal to the current
        ///     <see cref="MaintainableRefObjectImpl" />; otherwise, false.
        /// </returns>
        /// <param name="obj">
        ///     The <see cref="IMaintainableRefObject" /> to compare with the current
        ///     <see cref="MaintainableRefObjectImpl" />.
        /// </param>
        /// <filterpriority>2</filterpriority>
        public override bool Equals(object obj)
        {
            var that = obj as IMaintainableRefObject;
            if (that == null)
            {
                return false;
            }

            return string.Equals(this._agencyId, that.AgencyId) && string.Equals(this._id, that.MaintainableId)
                   && string.Equals(this._version, that.Version);
        }

        /// <summary>
        ///     Serves as a hash function for a particular type.
        /// </summary>
        /// <returns>
        ///     A hash code for the current <see cref="MaintainableRefObjectImpl" />.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        /// <summary>
        ///     The has agency id.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public virtual bool HasAgencyId()
        {
            return !string.IsNullOrWhiteSpace(this._agencyId);
        }

        /// <summary>
        ///     The has maintainable id.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public virtual bool HasMaintainableId()
        {
            return !string.IsNullOrWhiteSpace(this._id);
        }

        /// <summary>
        ///     Has version.
        /// </summary>
        /// <returns>
        ///     The <see cref="bool" />.
        /// </returns>
        public virtual bool HasVersion()
        {
            return !string.IsNullOrWhiteSpace(this._version);
        }

        /// <summary>
        ///     Returns a <see cref="T:System.String" /> that represents the current <see cref="MaintainableRefObjectImpl" />.
        /// </summary>
        /// <returns>
        ///     A <see cref="T:System.String" /> that represents the current <see cref="MaintainableRefObjectImpl" />.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        public override string ToString()
        {
            string returnString = string.Empty;
            string concat = string.Empty;
            if (this._agencyId != null)
            {
                returnString += "agency: " + this._agencyId;
                concat = ", ";
            }

            if (this._id != null)
            {
                returnString += concat + "id: " + this._id;
                concat = ", ";
            }

            if (this._version != null)
            {
                returnString += concat + "version: " + this._version;
            }

            if (returnString.Length > 0)
            {
                return returnString;
            }

            return "Empty Reference (no parameters defined)";
        }
    }
}