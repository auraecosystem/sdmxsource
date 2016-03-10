// -----------------------------------------------------------------------
// <copyright file="SuperObject.cs" company="EUROSTAT">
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
    ///     SuperObject
    /// </summary>
    public class SuperObject : ISuperObjects
    {
        private readonly ISet<ICategorySchemeSuperObject> _categorySchemes = new HashSet<ICategorySchemeSuperObject>();

        private readonly ISet<ICodelistSuperObject> _codelists = new HashSet<ICodelistSuperObject>();

        private readonly ISet<IConceptSchemeSuperObject> _conceptSchemes = new HashSet<IConceptSchemeSuperObject>();

        private readonly ISet<IDataflowSuperObject> _dataflows = new HashSet<IDataflowSuperObject>();

        private readonly ISet<IDataStructureSuperObject> _dataStructures = new HashSet<IDataStructureSuperObject>();

        private readonly ISet<IHierarchicalCodelistSuperObject> _hcls = new HashSet<IHierarchicalCodelistSuperObject>();

        private readonly ISet<IProcessSuperObject> _processes = new HashSet<IProcessSuperObject>();

        private readonly ISet<IProvisionAgreementSuperObject> _provisionAgreement =
            new HashSet<IProvisionAgreementSuperObject>();

        private readonly ISet<IRegistrationSuperObject> _registrations = new HashSet<IRegistrationSuperObject>();

        /// <summary>
        ///     Default constuctor
        /// </summary>
        public SuperObject()
        {
        }

        /// <summary>
        /// </summary>
        /// <param name="allBeans"></param>
        public SuperObject(Collection<IMaintainableSuperObject> allBeans)
        {
            if (allBeans != null)
            {
                foreach (var maintainableObject in allBeans)
                {
                    if (maintainableObject.GetType() == typeof(ICategorySchemeSuperObject))
                    {
                        _categorySchemes.Add((ICategorySchemeSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(ICodelistSuperObject))
                    {
                        _codelists.Add((ICodelistSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IConceptSchemeSuperObject))
                    {
                        _conceptSchemes.Add((IConceptSchemeSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IDataflowSuperObject))
                    {
                        _dataflows.Add((IDataflowSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IHierarchicalCodelistSuperObject))
                    {
                        _hcls.Add((IHierarchicalCodelistSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IDataStructureSuperObject))
                    {
                        _dataStructures.Add((IDataStructureSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IProvisionAgreementSuperObject))
                    {
                        _provisionAgreement.Add((IProvisionAgreementSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IProcessSuperObject))
                    {
                        _processes.Add((IProcessSuperObject)maintainableObject);
                    }
                    else if (maintainableObject.GetType() == typeof(IRegistrationSuperObject))
                    {
                        _registrations.Add((IRegistrationSuperObject)maintainableObject);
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
                _categorySchemes.UnionWith(sdmxObject.CategorySchemes);
                _codelists.UnionWith(sdmxObject.Codelists);
                _conceptSchemes.UnionWith(sdmxObject.ConceptSchemes);
                _dataflows.UnionWith(sdmxObject.Dataflows);
                _hcls.UnionWith(sdmxObject.HierarchicalCodelists);
                _dataStructures.UnionWith(sdmxObject.DataStructures);
                _provisionAgreement.UnionWith(sdmxObject.Provisions);
                _processes.UnionWith(sdmxObject.Processes);
                _registrations.UnionWith(sdmxObject.Registartions);
            }
        }

        public ISet<IMaintainableSuperObject> AllMaintainables
        {
            get
            {
                var returnSet = new HashSet<IMaintainableSuperObject>();
                returnSet.AddAll(_categorySchemes);
                returnSet.AddAll(_codelists);
                returnSet.AddAll(_conceptSchemes);
                returnSet.AddAll(_dataflows);
                returnSet.AddAll(_hcls);
                returnSet.AddAll(_dataStructures);
                returnSet.AddAll(_provisionAgreement);
                returnSet.AddAll(_processes);
                returnSet.AddAll(_registrations);
                return returnSet;
            }
        }

        public ISet<ICategorySchemeSuperObject> CategorySchemes
        {
            get
            {
                return new HashSet<ICategorySchemeSuperObject>(_categorySchemes);
            }
        }

        public ISet<ICodelistSuperObject> Codelists
        {
            get
            {
                return new HashSet<ICodelistSuperObject>(_codelists);
            }
        }

        public ISet<IConceptSchemeSuperObject> ConceptSchemes
        {
            get
            {
                return new HashSet<IConceptSchemeSuperObject>(_conceptSchemes);
            }
        }

        public ISet<IDataflowSuperObject> Dataflows
        {
            get
            {
                return new HashSet<IDataflowSuperObject>(_dataflows);
            }
        }

        public ISet<IDataStructureSuperObject> DataStructures
        {
            get
            {
                return new HashSet<IDataStructureSuperObject>(_dataStructures);
            }
        }

        public ISet<IHierarchicalCodelistSuperObject> HierarchicalCodelists
        {
            get
            {
                return new HashSet<IHierarchicalCodelistSuperObject>(_hcls);
            }
        }

        public ISet<IProcessSuperObject> Processes
        {
            get
            {
                return new HashSet<IProcessSuperObject>(_processes);
            }
        }

        public ISet<IProvisionAgreementSuperObject> Provisions
        {
            get
            {
                return new HashSet<IProvisionAgreementSuperObject>(_provisionAgreement);
            }
        }

        public ISet<IRegistrationSuperObject> Registartions
        {
            get
            {
                return new HashSet<IRegistrationSuperObject>(_registrations);
            }
        }

        public void AddCategoryScheme(ICategorySchemeSuperObject bean)
        {
            if (bean != null)
            {
                _categorySchemes.Remove(bean);
                _categorySchemes.Add(bean);
            }
        }

        public void AddCodelist(ICodelistSuperObject bean)
        {
            if (bean != null)
            {
                _codelists.Remove(bean);
                _codelists.Add(bean);
            }
        }

        public void AddConceptScheme(IConceptSchemeSuperObject bean)
        {
            if (bean != null)
            {
                _conceptSchemes.Remove(bean);
                _conceptSchemes.Add(bean);
            }
        }

        public void AddDataflow(IDataflowSuperObject bean)
        {
            if (bean != null)
            {
                _dataflows.Remove(bean);
                _dataflows.Add(bean);
            }
        }

        public void AddDataStructure(IDataStructureSuperObject bean)
        {
            if (bean != null)
            {
                _dataStructures.Remove(bean);
                _dataStructures.Add(bean);
            }
        }

        public void AddHierarchicalCodelist(IHierarchicalCodelistSuperObject bean)
        {
            if (bean != null)
            {
                _hcls.Remove(bean);
                _hcls.Add(bean);
            }
        }

        public void AddMaintainable(IMaintainableSuperObject bean)
        {
            switch (bean.BuiltFrom.StructureType.EnumType)
            {
                case SdmxStructureEnumType.CategoryScheme:
                    AddCategoryScheme((ICategorySchemeSuperObject)bean);
                    break;
                case SdmxStructureEnumType.CodeList:
                    AddCodelist((ICodelistSuperObject)bean);
                    break;
                case SdmxStructureEnumType.ConceptScheme:
                    AddConceptScheme((IConceptSchemeSuperObject)bean);
                    break;
                case SdmxStructureEnumType.Dataflow:
                    AddDataflow((IDataflowSuperObject)bean);
                    break;
                case SdmxStructureEnumType.HierarchicalCodelist:
                    AddHierarchicalCodelist((IHierarchicalCodelistSuperObject)bean);
                    break;
                case SdmxStructureEnumType.Dsd:
                    AddDataStructure((IDataStructureSuperObject)bean);
                    break;
                case SdmxStructureEnumType.Process:
                    AddProcess((IProcessSuperObject)bean);
                    break;
                case SdmxStructureEnumType.ProvisionAgreement:
                    AddProvision((IProvisionAgreementSuperObject)bean);
                    break;
                case SdmxStructureEnumType.Registration:
                    AddRegistration((IRegistrationSuperObject)bean);
                    break;
                default:
                    throw new SdmxNotImplementedException(
                        "SuperBeansImpl.addMaintainable of type : " + bean.BuiltFrom.StructureType.StructureType);
            }
        }

        public void AddProcess(IProcessSuperObject bean)
        {
            if (bean != null)
            {
                _processes.Remove(bean);
                _processes.Add(bean);
            }
        }

        public void AddProvision(IProvisionAgreementSuperObject bean)
        {
            if (bean != null)
            {
                _provisionAgreement.Remove(bean);
                _provisionAgreement.Add(bean);
            }
        }

        public void AddRegistration(IRegistrationSuperObject bean)
        {
            if (bean != null)
            {
                _registrations.Remove(bean);
                _registrations.Add(bean);
            }
        }

        public void Merge(ISuperObjects superBeans)
        {
            foreach (var maintainable in superBeans.AllMaintainables)
            {
                AddMaintainable(maintainable);
            }
        }

        public void RemoveCategoryScheme(ICategorySchemeSuperObject bean)
        {
            _categorySchemes.Remove(bean);
        }

        public void RemoveCodelist(ICodelistSuperObject bean)
        {
            _codelists.Remove(bean);
        }

        public void RemoveConceptScheme(IConceptSchemeSuperObject bean)
        {
            _conceptSchemes.Remove(bean);
        }

        public void RemoveDataflow(IDataflowSuperObject bean)
        {
            _dataflows.Remove(bean);
        }

        public void RemoveDataStructure(IDataStructureSuperObject bean)
        {
            _dataStructures.Remove(bean);
        }

        public void RemoveHierarchicalCodelist(IHierarchicalCodelistSuperObject bean)
        {
            _hcls.Remove(bean);
        }

        public void RemoveProcess(IProcessSuperObject bean)
        {
            _processes.Remove(bean);
        }

        public void RemoveProvision(IProvisionAgreementSuperObject bean)
        {
            _provisionAgreement.Remove(bean);
        }

        public void RemoveRegistration(IRegistrationSuperObject bean)
        {
            _registrations.Remove(bean);
        }
    }
}