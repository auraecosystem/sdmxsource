// -----------------------------------------------------------------------
// <copyright file="ExternalReferenceManager.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureParser.
//     SdmxStructureParser is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureParser is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureParser.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Structureparser.Manager
{
    using System;
    using System.Collections.Generic;

    using log4net;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Structureparser.Manager.Parsing;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;
    using Org.Sdmxsource.Util.Io;
    using Org.Sdmxsource.Util.Log;

    /// <summary>
    ///     The external reference manager implementation.
    /// </summary>
    public class ExternalReferenceManager : IExternalReferenceManager
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(ExternalReferenceManager));

        /// <summary>
        ///     The retrieval settings.
        /// </summary>
        private static readonly ResolutionSettings _retriervalSettings =
            new ResolutionSettings(ResolveExternalSetting.DoNotResolve, ResolveCrossReferences.DoNotResolve, 0);

        /// <summary>
        /// The _readable data location factory
        /// </summary>
        private readonly IReadableDataLocationFactory _readableDataLocationFactory;

        /// <summary>
        ///     The structure parsing manager.
        /// </summary>
        private readonly IStructureParsingManager _structureParsingManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalReferenceManager"/> class.
        /// </summary>
        /// <param name="readableDataLocationFactory">The readable data location factory.</param>
        /// <param name="structureParsingManager">The structure parsing manager.</param>
        public ExternalReferenceManager(IReadableDataLocationFactory readableDataLocationFactory, IStructureParsingManager structureParsingManager)
        {
            this._readableDataLocationFactory = readableDataLocationFactory ?? new ReadableDataLocationFactory();
            this._structureParsingManager = structureParsingManager ?? new StructureParsingManager(this);
        }

        /// <summary>
        ///     Resolves external references, where the 'externalReference' attribute is set to 'true'.
        ///     The external reference locations are expected to be given by a URI, and the URI is expected to point to the
        ///     location of a valid SDMX document containing the referenced structure.
        ///     <p />
        ///     External references can be of a different version to those that created the input StructureBeans.
        /// </summary>
        /// <param name="structures">
        ///     containing structures which may have the external reference attribute set to `true`
        /// </param>
        /// <param name="isSubstitute">
        ///     if set to true, this will substitute the external reference sdmxObjects for the real sdmxObjects
        /// </param>
        /// <param name="isLienient">
        ///     The is Lenient.
        /// </param>
        /// <returns>
        ///     a StructureBeans containing only the externally referenced sdmxObjects
        /// </returns>
        public virtual ISdmxObjects ResolveExternalReferences(
            ISdmxObjects structures, 
            bool isSubstitute, 
            bool isLienient)
        {
            _log.DebugFormat("Check for External References, Substititue={0} Lienient={1}", isSubstitute, isLienient);
            ISdmxObjects returnBeans = new SdmxObjectsImpl();
            if (structures == null)
            {
                return returnBeans;
            }

            this.ResolveBeans(structures.GetAllMaintainables(), returnBeans, isLienient);
            _log.DebugFormat("Number of External References={0}", returnBeans.GetAllMaintainables().Count);
            if (isSubstitute)
            {
                if (_log.IsDebugEnabled)
                {
                    _log.DebugFormat(
                        "substititing {0} externally resolved sdmxObjects", returnBeans.GetAllMaintainables().Count);
                }

                structures.Merge(returnBeans);
            }

            return returnBeans;
        }

        /// <summary>
        ///     Add exception.
        /// </summary>
        /// <param name="maintBean">
        ///     The maintainable sdmxObject
        /// </param>
        /// <param name="isLenient">
        ///     Lenient.behavior against exception
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     External Structure Not Found A tUri
        /// </exception>
        private static void AddException(IMaintainableObject maintBean, bool isLenient)
        {
            if (isLenient)
            {
                if (maintBean.StructureUrl == null)
                {
                    AddException("External location not set");
                }
                else
                {
                    AddException(
                        "External location `" + maintBean.StructureUrl + "` does not contain structure : "
                        + maintBean.Urn);
                }
            }
            else
            {
                if (maintBean.StructureUrl == null)
                {
                    throw new SdmxSemmanticException(
                        ExceptionCode.ExternalStructureNotFoundAtUri, 
                        maintBean.Urn, 
                        "NOT SET");
                }

                throw new SdmxSemmanticException(
                    ExceptionCode.ExternalStructureNotFoundAtUri, 
                    maintBean.Urn, 
                    maintBean.StructureUrl);
            }
        }

        /// <summary>
        ///     Add exception message
        /// </summary>
        /// <param name="message">
        ///     The exception message.
        /// </param>
        private static void AddException(string message)
        {
            LoggingUtil.Info(_log, message);
        }

        /// <summary>
        ///     Resolve SDMX objects.
        /// </summary>
        /// <param name="maintBean">
        ///     The maintainable SDMX objects.
        /// </param>
        /// <param name="isLenient">
        ///     Set to true for lenient behavior towards exceptions
        /// </param>
        /// <returns>
        ///     The <see cref="ISdmxObjects" />.
        /// </returns>
        private ISdmxObjects Resolve(IMaintainableObject maintBean, bool isLenient)
        {
            try
            {
                Uri urlLocation = maintBean.StructureUrl;
                if (urlLocation == null)
                {
                    if (_log.IsDebugEnabled)
                    {
                        _log.Debug("can not resolve reference, StructureURL not set ");
                    }

                    AddException(maintBean, isLenient);
                }
                else
                {
                    IReadableDataLocation dataLocation = this._readableDataLocationFactory.GetReadableDataLocation(urlLocation);
                    IStructureWorkspace sw = this._structureParsingManager.ParseStructures(
                        dataLocation, 
                        _retriervalSettings, 
                        null);
                    return sw.GetStructureObjects(false);
                }
            }
            catch (CrossReferenceException refEx)
            {
                if (isLenient)
                {
                    AddException(refEx.Message);
                }
                else
                {
                    throw;
                }
            }
            catch (Exception th)
            {
                if (isLenient)
                {
                    AddException(th.Message);
                }
                else
                {
                    throw;
                }
            }

            return null;
        }

        /// <summary>
        ///     Resolve SDMX objects.
        /// </summary>
        /// <param name="maintainableObjects">
        ///     The maintainable SDMX objects.
        /// </param>
        /// <param name="returnBeans">
        ///     The return sdmxObjects.
        /// </param>
        /// <param name="isLenient">
        ///     Set to true for lenient behavior towards exceptions
        /// </param>
        /// <typeparam name="T0">
        ///     The type of <paramref name="maintainableObjects" />
        /// </typeparam>
        private void ResolveBeans<T0>(IEnumerable<T0> maintainableObjects, ISdmxObjects returnBeans, bool isLenient)
            where T0 : IMaintainableObject
        {
            /* foreach */
            foreach (T0 currentBean in maintainableObjects)
            {
                if (currentBean.IsExternalReference.IsTrue)
                {
                    ISdmxObjects retrievedStructures = this.Resolve(currentBean, isLenient);

                    // CHECK THERE WAS SOMETHING RETURNED
                    if (retrievedStructures != null)
                    {
                        IMaintainableObject resolvedReference =
                            MaintainableUtil<T0>.ResolveReference(
                                retrievedStructures.Codelists, 
                                currentBean.AsReference.MaintainableReference);
                        if (resolvedReference == null)
                        {
                            if (_log.IsDebugEnabled)
                            {
                                _log.Debug("can not resolve reference, not found in returned sdmxObjects ");
                            }

                            AddException(currentBean, isLenient);
                        }
                        else
                        {
                            // GET THE CODELIST AND ADD IT
                            returnBeans.AddIdentifiable(resolvedReference);
                        }
                    }
                    else
                    {
                        if (_log.IsDebugEnabled)
                        {
                            _log.Debug("can not resolve reference, not sdmxObjects returnd from URL ");
                        }
                    }
                }
            }
        }
    }
}