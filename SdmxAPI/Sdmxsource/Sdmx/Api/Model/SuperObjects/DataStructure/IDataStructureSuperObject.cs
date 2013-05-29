// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IDataStructureSuperObject.cs" company="EUROSTAT">
// Copyright (c) 2012 Metadata Technology Ltd.
// All rights reserved. This program and the accompanying materials
// are made available under the terms of the GNU Public License v3.0
// which accompanies this distribution, and is available at
// http://www.gnu.org/licenses/gpl.html
// 
// This file is part of the SDMX Component Library.
// 
// The SDMX Component Library is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// The SDMX Component Library is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with The SDMX Component Library If not, see <http://www.gnu.org/licenses/>.
// 
// Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// <summary>
//   A DataStructure identifies the dimensionality of a dataset in terms of the codelists and concepts used.  It also specifies the 
//   attributes, measures and groups that can be used in the dataset.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure
{
    #region Using directives

    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;

    #endregion

    /// <summary>
    /// A DataStructure identifies the dimensionality of a dataset in terms of the codelists and concepts used.  It also specifies the 
    /// attributes, measures and groups that can be used in the dataset.
    /// </summary>
    public interface IDataStructureSuperObject : IMaintainableSuperObject
    {
        #region Public Properties

        /// <summary>
        /// Returns a list of all the attributes in this DataStructure.
        /// If there are no attributes then an empty list will be returned.
        /// </summary>
        IList<IAttributeSuperObject> Attributes { get; }

        /// <summary>
        /// Return the data structure object
        /// </summary>
	    new IDataStructureObject BuiltFrom { get; }
	
	    /// <summary>
	    /// Returns a set of all the components used within this DataStructure.
	    /// </summary>
	    ISet<IComponentSuperObject> Components { get; }

        /// <summary>
        /// Returns a subset of the key family attributes.
        /// Returns the attributes with Attachment Level of DataSet.
        /// If no such attributes exist then an empty list will be returned.
        /// </summary>
        IList<IAttributeSuperObject> DatasetAttributes { get; }

        /// <summary>
        /// Returns a list of all the dimensions in the DataStructure.
        /// This does not include the primary measure dimension.
        /// If there are no dimensions then an empty list will be returned.
        /// </summary>
        IList<IDimensionSuperObject> Dimensions { get; }

        /// <summary>
        /// Returns a set of all the attributes attached to any group in the DataStructure.
        /// If no such attributes exist then an empty list will be returned.
        /// </summary>
        ISet<IAttributeSuperObject> GroupAttributes { get; }

        /// <summary>
        /// Returns all the groups in the DataStructure.
        /// If there are no groups an empty list will be returned.
        /// </summary>
        IList<IGroupSuperObject> Groups { get; }

        /// <summary>
        /// Returns a subset of the DataStructure attributes.
        /// Returns the attributes with Attachment Level of Observation.
        /// If no such attributes exist then an empty list will be returned.
        /// </summary>
        IList<IAttributeSuperObject> ObservationAttributes { get; }

        /// <summary>
        /// Returns the primary measure for this DataStructure.
        /// If there is no primary measure then null will be returned.
        /// </summary>
        IPrimaryMeasureSuperObject PrimaryMeasure { get; }

        /// <summary>
        /// Returns a set of all the codelists referenced within this DataStructure.
        /// </summary>
        ISet<ICodelistSuperObject> ReferencedCodelists { get; }

	    /// <summary>
	    /// Returns a set of all the concepts referenced within this DataStructure.
	    /// </summary>
	    ISet<IConceptSuperObject> ReferencedConcepts { get; }

        /// <summary>
        /// Returns a subset of the DataStructure attributes.
        /// Returns the attributes with Attachment Level of Series.
        /// </summary>
        IList<IAttributeSuperObject> SeriesAttributes { get; }

        /// <summary>
        /// Returns the time dimension from this DataStructure.
        /// </summary>
	    IDimensionSuperObject TimeDimension { get; }
	
        #endregion


        #region Public Methods and Operators

        /// <summary>
        /// Returns the attribute attachment group for the specified attribute
        /// a list of group identifiers, to which a group level attribute attaches.
        /// </summary>
        /// <param name="id">
        /// Id of the attribute
        /// </param>
        /// <returns>
        /// The attachment group
        /// </returns>
        string GetAttributeAttachmentGroup(string id);

        /// <summary>
        /// Returns a referenced codelist from a component with the given id.
        /// If there are no components in the key family that have reference to the given concept
        /// id or if the referenced component is uncoded then null will be returned.
        /// </summary>
        /// <param name="componentId">
        /// The id by which to refer to the codelist.
        /// </param>
        /// <returns>
        /// The codelist referred to by the component id.
        /// </returns>
        ICodelistSuperObject GetCodelistByComponentId(string componentId);

        /// <summary>
        /// Returns a component from an id.
        /// If no such concept exists, null will be returned.
        /// </summary>
        /// <param name="componentId">
        /// The id by which to refer to the component.
        /// </param>
        /// <returns>
        /// The component which references the specified id.
        /// </returns>
        IComponentSuperObject GetComponentById(string componentId);

        /// <summary>
        /// Returns a dimension, that is referenced by the specified id.
        /// If no such dimension exists for this DataStructure then null will be returned.
        /// </summary>
        /// <param name="dimensionId">
        /// The id that the dimension has reference to
        /// </param>
        /// <returns>
        /// The dimension which references the specified id.
        /// </returns>
	    IDimensionSuperObject GetDimensionById(string dimensionId);

        /// <summary>
        /// Returns the list of dimensions that belong to this DataStructure.
        /// </summary>
        /// <param name="include">
        /// Optional parameter of dimension types to include, types not specified will be excluded - the list must be from one of the following:
        /// <ul>
        ///   <li>DIMENSION - referring to a normal dimension, not measure or time</li>
        ///   <li>MEASURE_DIMENSION</li>
        ///   <li>TIME_DIMENSION</li>
        /// </ul>
        /// </param>
        /// <returns>
        /// The dimensions
        /// </returns>
        IList<IDimensionSuperObject> GetDimensions(params SdmxStructureType[] include);

        /// <summary>
        /// Returns the group with the given id.
        /// <p/>
        /// If no groups exist or no groups have the id, then null will be returned.
        /// </summary>
        /// <param name="id">
        /// The id
        /// </param>
        /// <returns>
        /// The group
        /// </returns>
        IGroupSuperObject GetGroup(string id);

        /// <summary>
        /// Returns a subset of the DataStructure attributes.
        /// Returns the attributes with Attachment Level of Group, where the group id is the id given.
        /// If no such attributes exist then an empty list will be returned.
        /// </summary>
        /// <param name="groupId">
        /// The group id of the group to return the attributes for
        /// </param>
        /// <param name="includeDimensionGroups">
        /// If true, this will include attributes which are attached to a dimension group, which group the same dimensions as the 
        /// group with the given id
        /// </param>
        /// <returns>
        /// The subset of the DataStructure attributes
        /// </returns>
        IList<IAttributeSuperObject> GetGroupAttributes(string groupId, bool includeDimensionGroups);

        /// <summary>
        /// Returns the group identifier that matches the dimensions set supplied .
        /// </summary>
        /// <param name="dimensions">
        /// A set containing the complete collection of dimensions to be matched with a group
        /// </param>
        /// <returns>
        /// The identification of the group which has the same dimensions as the supplied set
        /// </returns>
        string GetGroupId(ISet<string> dimensions);

        #endregion
    }
}
