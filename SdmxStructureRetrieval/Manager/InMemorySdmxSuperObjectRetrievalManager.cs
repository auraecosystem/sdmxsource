// -----------------------------------------------------------------------
// <copyright file="InMemorySdmxSuperObjectRetrievalManager.cs" company="EUROSTAT">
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
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Registry;
    using Org.Sdmxsource.Sdmx.Util.Objects;
    using Org.Sdmxsource.Sdmx.Util.Objects.Container;

    /// <summary>
    ///     InMemorySdmxSuperObjectRetrievalManager interface
    /// </summary>
    public class InMemorySdmxSuperObjectRetrievalManager : BaseSdmxObjectRetrievalManager
    {
        /// <summary>
        /// The _super objects
        /// </summary>
        private ISuperObjects _superObjects;

        /// <summary>
        ///     Initializes a new instance of the <see cref="InMemorySdmxSuperObjectRetrievalManager" /> class.
        /// </summary>
        /// <param name="superObjects">The super beans.</param>
        public InMemorySdmxSuperObjectRetrievalManager(ISuperObjects superObjects)
        {
            this._superObjects = superObjects;
            if (superObjects == null)
            {
                this._superObjects = new SuperObjects();
            }
        }

        /// <summary>
        /// Gets the category scheme super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>the super object</returns>
        public ICategorySchemeSuperObject GetCategorySchemeSuperBean(IMaintainableRefObject maintainableRef)
        {
            return
                (ICategorySchemeSuperObject)
                SuperObjectRefUtil<ICategorySchemeSuperObject>.ResolveReference(
                    _superObjects.CategorySchemes, 
                    maintainableRef);
        }

        /// <summary>
        ///     Gets the category scheme super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public ISet<ICategorySchemeSuperObject> GetCategorySchemeSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return new SuperObjectRefUtil<ICategorySchemeSuperObject>().ResolveReferences(
                _superObjects.CategorySchemes, 
                maintainableRef);
        }

        /// <summary>
        ///     Gets the codelist super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public ICodelistSuperObject GetCodelistSuperBean(IMaintainableRefObject maintainableRef)
        {
            return
                (ICodelistSuperObject)
                SuperObjectRefUtil<ICodelistSuperObject>.ResolveReference(_superObjects.Codelists, maintainableRef);
        }

        /// <summary>
        ///     Gets the codelist super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public ISet<ICodelistSuperObject> GetCodelistSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return new SuperObjectRefUtil<ICodelistSuperObject>().ResolveReferences(
                _superObjects.Codelists, 
                maintainableRef);
        }

        /// <summary>
        ///     Gets the concept scheme super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public IConceptSchemeSuperObject GetConceptSchemeSuperBean(IMaintainableRefObject maintainableRef)
        {
            return
                (IConceptSchemeSuperObject)
                SuperObjectRefUtil<ICodelistSuperObject>.ResolveReference(_superObjects.ConceptSchemes, maintainableRef);
        }

        /// <summary>
        ///     Gets the concept scheme super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public ISet<IConceptSchemeSuperObject> GetConceptSchemeSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return new SuperObjectRefUtil<IConceptSchemeSuperObject>().ResolveReferences(
                _superObjects.ConceptSchemes, 
                maintainableRef);
        }

        /// <summary>
        ///     Gets the dataflow super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public IDataflowSuperObject GetDataflowSuperBean(IMaintainableRefObject maintainableRef)
        {
            return
                (IDataflowSuperObject)
                SuperObjectRefUtil<IDataflowSuperObject>.ResolveReference(_superObjects.Dataflows, maintainableRef);
        }

        /// <summary>
        ///     Gets the dataflow super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public ISet<IDataflowSuperObject> GetDataflowSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return new SuperObjectRefUtil<IDataflowSuperObject>().ResolveReferences(
                _superObjects.Dataflows, 
                maintainableRef);
        }

        /// <summary>
        ///     Gets the data structure super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public IDataStructureSuperObject GetDataStructureSuperBean(IMaintainableRefObject maintainableRef)
        {
            return
                (IDataStructureSuperObject)
                SuperObjectRefUtil<IDataStructureSuperObject>.ResolveReference(
                    _superObjects.DataStructures, 
                    maintainableRef);
        }

        /// <summary>
        ///     Gets the data structure super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public ISet<IDataStructureSuperObject> GetDataStructureSuperBeans(IMaintainableRefObject maintainableRef)
        {
            return new SuperObjectRefUtil<IDataStructureSuperObject>().ResolveReferences(
                _superObjects.DataStructures, 
                maintainableRef);
        }

        /// <summary>
        ///     Gets the hierarchic code list super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public IHierarchicalCodelistSuperObject GetHierarchicCodeListSuperBean(IMaintainableRefObject maintainableRef)
        {
            return
                (IHierarchicalCodelistSuperObject)
                SuperObjectRefUtil<IHierarchicalCodelistSuperObject>.ResolveReference(
                    _superObjects.HierarchicalCodelists, 
                    maintainableRef);
        }

        /// <summary>
        ///     Gets the hierarchic code list super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public ISet<IHierarchicalCodelistSuperObject> GetHierarchicCodeListSuperBeans(
            IMaintainableRefObject maintainableRef)
        {
            return
                new SuperObjectRefUtil<IHierarchicalCodelistSuperObject>().ResolveReferences(
                    _superObjects.HierarchicalCodelists, 
                    maintainableRef);
        }

        /// <summary>
        ///     Gets the provision agreement super bean.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public IProvisionAgreementSuperObject GetProvisionAgreementSuperBean(IMaintainableRefObject maintainableRef)
        {
            return
                (IProvisionAgreementSuperObject)
                SuperObjectRefUtil<IProvisionAgreementSuperObject>.ResolveReference(
                    _superObjects.Provisions, 
                    maintainableRef);
        }

        /// <summary>
        ///     Gets the provision agreement super beans.
        /// </summary>
        /// <param name="maintainableRef">The maintainable reference.</param>
        /// <returns>The super object</returns>
        public ISet<IProvisionAgreementSuperObject> GetProvisionAgreementSuperBeans(
            IMaintainableRefObject maintainableRef)
        {
            return new SuperObjectRefUtil<IProvisionAgreementSuperObject>().ResolveReferences(
                _superObjects.Provisions, 
                maintainableRef);
        }
    }
}