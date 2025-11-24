// -----------------------------------------------------------------------
// <copyright file="IdentifiableRetrievalManagerCore.cs" company="EUROSTAT">
//   Date Created : 2014-04-17
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxStructureRetrieval.
//     SdmxStructureRetrieval is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxStructureRetrieval is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxStructureRetrieval.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.StructureRetrieval.Manager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util.Io;

    /// <summary>
    ///     The identifiable retrieval manager core.
    /// </summary>
    public class IdentifiableRetrievalManagerCore : IIdentifiableRetrievalManager
    {
        /// <summary>
        ///     The _external reference retrieval manager. Warning can be null.
        /// </summary>
        private readonly IExternalReferenceRetrievalManager _externalReferenceRetrievalManager;

        /// <summary>
        ///     The _retrieval manager
        /// </summary>
        private ISdmxObjectRetrievalManager _retrievalManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="IdentifiableRetrievalManagerCore"/> class.
        /// </summary>
        public IdentifiableRetrievalManagerCore()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="IdentifiableRetrievalManagerCore" /> class.
        /// </summary>
        /// <param name="externalReferenceRetrievalManager">
        ///     The external reference retrieval manager.
        /// </param>
        /// <param name="retrievalManager">
        ///     The retrieval manager.
        /// </param>
        /// <exception cref="System.ArgumentNullException">
        ///     <paramref name="retrievalManager" /> is null.
        /// </exception>
        public IdentifiableRetrievalManagerCore(
            IExternalReferenceRetrievalManager externalReferenceRetrievalManager, 
            ISdmxObjectRetrievalManager retrievalManager)
        {
            if (retrievalManager == null)
            {
                throw new ArgumentNullException("retrievalManager");
            }

            this._externalReferenceRetrievalManager = externalReferenceRetrievalManager;
            this.RetrievalManager = retrievalManager;
        }

        /// <summary>
        /// Gets or sets the retrieval manager.
        /// </summary>
        /// <value>
        /// The retrieval manager.
        /// </value>
        protected ISdmxObjectRetrievalManager RetrievalManager
        {
            get
            {
                return this._retrievalManager;
            }

            set
            {
                this._retrievalManager = value;
            }
        }

        /// <summary>
        ///     Gets the agency.
        /// </summary>
        /// <param name="id">
        ///     The id.
        /// </param>
        /// <returns>
        ///     The <see cref="IAgency" />.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="id"/> is <see langword="null" />.</exception>
        /// <exception cref="SdmxReferenceException">
        ///     If the object is not of expected type 
        /// </exception>
        /// <exception cref="SdmxNoResultsException">if the maintainable could not be resolved from the given endpoint</exception>
        public virtual IAgency GetAgency(string id)
        {
            if (id == null)
            {
                throw new ArgumentNullException("id");
            }

            string agencyId = id;
            string agencyParentId = AgencyScheme.DefaultScheme;
            int lastDotIdx = id.LastIndexOf('.');
            if (lastDotIdx > -1)
            {
                // Sub Agency, get parent Scheme
                agencyParentId = id.Substring(0, lastDotIdx);
                agencyId = id.Substring(lastDotIdx + 1);
            }

            var structureReference = new StructureReferenceImpl(
                agencyParentId, 
                AgencyScheme.FixedId, 
                AgencyScheme.FixedVersion, 
                SdmxStructureEnumType.AgencyScheme);

            var agencyScheme = this.GetIdentifiableObject<IAgencyScheme>(structureReference);
            return agencyScheme != null ? agencyScheme.Items.FirstOrDefault(agency => agency.Id.Equals(agencyId)) : null;
        }

        /// <summary>
        ///     Resolves an identifiable reference
        /// </summary>
        /// <param name="crossReference">
        ///     Cross-reference object
        /// </param>
        /// <returns>
        ///     The <see cref="IIdentifiableObject" /> .
        /// </returns>
        /// <exception cref="CrossReferenceException">
        ///     if the ICrossReference could not resolve to an IIdentifiableObject
        /// </exception>
        /// <exception cref="SdmxNoResultsException">if the maintainable could not be resolved from the given endpoint</exception>
        public IIdentifiableObject GetIdentifiableObject(ICrossReference crossReference)
        {
            var identifiableObject = this.GetIdentifiableObject((IStructureReference)crossReference);
            if (identifiableObject != null)
            {
                return identifiableObject;
            }

            throw new CrossReferenceException(crossReference);
        }

        /// <summary>
        ///     Resolves an reference to a Object of type T, this will return the Object of the given type, throwing an exception
        ///     if either the
        ///     Object can not be resolved or if it is not of type T
        /// </summary>
        /// <typeparam name="T">
        ///     The identifiable type.
        /// </typeparam>
        /// <param name="crossReference">
        ///     Cross-reference object
        /// </param>
        /// <returns>
        ///     The <typeparamref name="T"/>
        /// </returns>
        /// <exception cref="CrossReferenceException">
        ///     if the ICrossReference could not resolve to an IIdentifiableObject
        /// </exception>
        /// <exception cref="SdmxNoResultsException">if the maintainable could not be resolved from the given endpoint</exception>
        public T GetIdentifiableObject<T>(ICrossReference crossReference)
        {
            var identifiable = this.GetIdentifiableObject(crossReference);
            if (identifiable is T)
            {
                return (T)identifiable;
            }

            throw new CrossReferenceException(crossReference);
        }

        /// <summary>
        ///     Resolves an reference to a Object of type T, this will return the Object of the given type, throwing an exception
        ///     if e
        ///     Object is not of type T
        /// </summary>
        /// <typeparam name="T">
        ///     Generic type parameter.
        /// </typeparam>
        /// <param name="crossReference">
        ///     Structure-reference object
        /// </param>
        /// <returns>
        ///     The <typeparamref name="T" />
        /// </returns>
        /// <exception cref="SdmxReferenceException">
        ///     If the object is not of type <typeparamref name="T" />
        /// </exception>
        /// <exception cref="SdmxNoResultsException">if the maintainable could not be resolved from the given endpoint</exception>
        public T GetIdentifiableObject<T>(IStructureReference crossReference)
        {
            var identifiable = this.GetIdentifiableObject(crossReference);
            if (identifiable == null)
            {
                return default(T);
            }

            if (identifiable is T)
            {
                return (T)identifiable;
            }

            throw new SdmxReferenceException(crossReference);
        }

        /// <summary>
        ///     Resolves an reference to a Object of type T, this will return the Object of the given type, throwing an exception
        ///     if e
        ///     Object is not of type T
        /// </summary>
        /// <param name="crossReference">
        ///     Structure-reference object
        /// </param>
        /// <returns>
        ///     The <see cref="IIdentifiableObject" /> .
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="crossReference"/> is <see langword="null" />.</exception>
        /// <exception cref="SdmxNoResultsException">if the maintainable could not be resolved from the given endpoint</exception>
        public IIdentifiableObject GetIdentifiableObject(IStructureReference crossReference)
        {
            if (crossReference == null)
            {
                throw new ArgumentNullException("crossReference");
            }

            IMaintainableObject maintainable = this.RetrievalManager.GetMaintainableObject(crossReference);
            if (maintainable == null)
            {
                return null;
            }

            if (maintainable.IsExternalReference.IsTrue)
            {
                if (this._externalReferenceRetrievalManager != null)
                {
                    maintainable = this._externalReferenceRetrievalManager.ResolveFullStructure(maintainable);
                }
            }

            if (!crossReference.HasChildReference())
            {
                // we can't compare the URNs because of wildcards and possibly -draft
                // we trust the retriever manager that got the correct maintainable
                return maintainable;
            }

            var targetUrn = crossReference.TargetUrn;
            var targetUrnNoVersion = UrnUtil.RemoveVersionsFromUrn(targetUrn.ToString());

            var identifiableComposites = maintainable.IdentifiableComposites;
            foreach (var identifiableComposite in identifiableComposites)
            {
                if (identifiableComposite.StructureType == crossReference.TargetStructureType)
                {
                    var identifiableUrnNoVersion = UrnUtil.RemoveVersionsFromUrn(identifiableComposite.Urn.ToString());
                    if (identifiableUrnNoVersion.Equals(targetUrnNoVersion))
                    {
                        return identifiableComposite;
                    }
                }

            }

            return null;
        }

        

        /// <summary>
        ///     Gets the identifiable objects.
        /// </summary>
        /// <typeparam name="T">
        ///     The type of the identifiable objects to return.
        /// </typeparam>
        /// <param name="structureReference">
        ///     The structure reference.
        /// </param>
        /// <returns>
        ///     Returns a set of identifiable objects that match the structure reference, which may be a full or partial
        ///     reference to a maintainable or identifiable
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="structureReference"/> is <see langword="null" />.</exception>
        public ISet<T> GetIdentifiableObjects<T>(IStructureReference structureReference) where T : IIdentifiableObject
        {
            if (structureReference == null)
            {
                throw new ArgumentNullException("structureReference");
            }

            var maintainableObjects =
                this.RetrievalManager.GetMaintainableObjects<T>(
                    structureReference.MaintainableStructureEnumType.MaintainableInterface, 
                    structureReference.MaintainableReference);
            if (structureReference.TargetReference.IsMaintainable)
            {
                return maintainableObjects;
            }

            return
                new HashSet<T>(
                    maintainableObjects.Cast<IMaintainableObject>()
                        .Select(structureReference.GetMatch)
                        .Where(match => match != null)
                        .Cast<T>());
        }
    }
}