// -----------------------------------------------------------------------
// <copyright file="SdmxReferenceException.cs" company="EUROSTAT">
//   Date Created : 2013-05-10
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    #region Using directives

    using System;
    using System.Runtime.Serialization;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    #endregion

    /// <summary>
    ///     A reference exception is thrown when a cross referenced structure can not be resolved
    /// </summary>
    [Serializable]
    public class SdmxReferenceException : SdmxSemmanticException
    {
        /// <summary>
        ///     The _referenced from.
        /// </summary>
        private readonly IIdentifiableObject _referencedFrom;

        /// <summary>
        ///     The _reference to.
        /// </summary>
        private readonly IStructureReference _referenceTo;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxReferenceException" /> class.
        /// </summary>
        public SdmxReferenceException()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxReferenceException" /> class.
        ///     Creates Exception from a reference to
        /// </summary>
        /// <param name="referenceTo">
        ///     The reference to
        /// </param>
        public SdmxReferenceException(IStructureReference referenceTo)
            : base(GetErrorString(null, referenceTo))
        {
            this._referenceTo = referenceTo;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxReferenceException" /> class.
        ///     Creates Exception from a reference to
        /// </summary>
        /// <param name="innerException">The inner exception.</param>
        /// <param name="referenceTo">The reference to</param>
        public SdmxReferenceException(Exception innerException, IStructureReference referenceTo)
            : base(GetErrorString(null, referenceTo), innerException)
        {
            this._referenceTo = referenceTo;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxReferenceException" /> class.
        ///     Creates Exception from a reference from and a reference to
        /// </summary>
        /// <param name="referencedFrom">
        ///     The reference from
        /// </param>
        /// <param name="referenceTo">
        ///     The reference to
        /// </param>
        public SdmxReferenceException(IIdentifiableObject referencedFrom, IStructureReference referenceTo)
            : base(GetErrorString(referencedFrom, referenceTo))
        {
            this._referencedFrom = referencedFrom;
            this._referenceTo = referenceTo;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxReferenceException" /> class.
        ///     Creates Exception from an exception and an error Message
        /// </summary>
        /// <param name="errorMessage">
        ///     The error message
        /// </param>
        /// <param name="exception">
        ///     The exception
        /// </param>
        public SdmxReferenceException(string errorMessage, Exception exception)
            : base(errorMessage, exception)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxReferenceException" /> class.
        ///     Creates Exception from an error Message
        /// </summary>
        /// <param name="errorMessage">
        ///     The error message
        /// </param>
        public SdmxReferenceException(string errorMessage)
            : base(errorMessage)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxReferenceException" /> class.
        /// </summary>
        /// <param name="info">
        ///     The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the
        ///     exception being thrown.
        /// </param>
        /// <param name="context">
        ///     The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the
        ///     source or destination.
        /// </param>
        /// <exception cref="T:System.ArgumentNullException">
        ///     The <paramref name="info" /> parameter is null.
        /// </exception>
        /// <exception cref="T:System.Runtime.Serialization.SerializationException">
        ///     The class name is null or <see cref="P:System.Exception.HResult" /> is zero (0).
        /// </exception>
        protected SdmxReferenceException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            this._referencedFrom = (IIdentifiableObject)info.GetValue("_referencedFrom", typeof(IIdentifiableObject));
            this._referenceTo = (IStructureReference)info.GetValue("_referenceTo", typeof(IStructureReference));
        }

        /// <summary>
        ///     Gets the referenced from
        /// </summary>
        public IIdentifiableObject ReferencedFrom
        {
            get
            {
                return this._referencedFrom;
            }
        }

        /// <summary>
        ///     Gets the reference to
        /// </summary>
        public IStructureReference ReferenceTo
        {
            get
            {
                return this._referenceTo;
            }
        }

        /// <summary>
        ///     When overridden in a derived class, sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with
        ///     information about the exception.
        /// </summary>
        /// <param name="info">
        ///     The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object
        ///     data about the exception being thrown.
        /// </param>
        /// <param name="context">
        ///     The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual
        ///     information about the source or destination.
        /// </param>
        /// <exception cref="T:System.ArgumentNullException">
        ///     The <paramref name="info" /> parameter is a null reference (Nothing in
        ///     Visual Basic).
        /// </exception>
        /// <PermissionSet>
        ///     <IPermission
        ///         class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"
        ///         version="1" Read="*AllFiles*" PathDiscovery="*AllFiles*" />
        ///     <IPermission
        ///         class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"
        ///         version="1" Flags="SerializationFormatter" />
        /// </PermissionSet>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("_referenceTo", this._referenceTo);
            info.AddValue("_referencedFrom", this._referencedFrom);
        }

        /// <summary>
        ///     Get an error string based on IIdentifiableObject and IStructureReference parameters
        /// </summary>
        /// <param name="referencedFrom">
        ///     The reference from
        /// </param>
        /// <param name="referenceTo">
        ///     The reference to
        /// </param>
        /// <returns>
        ///     The error string
        /// </returns>
        private static string GetErrorString(IIdentifiableObject referencedFrom, IStructureReference referenceTo)
        {
            if (referencedFrom == null)
            {
                return "Can not resolve reference to  '" + referenceTo + "'";
            }

            return "Can not resolve reference from '" + referencedFrom + "' to  '" + referenceTo + "'";
        }
    }
}