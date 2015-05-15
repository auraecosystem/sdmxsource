// -----------------------------------------------------------------------
// <copyright file="CrossReferencedRetrievalManager.cs" company="EUROSTAT">
//   Date Created : 2015-05-15
//   Copyright (c) 2015 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.StructureRetrieval.Manager.CrossReference
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.CrossReference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Util;
    using Org.Sdmxsource.Util.Collections;

    /// <summary>
    /// The cross referenced retrieval manager.
    /// </summary>
    public class CrossReferencedRetrievalManager : ICrossReferencedRetrievalManager
    {
        /// <summary>
        /// The _SDMX object retrieval manager
        /// </summary>
        private readonly ISdmxObjectRetrievalManager _sdmxObjectRetrievalManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="CrossReferencedRetrievalManager"/> class.
        /// </summary>
        /// <param name="sdmxObjectRetrievalManager">The SDMX object retrieval manager.</param>
        public CrossReferencedRetrievalManager(ISdmxObjectRetrievalManager sdmxObjectRetrievalManager)
        {
            if (sdmxObjectRetrievalManager == null)
            {
                throw new ArgumentNullException("sdmxObjectRetrievalManager");
            }

            this._sdmxObjectRetrievalManager = sdmxObjectRetrievalManager;
        }

        /// <summary>
        /// Returns a set of MaintainableObjects that are cross referenced by the structure(s) that match the reference parameter
        /// </summary>
        /// <param name="structureReference">
        /// The structureReference  - What Do I Reference?
        /// </param>
        /// <param name="returnStub">
        /// returnStub if true, then will return the stubs that reference the structure
        /// </param>
        /// <param name="structures">
        /// structures an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        /// The MaintainableObjects
        /// </returns>
        public ISet<IMaintainableObject> GetCrossReferencedStructures(IStructureReference structureReference, bool returnStub, params SdmxStructureType[] structures)
        {
            return this.GetCrossReferencedStructures(this._sdmxObjectRetrievalManager.GetMaintainableObject(structureReference), returnStub, structures);
        }

        /// <summary>
        /// Returns a set of MaintainableObject that are cross referenced by the given identifiable structure
        /// </summary>
        /// <param name="identifiable">
        /// The identifiable object to retrieve the references for - What Do I Reference?
        /// </param>
        /// <param name="returnStub">
        /// ReturnStub if true, then will return the stubs that reference the structure
        /// </param>
        /// <param name="structures">
        /// Structures an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        /// The MaintainableObjects
        /// </returns>
        public ISet<IMaintainableObject> GetCrossReferencedStructures(IIdentifiableObject identifiable, bool returnStub, params SdmxStructureType[] structures)
        {
            ISet<IMaintainableObject> returnList = new HashSet<IMaintainableObject>();
            IDictionaryOfSets<SdmxStructureEnumType, IMaintainableRefObject> map = new DictionaryOfSets<SdmxStructureEnumType, IMaintainableRefObject>();
            foreach (var crossReference in identifiable.CrossReferences)
            {
                ISet<IMaintainableRefObject> references;
                if (!map.TryGetValue(crossReference.MaintainableStructureEnumType.EnumType, out references))
                {
                    references = new HashSet<IMaintainableRefObject>();
                    map.Add(crossReference.MaintainableStructureEnumType.EnumType, references);
                }

                if (references.Contains(crossReference.MaintainableReference))
                {
                    continue;
                }

                references.Add(crossReference.MaintainableReference);

                IMaintainableObject maint = this._sdmxObjectRetrievalManager.GetMaintainableObject(crossReference, returnStub, false);
                if (!returnList.Contains(maint))
                {
                    returnList.Add(maint);
                }
            }

            return returnList;
        }
    }
}