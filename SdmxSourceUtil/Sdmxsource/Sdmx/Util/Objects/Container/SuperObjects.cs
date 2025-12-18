// -----------------------------------------------------------------------
// <copyright file="SuperObjects.cs" company="EUROSTAT">
//   Date Created : 2013-05-31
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


using System;
using System.Collections.Generic;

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

namespace Org.Sdmxsource.Sdmx.Util.Objects.Container
{
    /// <summary>
    ///     SuperObjects class
    /// </summary>
    public class SuperObjects : ISuperObjects
    {
        /// <summary>
        ///     The _categorySchemes
        /// </summary>
        private readonly HashSet<ICategorySchemeSuperObject> _categorySchemes = new HashSet<ICategorySchemeSuperObject>();

        /// <summary>
        ///     The _codelists
        /// </summary>
        private readonly HashSet<ICodelistSuperObject> _codelists = new HashSet<ICodelistSuperObject>();

        /// <summary>
        ///     The _conceptSchemes
        /// </summary>
        private readonly HashSet<IConceptSchemeSuperObject> _conceptSchemes = new HashSet<IConceptSchemeSuperObject>();

        /// <summary>
        ///     The _dataflows
        /// </summary>
        private readonly HashSet<IDataflowSuperObject> _dataflows = new HashSet<IDataflowSuperObject>();

        /// <summary>
        ///     The _dataStructures
        /// </summary>
        private readonly HashSet<IDataStructureSuperObject> _dataStructures = new HashSet<IDataStructureSuperObject>();

        /// <summary>
        ///     The _hcls
        /// </summary>
        private readonly HashSet<IHierarchicalCodelistSuperObject> _hcls = new HashSet<IHierarchicalCodelistSuperObject>();

        /// <summary>
        ///     The _processes
        /// </summary>
        private readonly HashSet<IProcessSuperObject> _processes = new HashSet<IProcessSuperObject>();

        /// <summary>
        ///     The _provisionAgreement
        /// </summary>
        private readonly HashSet<IProvisionAgreementSuperObject> _provisionAgreement =
            new HashSet<IProvisionAgreementSuperObject>();

        /// <summary>
        ///     The _registrations
        /// </summary>
        private readonly HashSet<IRegistrationSuperObject> _registrations = new HashSet<IRegistrationSuperObject>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="SuperObjects" /> class.
        /// </summary>
        public SuperObjects()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SuperObjects" /> class.
        /// </summary>
        /// <param name="maintainables">
        ///     The maintainables.
        /// </param>
        public SuperObjects(IEnumerable<IMaintainableSuperObject> maintainables)
        {
            if (maintainables != null)
            {
                foreach (IMaintainableSuperObject currentMaintainable in maintainables)
                {
                    _categorySchemes.AddIfOfType(currentMaintainable);
                    _codelists.AddIfOfType(currentMaintainable);
                    _conceptSchemes.AddIfOfType(currentMaintainable);
                    _dataflows.AddIfOfType(currentMaintainable);
                    _hcls.AddIfOfType(currentMaintainable);
                    _dataStructures.AddIfOfType(currentMaintainable);
                    if (currentMaintainable.BuiltFrom.StructureType == SdmxStructureType.GetFromEnum(SdmxStructureEnumType.ProvisionAgreement))
                    {
                        _provisionAgreement.AddIfOfType(currentMaintainable);
                    }

                    _processes.AddIfOfType(currentMaintainable);
                    _registrations.AddIfOfType(currentMaintainable);
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SuperObjects" /> class.
        /// </summary>
        /// <param name="superObjects">
        ///     The objects base
        /// </param>
        public SuperObjects(params ISuperObjects[] superObjects)
        {
            if (superObjects != null)
            {
                foreach (ISuperObjects currentObjectBase in superObjects)
                {
                    _categorySchemes.UnionWith(currentObjectBase.CategorySchemes);
                    _codelists.UnionWith(currentObjectBase.Codelists);
                    _conceptSchemes.UnionWith(currentObjectBase.ConceptSchemes);
                    _dataflows.UnionWith(currentObjectBase.Dataflows);
                    _hcls.UnionWith(currentObjectBase.HierarchicalCodelists);
                    _dataStructures.UnionWith(currentObjectBase.DataStructures);
                    _provisionAgreement.UnionWith(currentObjectBase.Provisions);
                    _processes.UnionWith(currentObjectBase.Processes);
                    _registrations.UnionWith(currentObjectBase.Registartions);
                }
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IMaintainableSuperObject Set.  Gets an empty set if no MaintainableBaseObjects are stored
        ///     in this container
        /// </summary>
        /// <value> </value>
        public ISet<IMaintainableSuperObject> AllMaintainables
        {
            get
            {
                HashSet<IMaintainableSuperObject> returnSet = new HashSet<IMaintainableSuperObject>();

                returnSet.UnionWith(_categorySchemes);
                returnSet.UnionWith(_codelists);
                returnSet.UnionWith(_conceptSchemes);
                returnSet.UnionWith(_dataflows);
                returnSet.UnionWith(_hcls);
                returnSet.UnionWith(_dataStructures);
                returnSet.UnionWith(_provisionAgreement);
                returnSet.UnionWith(_processes);
                returnSet.UnionWith(_registrations);

                return returnSet;
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the ICategorySchemeSuperObject Set.  Gets an empty set if no CategorySchemeBaseObjects are
        ///     stored in this container
        /// </summary>
        /// <value> </value>
        public ISet<ICategorySchemeSuperObject> CategorySchemes
        {
            get
            {
                return new HashSet<ICategorySchemeSuperObject>(_categorySchemes);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the ICodelistSuperObject Set.  Gets an empty set if no CodelistBaseObjects are stored in this
        ///     container
        /// </summary>
        /// <value> </value>
        public ISet<ICodelistSuperObject> Codelists
        {
            get
            {
                return new HashSet<ICodelistSuperObject>(_codelists);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IConceptSchemeSuperObject Set.  Gets an empty set if no ConceptSchemeBaseObjects are
        ///     stored in this container
        /// </summary>
        /// <value> </value>
        public ISet<IConceptSchemeSuperObject> ConceptSchemes
        {
            get
            {
                return new HashSet<IConceptSchemeSuperObject>(_conceptSchemes);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IDataflowSuperObject Set.  Gets an empty set if no DataflowBaseObjects are stored in this
        ///     container
        /// </summary>
        /// <value> </value>
        public ISet<IDataflowSuperObject> Dataflows
        {
            get
            {
                return new HashSet<IDataflowSuperObject>(_dataflows);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the KeyFamilyBaseObjects Set.  Gets an empty set if no KeyFamilyBaseObjects are stored in
        ///     this container
        /// </summary>
        /// <value> </value>
        public ISet<IDataStructureSuperObject> DataStructures
        {
            get
            {
                return new HashSet<IDataStructureSuperObject>(_dataStructures);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IHierarchicalCodelistSuperObject Set.  Gets an empty set if no
        ///     HierarchicalCodelistBaseObjects are stored in this container
        /// </summary>
        /// <value> </value>
        public ISet<IHierarchicalCodelistSuperObject> HierarchicalCodelists
        {
            get
            {
                return new HashSet<IHierarchicalCodelistSuperObject>(_hcls);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IProcessSuperObject Set.  Gets an empty set if no ProcessBaseObjects are stored in this
        ///     container
        /// </summary>
        /// <value> </value>
        public ISet<IProcessSuperObject> Processes
        {
            get
            {
                return new HashSet<IProcessSuperObject>(_processes);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IProvisionAgreementSuperObject Set.  Gets an empty set if no
        ///     ProvisionAgreementBaseObjects are stored in this container
        /// </summary>
        /// <value> </value>
        public ISet<IProvisionAgreementSuperObject> Provisions
        {
            get
            {
                return new HashSet<IProvisionAgreementSuperObject>(_provisionAgreement);
            }
        }

        /// <summary>
        ///     Gets a <b>copy</b> of the IRegistrationSuperObject Set.  Gets an empty set if no RegistrationBaseObjects are stored
        ///     in this container
        /// </summary>
        /// <value> </value>
        public ISet<IRegistrationSuperObject> Registartions
        {
            get
            {
                return new HashSet<IRegistrationSuperObject>(_registrations);
            }
        }

        /// <summary>
        ///     Add a ICategorySchemeSuperObject to this container, overwrite if one already exists with the same URN
        /// </summary>
        /// <param name="categorySchemeObject">The object. </param>
        public void AddCategoryScheme(ICategorySchemeSuperObject categorySchemeObject)
        {
            if (categorySchemeObject != null)
            {
                _categorySchemes.Remove(categorySchemeObject);
                _categorySchemes.Add(categorySchemeObject);
            }
        }

        /// <summary>
        ///     Add a ICodelistSuperObject to this container, overwrite if one already exists with the same URN
        /// </summary>
        /// <param name="codelistObject">Codelist object. </param>
        public void AddCodelist(ICodelistSuperObject codelistObject)
        {
            if (codelistObject != null)
            {
                _codelists.Remove(codelistObject);
                _codelists.Add(codelistObject);
            }
        }

        /// <summary>
        ///     Add a IConceptSchemeSuperObject to this container, overwrite if one already exists with the same URN
        /// </summary>
        /// <param name="conceptSchemeObject"> ConceptScheme object </param>
        public void AddConceptScheme(IConceptSchemeSuperObject conceptSchemeObject)
        {
            if (conceptSchemeObject != null)
            {
                _conceptSchemes.Remove(conceptSchemeObject);
                _conceptSchemes.Add(conceptSchemeObject);
            }
        }

        /// <summary>
        ///     Add a IDataflowSuperObject to this container, overwrite if one already exists with the same URN
        /// </summary>
        /// <param name="dataflowObject">Dataflow Object </param>
        public void AddDataflow(IDataflowSuperObject dataflowObject)
        {
            if (dataflowObject != null)
            {
                _dataflows.Remove(dataflowObject);
                _dataflows.Add(dataflowObject);
            }
        }

        /// <summary>
        ///     Add a IDataStructureSuperObject to this container, overwrite if one already exists with the same URN
        /// </summary>
        /// <param name="dataStructureObject">Datastructure object. </param>
        public void AddDataStructure(IDataStructureSuperObject dataStructureObject)
        {
            if (dataStructureObject != null)
            {
                _dataStructures.Remove(dataStructureObject);
                _dataStructures.Add(dataStructureObject);
            }
        }

        /// <summary>
        ///     Add a IHierarchicalCodelistSuperObject to this container, overwrite if one already exists with the same URN
        /// </summary>
        /// <param name="hierarchicalCodelistObject"> HierarchicalCodelist Object </param>
        public void AddHierarchicalCodelist(IHierarchicalCodelistSuperObject hierarchicalCodelistObject)
        {
            if (hierarchicalCodelistObject != null)
            {
                _hcls.Remove(hierarchicalCodelistObject);
                _hcls.Add(hierarchicalCodelistObject);
            }
        }

        /// <summary>
        ///     The add maintainable.
        /// </summary>
        /// <param name="maintainableObject">
        ///     The categorySchemeObject.
        /// </param>
        /// <exception cref="ArgumentNullException"><paramref name="maintainableObject"/> is <see langword="null" />.</exception>
        public void AddMaintainable(IMaintainableSuperObject maintainableObject)
        {
            if (maintainableObject == null)
            {
                throw new ArgumentNullException("maintainableObject");
            }

            switch (maintainableObject.BuiltFrom.StructureType.EnumType)
            {
                case SdmxStructureEnumType.CategoryScheme:
                    AddCategoryScheme((ICategorySchemeSuperObject)maintainableObject);
                    break;

                case SdmxStructureEnumType.CodeList:
                    AddCodelist((ICodelistSuperObject)maintainableObject);
                    break;

                case SdmxStructureEnumType.ConceptScheme:
                    AddConceptScheme((IConceptSchemeSuperObject)maintainableObject);
                    break;

                case SdmxStructureEnumType.Dataflow:
                    AddDataflow((IDataflowSuperObject)maintainableObject);
                    break;

                case SdmxStructureEnumType.HierarchicalCodelist:
                    AddHierarchicalCodelist((IHierarchicalCodelistSuperObject)maintainableObject);
                    break;

                case SdmxStructureEnumType.Dsd:
                    AddDataStructure((IDataStructureSuperObject)maintainableObject);
                    break;

                case SdmxStructureEnumType.Process:
                    AddProcess((IProcessSuperObject)maintainableObject);
                    break;

                case SdmxStructureEnumType.ProvisionAgreement:
                    AddProvision((IProvisionAgreementSuperObject)maintainableObject);
                    break;

                case SdmxStructureEnumType.Registration:
                    AddRegistration((IRegistrationSuperObject)maintainableObject);
                    break;

                default:
                    throw new SdmxNotImplementedException(
                        "SuperBeansImpl.addMaintainable of type : "
                        + maintainableObject.BuiltFrom.StructureType.StructureType);
            }
        }

        /// <summary>
        ///     Add a IProcessSuperObject to this container, overwrite if one already exists with the same URN
        /// </summary>
        /// <param name="processObject"> Process Object </param>
        public void AddProcess(IProcessSuperObject processObject)
        {
            if (processObject != null)
            {
                _processes.Remove(processObject);
                _processes.Add(processObject);
            }
        }

        /// <summary>
        ///     Add a IProvisionAgreementSuperObject to this container, overwrite if one already exists with the same URN
        /// </summary>
        /// <param name="provisionAgreementObject"> ProvisionAgreement Object </param>
        public void AddProvision(IProvisionAgreementSuperObject provisionAgreementObject)
        {
            if (provisionAgreementObject != null)
            {
                _provisionAgreement.Remove(provisionAgreementObject);
                _provisionAgreement.Add(provisionAgreementObject);
            }
        }

        /// <summary>
        ///     Add a IRegistrationSuperObject to this container, overwrite if one already exists with the same URN
        /// </summary>
        /// <param name="registrationObject">Registration Object </param>
        public void AddRegistration(IRegistrationSuperObject registrationObject)
        {
            if (registrationObject != null)
            {
                _registrations.Remove(registrationObject);
                _registrations.Add(registrationObject);
            }
        }

        /// <summary>
        ///     Merges the super
        /// </summary>
        /// <param name="superObjects"> objects Base </param>
        /// <exception cref="ArgumentNullException"><paramref name="superObjects"/> is <see langword="null" />.</exception>
        public void Merge(ISuperObjects superObjects)
        {
            if (superObjects == null)
            {
                throw new ArgumentNullException("superObjects");
            }

            foreach (IMaintainableSuperObject currentObjectBase in superObjects.AllMaintainables)
            {
                AddMaintainable(currentObjectBase);
            }
        }

        /// <summary>
        ///     Remove the given ICategorySchemeSuperObject from this container, do nothing if it is not in this container
        /// </summary>
        /// <param name="categorySchemeObject">CategoryScheme Object </param>
        public void RemoveCategoryScheme(ICategorySchemeSuperObject categorySchemeObject)
        {
            _categorySchemes.Remove(categorySchemeObject);
        }

        /// <summary>
        ///     Remove the given ICategorySchemeSuperObject from this container, do nothing if it is not in this container
        /// </summary>
        /// <param name="codelistObject">codelist Object </param>
        public void RemoveCodelist(ICodelistSuperObject codelistObject)
        {
            _codelists.Remove(codelistObject);
        }

        /// <summary>
        ///     Remove the given ICategorySchemeSuperObject from this container, do nothing if it is not in this container
        /// </summary>
        /// <param name="conceptSchemeObject">ConceptScheme Object </param>
        public void RemoveConceptScheme(IConceptSchemeSuperObject conceptSchemeObject)
        {
            _conceptSchemes.Remove(conceptSchemeObject);
        }

        /// <summary>
        ///     Remove the given IDataflowSuperObject from this container, do nothing if it is not in this container
        /// </summary>
        /// <param name="dataflowObject"> Dataflow Object </param>
        public void RemoveDataflow(IDataflowSuperObject dataflowObject)
        {
            _dataflows.Remove(dataflowObject);
        }

        /// <summary>
        ///     Remove the given IDataStructureSuperObject from this container, do nothing if it is not in this container
        /// </summary>
        /// <param name="dataStructureObject">DataStructure Object </param>
        public void RemoveDataStructure(IDataStructureSuperObject dataStructureObject)
        {
            _dataStructures.Remove(dataStructureObject);
        }

        /// <summary>
        ///     Remove the given IHierarchicalCodelistSuperObject from this container, do nothing if it is not in this container
        /// </summary>
        /// <param name="hierarchicalCodelistObject">HierarchicalCodelist Object </param>
        public void RemoveHierarchicalCodelist(IHierarchicalCodelistSuperObject hierarchicalCodelistObject)
        {
            _hcls.Remove(hierarchicalCodelistObject);
        }

        /// <summary>
        ///     Remove the given IProcessSuperObject from this container, do nothing if it is not in this container
        /// </summary>
        /// <param name="processObject">Process Object </param>
        public void RemoveProcess(IProcessSuperObject processObject)
        {
            _processes.Remove(processObject);
        }

        /// <summary>
        ///     Remove the given IProvisionAgreementSuperObject from this container, do nothing if it is not in this container
        /// </summary>
        /// <param name="provisionAgreementObject">ProvisionAgreement Object </param>
        public void RemoveProvision(IProvisionAgreementSuperObject provisionAgreementObject)
        {
            _provisionAgreement.Remove(provisionAgreementObject);
        }

        /// <summary>
        ///     Remove the given IRegistrationSuperObject from this container, do nothing if it is not in this container
        /// </summary>
        /// <param name="registrationObject">Registration Object </param>
        public void RemoveRegistration(IRegistrationSuperObject registrationObject)
        {
            _registrations.Remove(registrationObject);
        }
    }
}