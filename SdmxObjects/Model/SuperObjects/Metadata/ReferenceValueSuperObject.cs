// -----------------------------------------------------------------------
// <copyright file="ReferenceValueSuperObject.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Metadata;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /**
     * ReferenceValue contains a value for a target reference object reference.
     * <p/>
     * When this is taken with its sibling elements, they identify the object or
     * objects to which the reported metadata apply.
     * 
     * The content of this will either be a reference to an identifiable object, a
     * data key, a reference to a data set, or a report period.
     */

    /// <summary>
    ///     ReferenceValueSuperObject class
    /// </summary>
    public class ReferenceValueSuperObject : SuperObject, IReferenceValueSuperObject
    {
        /// <summary>
        ///     The built from
        /// </summary>
        private readonly IReferenceValue _builtFrom;

        /// <summary>
        ///     The content constraint reference
        /// </summary>
        private readonly IContentConstraintObject _contentConstraintReference;

        /// <summary>
        ///     The identifiable reference
        /// </summary>
        private readonly IIdentifiableObject _identifiableReference;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReferenceValueSuperObject" /> class.
        /// </summary>
        /// <param name="builtFrom">The built from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        public ReferenceValueSuperObject(IReferenceValue builtFrom, IIdentifiableRetrievalManager retrievalManager)
            : base(builtFrom)
        {
            this._builtFrom = builtFrom;
            if (builtFrom.IdentifiableReference != null)
            {
                _identifiableReference = retrievalManager.GetIdentifiableObject(builtFrom.IdentifiableReference);
            }

            if (builtFrom.ContentConstraintReference != null)
            {
                _contentConstraintReference =
                    retrievalManager.GetIdentifiableObject<IContentConstraintObject>(
                        builtFrom.ContentConstraintReference);
            }
        }

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        /// <value>
        ///     The built from.
        /// </value>
        public new IReferenceValue BuiltFrom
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
                if (_identifiableReference != null)
                {
                    returnSet.Add(_identifiableReference.MaintainableParent);
                }

                if (_contentConstraintReference != null)
                {
                    returnSet.Add(_contentConstraintReference);
                }

                return returnSet;
            }
        }

        /// <summary>
        ///     Gets the content constraint that this structure references, returns null if there is no reference
        /// </summary>
        public IContentConstraintObject ContentConstraintReference
        {
            get
            {
                return _contentConstraintReference;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the reference is a content constraint reference, if true
        ///     getContentConstraintReference() will return a not null value
        /// </summary>
        public bool ContentConstriantReference
        {
            get
            {
                return _builtFrom.IsContentConstriantReference;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the the reference value is a datakey reference, if true getDataKeys() will return 1
        ///     or more items
        /// </summary>
        public bool DatakeyReference
        {
            get
            {
                return _builtFrom.DatakeyReference;
            }
        }

        /// <summary>
        ///     Gets a list of data keys, will return an empty list if isDatasetReference() is false
        /// </summary>
        public IList<IDataKey> DataKeys
        {
            get
            {
                return _builtFrom.DataKeys;
            }
        }

        /// <summary>
        ///     Gets the dataset id.
        /// </summary>
        public string DatasetId
        {
            get
            {
                return _builtFrom.DatasetId;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the is a dataset reference, if true GetIdentifiableReference() AND getDatasetId()
        ///     will NOT be null
        /// </summary>
        public bool DatasetReference
        {
            get
            {
                return _builtFrom.DatasetReference;
            }
        }

        /// <summary>
        ///     Gets the id of this reference value
        /// </summary>
        public string Id
        {
            get
            {
                return _builtFrom.Id;
            }
        }

        /// <summary>
        ///     Gets identifiable reference.
        /// </summary>
        public IIdentifiableObject IdentifiableReference
        {
            get
            {
                return _identifiableReference;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether this is an identifiable structure reference, if true GetIdentifiableReference()
        ///     will NOT be null
        /// </summary>
        public bool IsIdentifiableReference
        {
            get
            {
                return _builtFrom.IsIdentifiableReference;
            }
        }
    }
}