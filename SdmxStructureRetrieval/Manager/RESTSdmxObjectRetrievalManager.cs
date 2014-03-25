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
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Manager.Persist;
using Org.Sdmxsource.Sdmx.Api.Manager.Parse;
using Org.Sdmxsource.Sdmx.Api.Factory;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;
    using System.Net;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Reference;
    using System.Collections.Generic;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using System;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Builder;

    public class RESTSdmxObjectRetrievalManager : ISdmxObjectRetrievalManager, IStructurePersistenceManager
    {
        #region Fields

        private string _restURL;

        private IStructureQueryBuilder<string> _restQueryBuilder;

        private IStructureParsingManager spm;

        private IReadableDataLocationFactory rdlFactory; 

        #endregion


        #region Public properties

        public string RestURL
        {
            get { return _restURL; }
        } 

        #endregion


        #region Public properties

        public RESTSdmxObjectRetrievalManager(string restURL)
            : base()
        {
            this._restURL = restURL;
        } 

        #endregion


        #region Methods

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
