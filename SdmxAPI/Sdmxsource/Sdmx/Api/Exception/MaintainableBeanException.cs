// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MaintainableObjectException.cs" company="EUROSTAT">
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
//   The maintainable Object exception.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using directives

    using System;
    using System.Text;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    #endregion

    /// <summary>
    ///     The maintainable Object exception.
    /// </summary>
    [Serializable]
    public class MaintainableBeanException : SdmxException
    {
        #region Fields

        /// <summary>
        ///     The _agency id.
        /// </summary>
        private readonly string _agencyId;

        /// <summary>
        ///     The _id.
        /// </summary>
        private readonly string _id;

        /// <summary>
        ///     The _structure enum type.
        /// </summary>
        private readonly SdmxStructureType _structureEnumType;

        /// <summary>
        ///     The _version.
        /// </summary>
        private readonly string _version;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MaintainableObjectException"/> class.
        /// </summary>
        /// <param name="exception">
        /// The exception.
        /// </param>
        /// <param name="structureEnumType">
        /// The structure enum type 0.
        /// </param>
        /// <param name="agencyId">
        /// The agency id 1.
        /// </param>
        /// <param name="id">
        /// The id 2.
        /// </param>
        /// <param name="version">
        /// The version 3.
        /// </param>
        public MaintainableBeanException(Exception exception, SdmxStructureType structureEnumType, string agencyId, string id, string version)
            : base(exception, "Error with maintainable artefact of type '" + structureEnumType.GetType() + "' and identifiers '"
                   + GetAgencyId(agencyId) + ":" + GetId(id) + "(" + GetVersion(version) + ")'")
        {
            this._agencyId = agencyId;
            this._id = id;
            this._version = version;
            this._structureEnumType = structureEnumType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MaintainableObjectException"/> class.
        /// </summary>
        /// <param name="exception">
        /// The exception.
        /// </param>
        /// <param name="maintainableObject">
        /// The maintainable object.
        /// </param>
        public MaintainableBeanException(Exception exception, IMaintainableObject maintainableObject)
            : this(
                exception, 
                maintainableObject.StructureType, 
                maintainableObject.AgencyId, 
                maintainableObject.Id, 
                maintainableObject.Version)
        {
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///     Gets the agency id.
        /// </summary>
        public string AgencyId
        {
            get
            {
                return this._agencyId;
            }
        }

        /// <summary>
        ///     Gets the error type.
        /// </summary>
        public override string ErrorType
        {
            get
            {
                return "Maintainable Object Exception";
            }
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public string Id
        {
            get
            {
                return this._id;
            }
        }

        /// <summary>
        ///     Gets the structure enum type.
        /// </summary>
        public SdmxStructureType StructureEnumType
        {
            get
            {
                return this._structureEnumType;
            }
        }

        /// <summary>
        ///     Gets the version.
        /// </summary>
        public string Version
        {
            get
            {
                return this._version;
            }
        }

        public override SdmxErrorCode SdmxErrorCode
        {
            get
            {
                return SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.InternalServerError);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The get agency id.
        /// </summary>
        /// <param name="agencyId0">
        /// The agency id 0.
        /// </param>
        /// <returns>
        /// The <see cref="string"/> .
        /// </returns>
        private static string GetAgencyId(string agencyId0)
        {
            if (string.IsNullOrEmpty(agencyId0))
            {
                return "agency missing";
            }

            return agencyId0;
        }

        /// <summary>
        /// The get id.
        /// </summary>
        /// <param name="id0">
        /// The id 0.
        /// </param>
        /// <returns>
        /// The <see cref="string"/> .
        /// </returns>
        private static string GetId(string id0)
        {
            if (string.IsNullOrEmpty(id0))
            {
                return "id missing";
            }

            return id0;
        }

        /// <summary>
        /// Returns the specified <paramref name="version0"/> if it is not null or empty; otherwise <see cref="MaintainableObject.DefaultVersion"/>.
        /// </summary>
        /// <param name="version0">
        /// The version.
        /// </param>
        /// <returns>
        /// The specified <paramref name="version0"/> if it is not null or empty; otherwise <see cref="MaintainableObject.DefaultVersion"/>.
        /// </returns>
        private static string GetVersion(string version0)
        {
            return string.IsNullOrEmpty(version0) ? MaintainableObject.DefaultVersion : version0;
        }

        #endregion
    }
}