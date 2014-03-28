// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RESTSdmxBeanRetrievalManager.cs" company="Eurostat">
//   Date Created : 2013-01-29
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The local retrieval manager provides interfaces to retrieve structures off an in memory storage of the ISdmxObjects.
//   <p />
//   This class is able to updated its cache as if it were a local storage with the interface methods provided by the StructurePersistenceManager.
// </summary>
// --------------------------------------------------------------------------------------------------------------------


namespace Org.Sdmxsource.Sdmx.StructureRetrieval.Manager
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
    using Org.Sdmxsource.Sdmx.Api.Manager.Persist;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    public class RESTSdmxObjectRetrievalManager : ISdmxObjectRetrievalManager, IStructurePersistenceManager
    {
        #region Fields

        /// <summary>
        ///     The log.
        /// </summary>
        private string _restURL;

        /// <summary>
        /// The structure query builder
        /// </summary>
        private IStructureQueryBuilder<string> _restQueryBuilder;

        /// <summary>
        /// The structure parsing manager
        /// </summary>
        private IStructureParsingManager spm;

        /// <summary>
        /// The data location factory
        /// </summary>
        private IReadableDataLocationFactory rdlFactory;

        #endregion


        #region Public properties

        /// <summary>
        /// gets the rest url
        /// </summary>
        public string RestURL
        {
            get { return _restURL; }
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RESTSdmxObjectRetrievalManager"/> class.
        /// </summary>
        /// /// <param name="restURL">
        /// The REST url string.
        /// </param>
        public RESTSdmxObjectRetrievalManager(string restURL)
            : base()
        {
            this._restURL = restURL;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get all the maintainable that match the <paramref name="restquery"/>
        /// </summary>
        /// <param name="restquery">The REST structure query.</param>
        /// <returns>the maintainable that match the <paramref name="restquery"/></returns>
        public ISdmxObjects GetMaintainables(IRestStructureQuery _sQuery)
        {
            string restQuery = _restURL + "/" + _restQueryBuilder.BuildStructureQuery(_sQuery);
            WebRequest restURL;
            try
            {
                restURL = WebRequest.Create(restQuery);
            }
            catch (WebException e)
            {
                throw new SdmxException(e, "Could not open a conneciton to URL: " + restQuery);
            }
            IReadableDataLocation rdl = rdlFactory.GetReadableDataLocation(_restURL);
            return spm.ParseStructures(rdl).GetStructureObjects(false);
        }

        /// <summary>
        /// Gets the SDMX objects.
        /// </summary>
        /// <param name="structureReference">The <see cref="IStructureReference"/> which must not be null.</param>
        /// <param name="resolveCrossReferences">either 'do not resolve', 'resolve all' or 'resolve all excluding agencies'. If not set to 'do not resolve' then all the structures that are referenced by the resulting structures are also returned (and also their children).  This will be equivalent to descendants for a <c>RESTful</c> query..</param>
        /// <returns>Returns a <see cref="ISdmxObjects"/> container containing all the Maintainable Objects that match the query parameters as defined by the <paramref name="structureReference"/>.</returns>
        public ISdmxObjects GetSdmxObjects(IStructureReference sRef, ResolveCrossReferences resolveCrossReferences)
        {
            StructureReferenceDetail refDetail;
            switch (resolveCrossReferences)
            {
                case ResolveCrossReferences.DoNotResolve:
                    refDetail = StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.None);
                    break;
                default:
                    refDetail = StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.Descendants);
                    break;
            }

            StructureQueryDetail queryDetail = StructureQueryDetail.Full;
            IRestStructureQuery query = new RESTStructureQueryCore(queryDetail, refDetail, null, sRef, false);
            return GetMaintainables(query);
        }

        /// <summary>
        /// Gets a maintainable defined by the StructureQueryObject parameter.
        ///     <p/>
        ///     Expects only ONE maintainable to be returned from this query
        /// </summary>
        /// <param name="structureType">
        /// The structure type
        /// </param>
        /// <param name="maintainableReference">
        /// The reference object defining the search parameters, this is expected to uniquely identify one MaintainableObject
        /// </param>
        /// <param name="returnStub">
        /// If true then a stub object will be returned
        /// </param>
        /// /// <param name="returnLatest">
        /// return latest
        /// </param>
        /// <returns>
        /// The maintainable objects set .
        /// </returns>
        public ISet<T> GetMaintainableObjects<T>(Type structureType, IMaintainableRefObject maintainableReference, bool returnStub, bool returnLatest) where T : IMaintainableObject
        {
            SdmxStructureType type = SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Any);
            if (structureType != null)
                type = SdmxStructureType.ParseClass(structureType);


            IStructureReference sRef = new StructureReferenceImpl(maintainableReference, type);
            StructureReferenceDetail refDetail = StructureReferenceDetail.GetFromEnum(StructureReferenceDetailEnumType.None);
            StructureQueryDetail queryDetail = returnStub ? StructureQueryDetail.AllStubs : StructureQueryDetail.Full;
            IRestStructureQuery query = new RESTStructureQueryCore(queryDetail, refDetail, null, sRef, returnLatest);
            return (ISet<T>)GetMaintainables(query).GetMaintainables(maintainableReference.MaintainableStructureType);
        }

        #endregion
    }
}
