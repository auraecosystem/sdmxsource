// -----------------------------------------------------------------------
// <copyright file="MetadataSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Metadata;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     MetadataSuperObject class
    /// </summary>
    public class MetadataSuperObject : SuperObject, IMetadataSuperObject
    {
        /// <summary>
        ///     The built from
        /// </summary>
        private readonly IMetadata _builtFrom;

        /// <summary>
        ///     The metadata set
        /// </summary>
        private readonly IList<IMetadataSetSuperObject> _metadataSet = new List<IMetadataSetSuperObject>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataSuperObject" /> class.
        /// </summary>
        /// <param name="builtFrom">The built from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        public MetadataSuperObject(IMetadata builtFrom, IIdentifiableRetrievalManager retrievalManager)
            : base(builtFrom)
        {
            this._builtFrom = builtFrom;
            foreach (IMetadataSet currentMS in builtFrom.MetadataSet)
            {
                _metadataSet.Add(new MetadataSetSuperObject(currentMS, retrievalManager));
            }
        }

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        /// <value>
        ///     The built from.
        /// </value>
        public new IMetadata BuiltFrom
        {
            get
            {
                return _builtFrom;
            }
        }

        /// <summary>
        ///     Gets the composite objects.
        /// </summary>
        /// <value>
        ///     The composite objects.
        /// </value>
        public new ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                ISet<IMaintainableObject> returnSet = base.CompositeObjects;
                if (_metadataSet != null)
                {
                    foreach (IMetadataSetSuperObject mds in _metadataSet)
                    {
                        foreach (IMaintainableObject co in mds.CompositeObjects)
                        {
                            returnSet.Add(co);
                        }
                    }
                }

                return returnSet;
            }
        }

        /// <summary>
        ///     Gets the metadata set.
        /// </summary>
        public IList<IMetadataSetSuperObject> MetadataSet
        {
            get
            {
                return new List<IMetadataSetSuperObject>(_metadataSet);
            }
        }
    }
}