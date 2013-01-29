// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CrossReferenceTreeMutable.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   Used to send to external applications that require a default constructor
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Reference
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///   Used to send to external applications that require a default constructor
    /// </summary>
    public class CrossReferenceTreeMutable
    {
        #region Fields

        /// <summary>
        ///   The _referencing objectList.
        /// </summary>
        private IList<CrossReferenceTreeMutable> _referencingObjects;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        ///   Initializes a new instance of the <see cref="CrossReferenceTreeMutable" /> class.
        /// </summary>
        public CrossReferenceTreeMutable()
        {
            this._referencingObjects = new List<CrossReferenceTreeMutable>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CrossReferenceTreeMutable"/> class.
        /// </summary>
        /// <param name="crossReferencingTree">
        /// The cross referencing tree. 
        /// </param>
        public CrossReferenceTreeMutable(ICrossReferencingTree crossReferencingTree)
            : this(crossReferencingTree, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CrossReferenceTreeMutable"/> class.
        /// </summary>
        /// <param name="crossReferencingTree">
        /// The cross referencing tree. 
        /// </param>
        /// <param name="serviceRetrievalManager">
        /// The service retrieval manager. 
        /// </param>
        public CrossReferenceTreeMutable(
            ICrossReferencingTree crossReferencingTree, IServiceRetrievalManager serviceRetrievalManager)
        {
            this._referencingObjects = new List<CrossReferenceTreeMutable>();
            if (serviceRetrievalManager != null)
            {
                this.Maintainable =
                    serviceRetrievalManager.CreateStub(crossReferencingTree.Maintainable).MutableInstance;
            }
            else
            {
                this.Maintainable = crossReferencingTree.Maintainable.MutableInstance;
            }

            foreach (ICrossReferencingTree currentChildReference in crossReferencingTree.ReferencingStructures)
            {
                this._referencingObjects.Add(new CrossReferenceTreeMutable(currentChildReference));
            }
        }

        #endregion

        #region Public Properties

        /// <summary>
        ///   Gets or sets the maintianable.
        /// </summary>
        public IMaintainableMutableObject Maintainable { get; set; }

        /// <summary>
        ///   Gets or sets the referencing objectList.
        /// </summary>
        public IList<CrossReferenceTreeMutable> ReferencingObjects
        {
            get
            {
                return this._referencingObjects;
            }

            set
            {
                this._referencingObjects = value;
            }
        }

        #endregion
    }
}