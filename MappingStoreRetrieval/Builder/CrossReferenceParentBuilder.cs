// -----------------------------------------------------------------------
// <copyright file="CrossReferenceParentBuilder.cs" company="Eurostat">
//   Date Created : 2013-02-25
//   Copyright (c) 2013 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace Estat.Sri.MappingStoreRetrieval.Builder
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    internal class CrossReferenceParentBuilder : ICrossReferenceSetBuilder
    {
        /// <summary>
        /// Builds an <see cref="ISet{IStructureReference}"/> from the specified <paramref name="identifiable"/>
        /// </summary>
        /// <param name="identifiable">
        /// An Object to build the output object from
        /// </param>
        /// <returns>
        /// The <see cref="ISet{IStructureReference}"/> from the specified <paramref name="identifiable"/>
        /// </returns>
        public ISet<IStructureReference> Build(IIdentifiableMutableObject identifiable)
        {
            var structureReferences = new HashSet<IStructureReference>();
            switch (identifiable.StructureType.EnumType)
            {
                case SdmxStructureEnumType.Dataflow:
                    {
                        // TODO categorisations
                        AddReferences(identifiable as IDataflowMutableObject, structureReferences);
                    }

                    break;
                case SdmxStructureEnumType.Categorisation:
                    {
                        AddReferences(identifiable as ICategorisationMutableObject, structureReferences);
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
                        AddReferences(identifiable as IDataStructureMutableObject, structureReferences);
                    }

                    break;

                case SdmxStructureEnumType.HierarchicalCodelist:
                    {
                        AddReferences(identifiable as IHierarchicalCodelistMutableObject, structureReferences);
                    }

                    break;
            }

            return structureReferences;
        }
    }
}