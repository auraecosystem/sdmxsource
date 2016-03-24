// -----------------------------------------------------------------------
// <copyright file="SdmxSuperObjectRetrievalManager.cs" company="EUROSTAT">
//   Date Created : 2016-02-12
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

    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
    using Org.Sdmxsource.Sdmx.Api.Model;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Registry;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    /// <summary>
    /// Sdmx Super Object Retrieval Manager
    /// </summary>
    /// <seealso cref="Org.Sdmxsource.Sdmx.StructureRetrieval.Manager.BaseSdmxObjectRetrievalManager" />
    public class SdmxSuperObjectRetrievalManager : BaseSdmxObjectRetrievalManager
    {
        /// <summary>
        /// The _bean retrieval manager
        /// </summary>
        private readonly ISdmxObjectRetrievalManager _beanRetrievalManager;

        /// <summary>
        /// The _super bean builder
        /// </summary>
        private readonly ISuperObjectsBuilder _superBeanBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="SdmxSuperObjectRetrievalManager" /> class.
        /// </summary>
        /// <param name="beanRetrievalManager">The sdmx object retrieval manager.</param>
        /// <param name="superBeanBuilder">The super object builder.</param>
        public SdmxSuperObjectRetrievalManager(
            ISdmxObjectRetrievalManager beanRetrievalManager, 
            ISuperObjectsBuilder superBeanBuilder)
        {
            this._beanRetrievalManager = beanRetrievalManager;
            this._superBeanBuilder = superBeanBuilder;
        }

        /// <summary>
        /// Gets the category scheme super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainableRef.</param>
        /// <returns>The <see cref="ICategorisationSuperObject" />.</returns>
        public ICategorisationSuperObject GetCategorySchemeSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = this.GetCategorySchemeSuperBeans(maintainableRef);
            if (!ObjectUtil.ValidCollection(beans))
            {
                return null;
            }

            return
                (ICategorisationSuperObject)
                SuperObjectRefUtil<ICategorySchemeSuperObject>.ResolveReference(beans, maintainableRef);
        }

        /// <summary>
        /// Gets the category scheme super beans.
        /// </summary>
        /// <param name="x">The maintainable Reference.</param>
        /// <returns>The <see cref="ISet{ICategorySchemeSuperObject}" />.</returns>
        public ISet<ICategorySchemeSuperObject> GetCategorySchemeSuperBeans(IMaintainableRefObject x)
        {
            return this.GetSuperBeans(new StructureReferenceImpl(x, SdmxStructureEnumType.CategoryScheme)).CategorySchemes;
        }

        /// <summary>
        /// Gets the codelist super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The <see cref="ICodelistSuperObject" />.</returns>
        public ICodelistSuperObject GetCodelistSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = this.GetCodelistSuperBeans(maintainableRef);
            if (!ObjectUtil.ValidCollection(beans))
            {
                return null;
            }

            return
                (ICodelistSuperObject)SuperObjectRefUtil<ICodelistSuperObject>.ResolveReference(beans, maintainableRef);
        }

        /// <summary>
        /// Gets the codelist super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The <see cref="ISet{ICodelistSuperObject}" />.</returns>
        public ISet<ICodelistSuperObject> GetCodelistSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return this.GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.CodeList)).Codelists;
        }

        /// <summary>
        /// Gets the concept scheme super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The <see cref="IConceptSchemeSuperObject" />.</returns>
        public IConceptSchemeSuperObject GetConceptSchemeSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = this.GetConceptSchemeSuperBeans(maintainableRef);
            if (!ObjectUtil.ValidCollection(beans))
            {
                return null;
            }

            return
                (IConceptSchemeSuperObject)
                SuperObjectRefUtil<IConceptSchemeSuperObject>.ResolveReference(beans, maintainableRef);
        }

        /// <summary>
        /// Gets the concept scheme super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The <see cref="ISet{IConceptSchemeSuperObject}" />.</returns>
        public ISet<IConceptSchemeSuperObject> GetConceptSchemeSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return this.GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.ConceptScheme))
                    .ConceptSchemes;
        }

        /// <summary>
        /// Gets the dataflow super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The <see cref="IDataflowSuperObject" />.</returns>
        public IDataflowSuperObject GetDataflowSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = this.GetDataflowSuperBeans(maintainableRef);
            if (!ObjectUtil.ValidCollection(beans))
            {
                return null;
            }

            return
                (IDataflowSuperObject)SuperObjectRefUtil<IDataflowSuperObject>.ResolveReference(beans, maintainableRef);
        }

        /// <summary>
        /// Gets the dataflow super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The <see cref="ISet{IDataflowSuperObject}" />.</returns>
        public ISet<IDataflowSuperObject> GetDataflowSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return this.GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.Dataflow)).Dataflows;
        }

        /// <summary>
        /// Gets the data structure super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The <see cref="IDataStructureSuperObject" />.</returns>
        public IDataStructureSuperObject GetDataStructureSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = this.GetDataStructureSuperBeans(maintainableRef);
            if (!ObjectUtil.ValidCollection(beans))
            {
                return null;
            }

            return
                (IDataStructureSuperObject)
                SuperObjectRefUtil<IDataStructureSuperObject>.ResolveReference(beans, maintainableRef);
        }

        /// <summary>
        /// Gets the data structure super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The <see cref="ISet{IDataStructureSuperObject}" />.</returns>
        public ISet<IDataStructureSuperObject> GetDataStructureSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return this.GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.Dsd)).DataStructures;
        }

        /// <summary>
        /// Gets the hierarchic code list super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The <see cref="IHierarchicalCodelistSuperObject" />.</returns>
        public IHierarchicalCodelistSuperObject GetHierarchicCodeListSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = this.GetHierarchicCodeListSuperBeans(maintainableRef);
            if (!ObjectUtil.ValidCollection(beans))
            {
                return null;
            }

            return
                (IHierarchicalCodelistSuperObject)
                SuperObjectRefUtil<IHierarchicalCodelistSuperObject>.ResolveReference(beans, maintainableRef);
        }

        /// <summary>
        /// Gets the hierarchic code list super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The <see cref="ISet{IHierarchicalCodelistSuperObject}" />.</returns>
        public ISet<IHierarchicalCodelistSuperObject> GetHierarchicCodeListSuperBeans(
            IMaintainableRefObject maintainableRef)
        {
            return this.GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.HierarchicalCode))
                    .HierarchicalCodelists;
        }

        /// <summary>
        /// Gets the provision agreement super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The <see cref="IProvisionAgreementSuperObject" />.</returns>
        public IProvisionAgreementSuperObject GetProvisionAgreementSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = this.GetProvisionAgreementSuperBeans(maintainableRef);
            if (!ObjectUtil.ValidCollection(beans))
            {
                return null;
            }

            return
                (IProvisionAgreementSuperObject)
                SuperObjectRefUtil<IProvisionAgreementSuperObject>.ResolveReference(beans, maintainableRef);
        }

        /// <summary>
        /// Gets the provision agreement super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The <see cref="ISet{IProvisionAgreementSuperObject}" />.</returns>
        public ISet<IProvisionAgreementSuperObject> GetProvisionAgreementSuperBeans(
            IMaintainableRefObject maintainableRef)
        {
            return this.GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.ProvisionAgreement))
                    .Provisions;
        }

        /// <summary>
        /// Gets the super beans.
        /// </summary>
        /// <param name="structureReference">The s reference.</param>
        /// <returns>The <see cref="ISuperObjects" />.</returns>
        /// <exception cref="System.InvalidOperationException">SdmxObjectBuilder not set at the constructor</exception>
        private ISuperObjects GetSuperBeans(IStructureReference structureReference)
        {
            if (this._superBeanBuilder == null)
            {
                throw new InvalidOperationException(
                    "SdmxObjectBuilder not set at the constructor");
            }

            var sdmxBeans = this._beanRetrievalManager.GetSdmxObjects(structureReference, ResolveCrossReferences.ResolveExcludeAgencies);
            return this._superBeanBuilder.Build(sdmxBeans);
        }
    }
}