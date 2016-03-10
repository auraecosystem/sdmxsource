// -----------------------------------------------------------------------
// <copyright file="SdmxSuperObjectRetrievalManager.cs" company="EUROSTAT">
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
    ///     SdmxSuperObjectRetrievalManager
    /// </summary>
    public class SdmxSuperObjectRetrievalManager : BaseSdmxObjectRetrievalManager
    {
        private readonly ISdmxObjectRetrievalManager _beanRetrievalManager;

        private readonly ISuperObjectsBuilder _superBeanBuilder;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxSuperObjectRetrievalManager" /> class.
        /// </summary>
        /// <param name="beanRetrievalManager">The bean retrieval manager.</param>
        /// <param name="superBeanBuilder"></param>
        public SdmxSuperObjectRetrievalManager(
            ISdmxObjectRetrievalManager beanRetrievalManager, 
            ISuperObjectsBuilder superBeanBuilder)
        {
            _beanRetrievalManager = beanRetrievalManager;
            _superBeanBuilder = superBeanBuilder;
        }

        /// <summary>
        ///     Gets the category scheme super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainableRef.</param>
        /// <returns></returns>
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
        ///     Gets the category scheme super beans.
        /// </summary>
        /// <param name="x">The maintainableRef.</param>
        /// <returns></returns>
        public ISet<ICategorySchemeSuperObject> GetCategorySchemeSuperBeans(IMaintainableRefObject x)
        {
            return GetSuperBeans(new StructureReferenceImpl(x, SdmxStructureEnumType.CategoryScheme)).CategorySchemes;
        }

        /// <summary>
        ///     Gets the codelist super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns></returns>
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
        ///     Gets the codelist super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns></returns>
        public ISet<ICodelistSuperObject> GetCodelistSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.CodeList)).Codelists;
        }

        /// <summary>
        ///     Gets the concept scheme super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns></returns>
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
        ///     Gets the concept scheme super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns></returns>
        public ISet<IConceptSchemeSuperObject> GetConceptSchemeSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return
                GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.ConceptScheme))
                    .ConceptSchemes;
        }

        /// <summary>
        ///     Gets the dataflow super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns></returns>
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
        ///     Gets the dataflow super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns></returns>
        public ISet<IDataflowSuperObject> GetDataflowSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.Dataflow)).Dataflows;
        }

        /// <summary>
        ///     Gets the data structure super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns></returns>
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
        ///     Gets the data structure super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns></returns>
        public ISet<IDataStructureSuperObject> GetDataStructureSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.Dsd)).DataStructures;
        }

        /// <summary>
        ///     Gets the hierarchic code list super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns></returns>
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
        ///     Gets the hierarchic code list super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns></returns>
        public ISet<IHierarchicalCodelistSuperObject> GetHierarchicCodeListSuperBeans(
            IMaintainableRefObject maintainableRef)
        {
            return
                GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.HierarchicalCode))
                    .HierarchicalCodelists;
        }

        /// <summary>
        ///     Gets the provision agreement super bean.
        /// </summary>
        /// <param name="x">The x.</param>
        /// <returns></returns>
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
        ///     Gets the provision agreement super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns></returns>
        public ISet<IProvisionAgreementSuperObject> GetProvisionAgreementSuperBeans(
            IMaintainableRefObject maintainableRef)
        {
            return
                GetSuperBeans(new StructureReferenceImpl(maintainableRef, SdmxStructureEnumType.ProvisionAgreement))
                    .Provisions;
        }

        /**
	 * Returns a set of super beans that match the structure reference.
	 * @param sRef
	 * @param resolveCrossReferences
	 * @return
	 */

        /// <summary>
        ///     Gets the super beans.
        /// </summary>
        /// <param name="sRef">The s reference.</param>
        /// <returns></returns>
        /// <exception cref="System.Exception">
        ///     SuperBeansBuilder not set, SdmxSuperBeanRetrievalManagerImpl is @Configurable please
        ///     ensure AspectJ weaving is enabled
        /// </exception>
        private ISuperObjects GetSuperBeans(IStructureReference sRef)
        {
            if (_superBeanBuilder == null)
            {
                throw new Exception(
                    "SuperBeansBuilder not set, SdmxSuperBeanRetrievalManagerImpl is @Configurable please ensure AspectJ weaving is enabled");
            }

            var sdmxBeans = _beanRetrievalManager.GetSdmxObjects(sRef, ResolveCrossReferences.ResolveExcludeAgencies);
            return _superBeanBuilder.Build(sdmxBeans);
        }
    }
}