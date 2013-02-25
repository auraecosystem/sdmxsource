// --------------------------------------------------------------------------------------------------------------------
// <copyright file="CrossReferenceMutableRetrievalManager.cs" company="Eurostat">
//   Date Created : 2013-02-22
//   //   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
//   //   Licensed under the European Union Public License (EUPL) version 1.1. 
//   //   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// <summary>
//   The cross reference mutable retrieval manager.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Manager
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects;

    /// <summary>
    /// The cross reference mutable retrieval manager.
    /// </summary>
    ////// TODO for SRA-313
    public class CachingCrossReferenceRetrievalManager : ICrossReferenceMutableRetrievalManager
    {
        #region Fields

        /// <summary>
        /// The _maintainable mutable objects.
        /// </summary>
        private readonly ISet<IMaintainableMutableObject> _maintainableMutableObjects;

        private readonly ICrossReferenceMutableRetrievalManager _crossReference;

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CachingCrossReferenceRetrievalManager"/> class.
        /// </summary>
        /// <param name="maintainableMutableObjects">
        /// The maintainable mutable objects.
        /// </param>
        /// <param name="crossReference">
        /// The cross Reference.
        /// </param>
        public CachingCrossReferenceRetrievalManager(ISet<IMaintainableMutableObject> maintainableMutableObjects, ICrossReferenceMutableRetrievalManager crossReference)
        {
            if (crossReference == null)
            {
                throw new ArgumentNullException("crossReference");
            }

            this._maintainableMutableObjects = maintainableMutableObjects ?? new HashSet<IMaintainableMutableObject>();
            this._crossReference = crossReference;
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Returns a tree structure representing the <paramref name="maintainableObject"/> and all the structures that cross reference it, and the structures that reference them, and so on.
        /// </summary>
        /// <param name="maintainableObject">
        /// The maintainable object to build the tree for.
        /// </param>
        /// <returns>
        /// The <see cref="ICrossReferencingTree"/>.
        /// </returns>
        public ICrossReferencingTree GetCrossReferenceTree(IMaintainableMutableObject maintainableObject)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns a list of MaintainableObject that cross reference the structure(s) that match the reference parameter
        /// </summary>
        /// <param name="structureReference">
        /// - What Do I Reference?
        /// </param>
        /// <param name="structures">
        /// an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        /// The <see cref="IList{IMaintainableMutableObject}"/>.
        /// </returns>
        public IList<IMaintainableMutableObject> GetCrossReferencedStructures(IStructureReference structureReference, params SdmxStructureType[] structures)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns a list of MaintainableObject that are cross referenced by the given identifiable structure
        /// </summary>
        /// <param name="identifiable">
        /// the identifiable bean to retrieve the references for - What Do I Reference?
        /// </param>
        /// <param name="structures">
        /// an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        /// The <see cref="IList{IMaintainableMutableObject}"/>.
        /// </returns>
        public IList<IMaintainableMutableObject> GetCrossReferencedStructures(IIdentifiableMutableObject identifiable, params SdmxStructureType[] structures)
        {
            var structureReferences = new HashSet<IStructureReference>();
            switch (identifiable.StructureType.EnumType)
            {
                    case SdmxStructureEnumType.Dataflow:
                     // TODO categorisations
                    {
                        var dataflow = identifiable as IDataflowMutableObject;
                        if (dataflow != null)
                        {
                            structureReferences.Add(dataflow.DataStructureRef);
                        }
                    }

                    break;
                    case SdmxStructureEnumType.Categorisation:
                    {
                        var categorisation = identifiable as ICategorisationMutableObject;
                        if (categorisation != null)
                        {
                            structureReferences.Add(categorisation.CategoryReference); 
                            structureReferences.Add(categorisation.StructureReference);
                        }
                    }

                    break;
                    case SdmxStructureEnumType.CategoryScheme:
                    // TODO v2.0 DataflowRef
                    break;
                    case SdmxStructureEnumType.Category:
                    // TODO v2.0 DataflowRef
                    break;
                    case SdmxStructureEnumType.Component:
                    case SdmxStructureEnumType.Dimension:
                    case SdmxStructureEnumType.PrimaryMeasure:
                    case SdmxStructureEnumType.MeasureDimension:
                    case SdmxStructureEnumType.TimeDimension:
                    case SdmxStructureEnumType.CrossSectionalMeasure:
                    {
                        AddReferences(identifiable as IComponentMutableObject, structureReferences);
                    }

                    break;

                case SdmxStructureEnumType.Dsd:
                    {
                        var dsd = identifiable as IDataStructureMutableObject;
                        if (dsd != null)
                        {
                            AddReferences(dsd.Dimensions, structureReferences);

                            if (dsd.AttributeList != null)
                            {
                                AddReferences(dsd.AttributeList.Attributes, structureReferences);
                            }

                            AddReferences(dsd.PrimaryMeasure, structureReferences);

                            var crossDsd = dsd as ICrossSectionalDataStructureMutableObject;
                            if (crossDsd != null)
                            {
                                AddReferences(crossDsd.CrossSectionalMeasures, structureReferences);
                                structureReferences.UnionWith(crossDsd.MeasureDimensionCodelistMapping.Values);
                            }
                        }
                    }

                    break;

                    case SdmxStructureEnumType.HierarchicalCodelist:
                    // TODO SRA-313
                    break;

            }

            List<IMaintainableMutableObject> ret = new List<IMaintainableMutableObject>();
            foreach (var structureReference in structureReferences)
            {
                ret.AddRange(this.GetCrossReferencedStructures(structureReference, structures));
            }

            return ret;
        }

        private static void AddReferences<T>(IEnumerable<T> components, ICollection<IStructureReference> structureReferences) where T : IComponentMutableObject
        {
            foreach (var component in components)
            {
                AddReferences(component, structureReferences);
            }
        }
        private static void AddReferences(IComponentMutableObject component, ICollection<IStructureReference> structureReferences)
        {
            if (component != null)
            {
                structureReferences.Add(component.ConceptRef);
                if (component.Representation != null && component.Representation.Representation != null)
                {
                    structureReferences.Add(component.Representation.Representation);
                }
            }
        }

        /// <summary>
        /// Returns a list of MaintainableObject that cross reference the structure(s) that match the reference parameter
        /// </summary>
        /// <param name="structureReference">
        /// Who References Me?
        /// </param>
        /// <param name="structures">
        /// an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        /// The <see cref="IList{IMaintainableMutableObject}"/>.
        /// </returns>
        public IList<IMaintainableMutableObject> GetCrossReferencingStructures(IStructureReference structureReference, params SdmxStructureType[] structures)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns a list of MaintainableObject that cross reference the given identifiable structure
        /// </summary>
        /// <param name="identifiable">
        /// the identifiable bean to retrieve the references for - Who References Me?
        /// </param>
        /// <param name="structures">
        /// an optional parameter to further filter the list by structure type
        /// </param>
        /// <returns>
        /// The <see cref="IList{IMaintainableMutableObject}"/>.
        /// </returns>
        public IList<IMaintainableMutableObject> GetCrossReferencingStructures(IIdentifiableMutableObject identifiable, params SdmxStructureType[] structures)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}