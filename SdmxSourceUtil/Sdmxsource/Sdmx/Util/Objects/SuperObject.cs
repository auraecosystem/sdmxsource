// -----------------------------------------------------------------------
// <copyright file="SuperObject.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxSourceUtil.
//     SdmxSourceUtil is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxSourceUtil is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxSourceUtil.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Util.Objects
{
    using System.Collections.Generic;
    using System.Collections.ObjectModel;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Process;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Registry;
    using Org.Sdmxsource.Util.Extensions;

    /// <summary>
    ///     SuperObject class
    /// </summary>
    public class SuperObject : ISuperObjects
    {
        /// <summary>
        ///     The _category schemes
        /// </summary>
        private readonly ISet<ICategorySchemeSuperObject> _categorySchemes = new HashSet<ICategorySchemeSuperObject>();

        /// <summary>
        ///     The _codelists
        /// </summary>
        private readonly ISet<ICodelistSuperObject> _codelists = new HashSet<ICodelistSuperObject>();

        /// <summary>
        ///     The _concept schemes
        /// </summary>
        private readonly ISet<IConceptSchemeSuperObject> _conceptSchemes = new HashSet<IConceptSchemeSuperObject>();

        /// <summary>
        ///     The _dataflows
        /// </summary>
        private readonly ISet<IDataflowSuperObject> _dataflows = new HashSet<IDataflowSuperObject>();

        /// <summary>
        ///     The _data structures
        /// </summary>
        private readonly ISet<IDataStructureSuperObject> _dataStructures = new HashSet<IDataStructureSuperObject>();

        /// <summary>
        ///     The hierarchical code list
        /// </summary>
        private readonly ISet<IHierarchicalCodelistSuperObject> _hcls = new HashSet<IHierarchicalCodelistSuperObject>();

        /// <summary>
        ///     The _processes
        /// </summary>
        private readonly ISet<IProcessSuperObject> _processes = new HashSet<IProcessSuperObject>();

        /// <summary>
        ///     The _provision agreement
        /// </summary>
        private readonly ISet<IProvisionAgreementSuperObject> _provisionAgreement =
            new HashSet<IProvisionAgreementSuperObject>();

        /// <summary>
        ///     The _registrations
        /// </summary>
        private readonly ISet<IRegistrationSuperObject> _registrations = new HashSet<IRegistrationSuperObject>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="SuperObject" /> class.
        /// </summary>
        public SuperObject()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SuperObject" /> class.
        /// </summary>
        /// <param name="allBeans">All beans.</param>
        public SuperObject(Collection<IMaintainableSuperObject> allBeans)
        {
            if (allBeans != null)
            {
                foreach (var maintainableObject in allBeans)
                {
                    if (maintainableObject.GetType() == typeof(ICategorySchemeSuperObject))
                    {
                        this._categorySchemes.Add((ICategorySchemeSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(ICodelistSuperObject))
                    {
                        this._codelists.Add((ICodelistSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IConceptSchemeSuperObject))
                    {
                        this._conceptSchemes.Add((IConceptSchemeSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IDataflowSuperObject))
                    {
                        this._dataflows.Add((IDataflowSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IHierarchicalCodelistSuperObject))
                    {
                        this._hcls.Add((IHierarchicalCodelistSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IDataStructureSuperObject))
                    {
                        this._dataStructures.Add((IDataStructureSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IProvisionAgreementSuperObject))
                    {
                        this._provisionAgreement.Add((IProvisionAgreementSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IProcessSuperObject))
                    {
                        this._processes.Add((IProcessSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IRegistrationSuperObject))
                    {
                        this._registrations.Add((IRegistrationSuperObject)maintainableObject);
                    }
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SuperObject" /> class.
        /// </summary>
        /// <param name="beans">The beans.</param>
        public SuperObject(IEnumerable<ISuperObjects> beans)
        {
            foreach (var sdmxObject in beans)
            {
                this._categorySchemes.UnionWith(sdmxObject.CategorySchemes);
                this._codelists.UnionWith(sdmxObject.Codelists);
                this._conceptSchemes.UnionWith(sdmxObject.ConceptSchemes);
                this._dataflows.UnionWith(sdmxObject.Dataflows);
                this._hcls.UnionWith(sdmxObject.HierarchicalCodelists);
                this._dataStructures.UnionWith(sdmxObject.DataStructures);
                this._provisionAgreement.UnionWith(sdmxObject.Provisions);
                this._processes.UnionWith(sdmxObject.Processes);
                this._registrations.UnionWith(sdmxObject.Registartions);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IMaintainableSuperObject Set.  Gets an empty set if no MaintainableBaseObjects are stored
        ///     in this container
        /// </summary>
        public ISet<IMaintainableSuperObject> AllMaintainables
        {
            get
            {
                var returnSet = new HashSet<IMaintainableSuperObject>();
                returnSet.AddAll(this._categorySchemes);
                returnSet.AddAll(this._codelists);
                returnSet.AddAll(this._conceptSchemes);
                returnSet.AddAll(this._dataflows);
                returnSet.AddAll(this._hcls);
                returnSet.AddAll(this._dataStructures);
                returnSet.AddAll(this._provisionAgreement);
                returnSet.AddAll(this._processes);
                returnSet.AddAll(this._registrations);
                return returnSet;
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the ICategorySchemeSuperObject Set.  Gets an empty set if no CategorySchemeBaseObjects are
        ///     stored in this container
        /// </summary>
        public ISet<ICategorySchemeSuperObject> CategorySchemes
        {
            get
            {
                return new HashSet<ICategorySchemeSuperObject>(this._categorySchemes);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the ICodelistSuperObject Set.  Gets an empty set if no CodelistBaseObjects are stored in this
        ///     container
        /// </summary>
        public ISet<ICodelistSuperObject> Codelists
        {
            get
            {
                return new HashSet<ICodelistSuperObject>(this._codelists);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IConceptSchemeSuperObject Set.  Gets an empty set if no ConceptSchemeBaseObjects are
        ///     stored in this container
        /// </summary>
        public ISet<IConceptSchemeSuperObject> ConceptSchemes
        {
            get
            {
                return new HashSet<IConceptSchemeSuperObject>(this._conceptSchemes);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IDataflowSuperObject Set.  Gets an empty set if no DataflowBaseObjects are stored in this
        ///     container
        /// </summary>
        public ISet<IDataflowSuperObject> Dataflows
        {
            get
            {
                return new HashSet<IDataflowSuperObject>(this._dataflows);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the KeyFamilyBaseObjects Set.  Gets an empty set if no KeyFamilyBaseObjects are stored in
        ///     this container
        /// </summary>
        public ISet<IDataStructureSuperObject> DataStructures
        {
            get
            {
                return new HashSet<IDataStructureSuperObject>(this._dataStructures);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IHierarchicalCodelistSuperObject Set.  Gets an empty set if no
        ///     HierarchicalCodelistBaseObjects are stored in this container
        /// </summary>
        public ISet<IHierarchicalCodelistSuperObject> HierarchicalCodelists
        {
            get
            {
                return new HashSet<IHierarchicalCodelistSuperObject>(this._hcls);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IProcessSuperObject Set.  Gets an empty set if no ProcessBaseObjects are stored in this
        ///     container
        /// </summary>
        public ISet<IProcessSuperObject> Processes
        {
            get
            {
                return new HashSet<IProcessSuperObject>(this._processes);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IProvisionAgreementSuperObject Set.  Gets an empty set if no
        ///     ProvisionAgreementBaseObjects are stored in this container
        /// </summary>
        public ISet<IProvisionAgreementSuperObject> Provisions
        {
            get
            {
                return new HashSet<IProvisionAgreementSuperObject>(this._provisionAgreement);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IRegistrationSuperObject Set.  Gets an empty set if no RegistrationBaseObjects are stored
        ///     in this container
        /// </summary>
        public ISet<IRegistrationSuperObject> Registartions
        {
            get
            {
                return new HashSet<IRegistrationSuperObject>(this._registrations);
            }
        }

        /// <summary>
        ///     Adds the category scheme.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void AddCategoryScheme(ICategorySchemeSuperObject bean)
        {
            if (bean != null)
            {
                this._categorySchemes.Remove(bean);
                this._categorySchemes.Add(bean);
            }
        }

        /// <summary>
        ///     Adds the codelist.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void AddCodelist(ICodelistSuperObject bean)
        {
            if (bean != null)
            {
                this._codelists.Remove(bean);
                this._codelists.Add(bean);
            }
        }

        /// <summary>
        ///     Adds the concept scheme.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void AddConceptScheme(IConceptSchemeSuperObject bean)
        {
            if (bean != null)
            {
                this._conceptSchemes.Remove(bean);
                this._conceptSchemes.Add(bean);
            }
        }

        /// <summary>
        ///     Adds the dataflow.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void AddDataflow(IDataflowSuperObject bean)
        {
            if (bean != null)
            {
                this._dataflows.Remove(bean);
                this._dataflows.Add(bean);
            }
        }

        /// <summary>
        ///     Adds the data structure.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void AddDataStructure(IDataStructureSuperObject bean)
        {
            if (bean != null)
            {
                this._dataStructures.Remove(bean);
                this._dataStructures.Add(bean);
            }
        }

        /// <summary>
        ///     Adds the hierarchical codelist.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void AddHierarchicalCodelist(IHierarchicalCodelistSuperObject bean)
        {
            if (bean != null)
            {
                this._hcls.Remove(bean);
                this._hcls.Add(bean);
            }
        }

        /// <summary>
        ///     Adds the maintainable.
        /// </summary>
        /// <param name="bean">The bean.</param>
        /// <exception cref="SdmxNotImplementedException">
        ///     SuperBeansImpl.addMaintainable of type :  +
        ///     bean.BuiltFrom.StructureType.StructureType
        /// </exception>
        public void AddMaintainable(IMaintainableSuperObject bean)
        {
            switch (bean.BuiltFrom.StructureType.EnumType)
            {
                case SdmxStructureEnumType.CategoryScheme:
                    this.AddCategoryScheme((ICategorySchemeSuperObject)bean);
                    break;
                case SdmxStructureEnumType.CodeList:
                    this.AddCodelist((ICodelistSuperObject)bean);
                    break;
                case SdmxStructureEnumType.ConceptScheme:
                    this.AddConceptScheme((IConceptSchemeSuperObject)bean);
                    break;
                case SdmxStructureEnumType.Dataflow:
                    this.AddDataflow((IDataflowSuperObject)bean);
                    break;
                case SdmxStructureEnumType.HierarchicalCodelist:
                    this.AddHierarchicalCodelist((IHierarchicalCodelistSuperObject)bean);
                    break;
                case SdmxStructureEnumType.Dsd:
                    this.AddDataStructure((IDataStructureSuperObject)bean);
                    break;
                case SdmxStructureEnumType.Process:
                    this.AddProcess((IProcessSuperObject)bean);
                    break;
                case SdmxStructureEnumType.ProvisionAgreement:
                    this.AddProvision((IProvisionAgreementSuperObject)bean);
                    break;
                case SdmxStructureEnumType.Registration:
                    this.AddRegistration((IRegistrationSuperObject)bean);
                    break;
                default:
                    throw new SdmxNotImplementedException(
                        "SuperBeansImpl.addMaintainable of type : " + bean.BuiltFrom.StructureType.StructureType);
            }
        }

        /// <summary>
        ///     Adds the process.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void AddProcess(IProcessSuperObject bean)
        {
            if (bean != null)
            {
                this._processes.Remove(bean);
                this._processes.Add(bean);
            }
        }

        /// <summary>
        ///     Adds the provision.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void AddProvision(IProvisionAgreementSuperObject bean)
        {
            if (bean != null)
            {
                this._provisionAgreement.Remove(bean);
                this._provisionAgreement.Add(bean);
            }
        }

        /// <summary>
        ///     Adds the registration.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void AddRegistration(IRegistrationSuperObject bean)
        {
            if (bean != null)
            {
                this._registrations.Remove(bean);
                this._registrations.Add(bean);
            }
        }

        /// <summary>
        ///     Merges the specified super beans.
        /// </summary>
        /// <param name="superBeans">The super beans.</param>
        public void Merge(ISuperObjects superBeans)
        {
            foreach (var maintainable in superBeans.AllMaintainables)
            {
                this.AddMaintainable(maintainable);
            }
        }

        /// <summary>
        ///     Removes the category scheme.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void RemoveCategoryScheme(ICategorySchemeSuperObject bean)
        {
            this._categorySchemes.Remove(bean);
        }

        /// <summary>
        ///     Removes the codelist.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void RemoveCodelist(ICodelistSuperObject bean)
        {
            this._codelists.Remove(bean);
        }

        /// <summary>
        ///     Removes the concept scheme.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void RemoveConceptScheme(IConceptSchemeSuperObject bean)
        {
            this._conceptSchemes.Remove(bean);
        }

        /// <summary>
        ///     Removes the dataflow.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void RemoveDataflow(IDataflowSuperObject bean)
        {
            this._dataflows.Remove(bean);
        }

        /// <summary>
        ///     Removes the data structure.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void RemoveDataStructure(IDataStructureSuperObject bean)
        {
            this._dataStructures.Remove(bean);
        }

        /// <summary>
        ///     Removes the hierarchical codelist.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void RemoveHierarchicalCodelist(IHierarchicalCodelistSuperObject bean)
        {
            this._hcls.Remove(bean);
        }

        /// <summary>
        ///     Removes the process.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void RemoveProcess(IProcessSuperObject bean)
        {
            this._processes.Remove(bean);
        }

        /// <summary>
        ///     Removes the provision.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void RemoveProvision(IProvisionAgreementSuperObject bean)
        {
            this._provisionAgreement.Remove(bean);
        }

        /// <summary>
        ///     Removes the registration.
        /// </summary>
        /// <param name="bean">The bean.</param>
        public void RemoveRegistration(IRegistrationSuperObject bean)
        {
            this._registrations.Remove(bean);
        }
    }
}