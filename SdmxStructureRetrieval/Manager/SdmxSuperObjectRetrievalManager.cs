// -----------------------------------------------------------------------
// <copyright file="SdmxSuperObjectRetrievalManager.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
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
    ///     SdmxSuperObjectRetrievalManager class
    /// </summary>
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
        /// <param name="beanRetrievalManager">The bean retrieval manager.</param>
        /// <param name="superBeanBuilder">The super bean builder.</param>
        public SdmxSuperObjectRetrievalManager(
            ISdmxObjectRetrievalManager beanRetrievalManager, 
            ISuperObjectsBuilder superBeanBuilder)
        {
            _beanRetrievalManager = beanRetrievalManager;
            _superBeanBuilder = superBeanBuilder;
        }

        /// <summary>
        /// Gets the category scheme super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainableRef.</param>
        /// <returns>The categorisation super object</returns>
        public ICategorisationSuperObject GetCategorySchemeSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = GetCategorySchemeSuperBeans(maintainableRef);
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
        /// <param name="x">The maintainableRef.</param>
        /// <returns>The category scheme super object</returns>
        public ISet<ICategorySchemeSuperObject> GetCategorySchemeSuperBeans(IMaintainableRefObject x)
        {
            return GetSuperBeans(new StructureReferenceImpl(x, SdmxStructureEnumType.CategoryScheme)).CategorySchemes;
        }

        /// <summary>
        /// Gets the codelist super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The code list super object</returns>
        public ICodelistSuperObject GetCodelistSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = GetCodelistSuperBeans(maintainableRef);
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
        /// <returns>The super object</returns>
        public ISet<ICodelistSuperObject> GetCodelistSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.CodeList)).Codelists;
        }

        /// <summary>
        /// Gets the concept scheme super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public IConceptSchemeSuperObject GetConceptSchemeSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = GetConceptSchemeSuperBeans(maintainableRef);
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
        /// <returns>The super object</returns>
        public ISet<IConceptSchemeSuperObject> GetConceptSchemeSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return
                GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.ConceptScheme))
                    .ConceptSchemes;
        }

        /// <summary>
        /// Gets the dataflow super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public IDataflowSuperObject GetDataflowSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = GetDataflowSuperBeans(maintainableRef);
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
        /// <returns>The super object</returns>
        public ISet<IDataflowSuperObject> GetDataflowSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.Dataflow)).Dataflows;
        }

        /// <summary>
        /// Gets the data structure super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public IDataStructureSuperObject GetDataStructureSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = GetDataStructureSuperBeans(maintainableRef);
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
        /// <returns>The super object</returns>
        public ISet<IDataStructureSuperObject> GetDataStructureSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.Dsd)).DataStructures;
        }

        /// <summary>
        /// Gets the hierarchic code list super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public IHierarchicalCodelistSuperObject GetHierarchicCodeListSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = GetHierarchicCodeListSuperBeans(maintainableRef);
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
        /// <returns>The super object</returns>
        public ISet<IHierarchicalCodelistSuperObject> GetHierarchicCodeListSuperBeans(
            IMaintainableRefObject maintainableRef)
        {
            return
                GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.HierarchicalCode))
                    .HierarchicalCodelists;
        }

        /// <summary>
        /// Gets the provision agreement super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public IProvisionAgreementSuperObject GetProvisionAgreementSuperBean(IMaintainableRefObject maintainableRef)
        {
            var beans = GetProvisionAgreementSuperBeans(maintainableRef);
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
        /// <returns>The super object</returns>
        public ISet<IProvisionAgreementSuperObject> GetProvisionAgreementSuperBeans(
            IMaintainableRefObject maintainableRef)
        {
            return
                GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.ProvisionAgreement))
                    .Provisions;
        }

        /// <summary>
        /// Gets the super beans.
        /// </summary>
        /// <param name="sref">The reference.</param>
        /// <returns>The super objects</returns>
        /// <exception cref="Exception">SuperBeansBuilder not set, weaving is enabled</exception>
        /// <exception cref="System.Exception">SuperBeansBuilder not set, please
        /// ensure AspectJ weaving is enabled</exception>
        private ISuperObjects GetSuperBeans(IStructureReference sref)
        {
            if (_superBeanBuilder == null)
            {
                throw new Exception(
                    "SuperBeansBuilder not set, SdmxSuperBeanRetrievalManagerImpl is @Configurable please ensure AspectJ weaving is enabled");
            }

            var sdmxBeans = _beanRetrievalManager.GetSdmxObjects(sref, ResolveCrossReferences.ResolveExcludeAgencies);
            return _superBeanBuilder.Build(sdmxBeans);
        }
    }
}