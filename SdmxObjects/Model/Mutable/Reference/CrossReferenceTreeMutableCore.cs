// -----------------------------------------------------------------------
// <copyright file="CrossReferenceTreeMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Reference
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     Used to send to external applications that require a default constructor
    /// </summary>
    public class CrossReferenceTreeMutableCore : ICrossReferenceTreeMutable
    {
        /// <summary>
        ///     The _referencing objectList.
        /// </summary>
        private readonly IList<ICrossReferenceTreeMutable> _referencingObjects;

        /// <summary>
        /// The _maintainable mutable object
        /// </summary>
        private IMaintainableMutableObject _maintainableMutableObject;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CrossReferenceTreeMutableCore" /> class.
        /// </summary>
        public CrossReferenceTreeMutableCore()
        {
            this._referencingObjects = new List<ICrossReferenceTreeMutable>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CrossReferenceTreeMutableCore" /> class.
        /// </summary>
        /// <param name="crossReferencingTree">
        ///     The cross referencing tree.
        /// </param>
        public CrossReferenceTreeMutableCore(ICrossReferencingTree crossReferencingTree)
            : this(crossReferencingTree, null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CrossReferenceTreeMutableCore" /> class.
        /// </summary>
        /// <param name="crossReferencingTree">
        ///     The cross referencing tree.
        /// </param>
        /// <param name="serviceRetrievalManager">
        ///     The service retrieval manager.
        /// </param>
        public CrossReferenceTreeMutableCore(
            ICrossReferencingTree crossReferencingTree, 
            IServiceRetrievalManager serviceRetrievalManager)
        {
            this._referencingObjects = new List<ICrossReferenceTreeMutable>();
            if (serviceRetrievalManager != null)
            {
                this._maintainableMutableObject =
                    serviceRetrievalManager.CreateStub(crossReferencingTree.Maintainable).MutableInstance;
            }
            else
            {
                this._maintainableMutableObject = crossReferencingTree.Maintainable.MutableInstance;
            }

            foreach (ICrossReferencingTree currentChildReference in crossReferencingTree.ReferencingStructures)
            {
                this._referencingObjects.Add(new CrossReferenceTreeMutableCore(currentChildReference));
            }
        }

        /// <summary>
        /// Gets or sets the maintainable object.
        /// </summary>
        /// <value>
        /// The maintainable object.
        /// </value>
        public virtual IMaintainableMutableObject MaintainableObject
        {
            get
            {
                return this._maintainableMutableObject;
            }

            set
            {
                this._maintainableMutableObject = value;
            }
        }

        /// <summary>
        /// Gets the maintianable.
        /// </summary>
        /// <value>
        /// The referencing objects.
        /// </value>
        public IList<ICrossReferenceTreeMutable> ReferencingObjects
        {
            get
            {
                return this._referencingObjects;
            }
        }
    }
}