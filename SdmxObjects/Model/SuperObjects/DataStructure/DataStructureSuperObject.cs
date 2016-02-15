/*******************************************************************************
 * Copyright (c) 2013 Metadata Technology Ltd.
 *  
 * All rights reserved. This program and the accompanying materials are made 
 * available under the terms of the GNU Lesser General Public License v 3.0 
 * which accompanies this distribution, and is available at
 * http://www.gnu.org/licenses/lgpl.html
 * 
 * This file is part of the SDMX Component Library.
 * 
 * The SDMX Component Library is free software: you can redistribute it and/or 
 * modify it under the terms of the GNU Lesser General Public License as
 * published by the Free Software Foundation, either version 3 of the License,
 * or (at your option) any later version.
 * 
 * The SDMX Component Library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of 
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU Lesser 
 * General Public License for more details.
 * 
 * You should have received a copy of the GNU Lesser General Public License 
 * along with The SDMX Component Library If not, see 
 * http://www.gnu.org/licenses/lgpl.
 * 
 * Contributors:
 * Metadata Technology - initial API and implementation
 ******************************************************************************/
using System;
using System.Collections.Generic;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.DataStructure
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base.MaintainableSuperBeanImpl" />
    /// <seealso cref="Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.DataStructure.IDataStructureSuperObject" />
    class DataStructureSuperObject : MaintainableSuperBeanImpl, IDataStructureSuperObject
    {
        #region Fields

        /// <summary>
        /// The serial version uid
        /// </summary>
        private static long serialVersionUID = 1L;

        /// <summary>
        /// The key family
        /// </summary>
        private IDataStructureObject keyFamily;

        /// <summary>
        /// The dimensions
        /// </summary>
        private IList<IDimensionSuperObject> dimensions;

        /// <summary>
        /// The attributes
        /// </summary>
        private IList<IAttributeSuperObject> attributes;

        /// <summary>
        /// The primary measure
        /// </summary>
        private IPrimaryMeasureSuperObject primaryMeasure;

        /// <summary>
        /// The groups
        /// </summary>
        private IList<IGroupSuperObject> groups = new List<IGroupSuperObject>();

        /// <summary>
        /// The concept dimension map
        /// </summary>
        private IDictionary<string, IDimensionSuperObject> conceptDimensionMap;

        /// <summary>
        /// The concept component map
        /// </summary>
        private IDictionary<string, IComponentSuperObject> conceptComponentMap = new Dictionary<string, IComponentSuperObject>();

        /// <summary>
        /// The concept codelist map
        /// </summary>
        private IDictionary<String, ICodelistSuperObject> conceptCodelistMap = new Dictionary<string, ICodelistSuperObject>();

        /// <summary>
        /// The referenced codelists
        /// </summary>
        private ISet<ICodelistSuperObject> referencedCodelists = new HashSet<ICodelistSuperObject>(); 

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DataStructureSuperObject"/> class.
        /// </summary>
        /// <param name="dataStructure">The data structure.</param>
        /// <param name="dimensions">The dimensions.</param>
        /// <param name="attributes">The attributes.</param>
        /// <param name="primaryMeasure">The primary measure.</param>
        public DataStructureSuperObject(IDataStructureObject dataStructure,
            List<IDimensionSuperObject> dimensions,
            List<IAttributeSuperObject> attributes,
            IPrimaryMeasureSuperObject primaryMeasure)
            : base(dataStructure)
        {
            keyFamily = dataStructure;
            this.dimensions = dimensions;
            this.attributes = attributes;
            this.primaryMeasure = primaryMeasure;

            // Create Mapping of Concept Id To Dimension that refers to that concept
            conceptDimensionMap = new Dictionary<string, IDimensionSuperObject>();

            foreach (IDimensionSuperObject currentDimension in dimensions)
            {
                conceptDimensionMap.Add(currentDimension.Id, currentDimension);
                conceptComponentMap.Add(currentDimension.Id,currentDimension);
                if (currentDimension.GetCodelist(true) != null)
                {
                    conceptCodelistMap.Add(currentDimension.Id,currentDimension.GetCodelist(true));
                    referencedCodelists.Add(currentDimension.GetCodelist(true));
                }
            }

            if (attributes != null)
            {
                foreach (IAttributeSuperObject currentBean in attributes)
                {
                    conceptComponentMap.Add(currentBean.Id, currentBean);
                    if (currentBean.GetCodelist(true) != null)
                    {
                        conceptCodelistMap.Add(currentBean.Id, currentBean.GetCodelist(true));
                        referencedCodelists.Add(currentBean.GetCodelist(true));
                    }
                }
            }

            if (primaryMeasure != null)
            {
                conceptComponentMap.Add(primaryMeasure.Id, primaryMeasure);
                if (primaryMeasure.GetCodelist(true) != null)
                {
                    conceptCodelistMap.Add(primaryMeasure.Id, primaryMeasure.GetCodelist(true));
                    referencedCodelists.Add(primaryMeasure.GetCodelist(true));
                }
            }

            foreach (IGroup currentGroup in dataStructure.Groups)
            {
                groups.Add(new GroupSuperObject(currentGroup, this));
            }
        } 

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets a list of all the attributes in this DataStructure.
        /// If there are no attributes then an empty list will be returned.
        /// </summary>
        /// <value>
        /// list of attributes
        /// </value>
        public IList<IAttributeSuperObject> Attributes
        {
            get { return new List<IAttributeSuperObject>(attributes); }
        }

        /// <summary>
        /// Gets a set of all the components used within this DataStructure.
        /// </summary>
        public ISet<IComponentSuperObject> Components
        {
            get { return new HashSet<IComponentSuperObject>(conceptComponentMap.Values); }
        }

        /// <summary>
        /// Gets the i data structure object.
        /// </summary>
        public IDataStructureObject DataStructureObject
        {
            get { return keyFamily; }
        }

        /// <summary>
        /// Gets a subset of the key family attributes.
        /// Gets the attributes with Attachment Level of DataSet.
        /// If no such attributes exist then an empty list will be returned.
        /// </summary>
        /// <value>
        /// list of attributes
        /// </value>
        public IList<IAttributeSuperObject> DatasetAttributes
        {
            get { return GetAttribute(AttributeAttachmentLevel.DataSet); }
        }

        /// <summary>
        /// Gets a list of all the dimensions in the DataStructure.
        /// This does not include the primary measure dimension.
        /// If there are no dimensions then an empty list will be returned.
        /// </summary>
        /// <value>
        /// List of dimensions
        /// </value>
        public IList<IDimensionSuperObject> Dimensions
        {
            get { return new List<IDimensionSuperObject>(dimensions); }
        }

        /// <summary>
        /// Gets a set of all the attributes attached to any group in the DataStructure.
        /// If no such attributes exist then an empty list will be returned.
        /// </summary>
        /// <value>
        /// list of attributes
        /// </value>
        public ISet<IAttributeSuperObject> GroupAttributes
        {
            get
            {
                IList<IAttributeSuperObject> allGroupAttributes = GetAttribute(AttributeAttachmentLevel.Group);
                return new HashSet<IAttributeSuperObject>(allGroupAttributes);
            }
        }

        /// <summary>
        /// Gets all the groups in the DataStructure.
        /// If there are no groups an empty list will be returned.
        /// </summary>
        /// <value>
        /// List of groups
        /// </value>
        public IList<IGroupSuperObject> Groups
        {
            get { return new List<IGroupSuperObject>(groups); }
        }

        /// <summary>
        /// Gets a subset of the DataStructure attributes.
        /// Gets the attributes with Attachment Level of Observation.
        /// If no such attributes exist then an empty list will be returned.
        /// </summary>
        /// <value>
        /// list of attributes
        /// </value>
        public IList<IAttributeSuperObject> ObservationAttributes
        {
            get { return GetAttribute(AttributeAttachmentLevel.Observation); }
        }

        /// <summary>
        /// Gets the primary measure for this DataStructure.
        /// If there is no primary measure then null will be returned.
        /// </summary>
        /// <value>
        /// list of IPrimaryMeasureSuperObject
        /// </value>
        public IPrimaryMeasureSuperObject PrimaryMeasure
        {
            get { return primaryMeasure; }
        }

        /// <summary>
        /// Gets a set of all the codelists referenced within this DataStructure.
        /// </summary>
        public ISet<ICodelistSuperObject> ReferencedCodelists
        {
            get { return new HashSet<ICodelistSuperObject>(referencedCodelists); }
        }

        /// <summary>
        /// Gets a set of all the concepts referenced within this DataStructure.
        /// </summary>
        public ISet<IConceptSuperObject> ReferencedConcepts
        {
            get
            {
                ISet<IConceptSuperObject> returnConcepts = new HashSet<IConceptSuperObject>();
                foreach (IComponentSuperObject currentComponent in conceptComponentMap.Values)
                {
                    returnConcepts.Add(currentComponent.Concept);
                }
                return returnConcepts;
            }
        }

        /// <summary>
        /// Gets a subset of the DataStructure attributes.
        /// Gets the attributes with Attachment Level of Series.
        /// </summary>
        /// <value>
        /// list of attributes
        /// </value>
        public IList<IAttributeSuperObject> SeriesAttributes
        {
            get { return GetAttribute(AttributeAttachmentLevel.DimensionGroup); }
        }

        /// <summary>
        /// Gets the time dimension from this DataStructure.
        /// </summary>
        /// <value>
        /// The time dimension @object
        /// </value>
        public IDimensionSuperObject TimeDimension
        {
            get
            {
                foreach (IDimensionSuperObject currentDimension in dimensions)
                {
                    if (currentDimension.TimeDimension)
                    {
                        return currentDimension;
                    }
                }
                return null;
            }
        }

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public new IDataStructureObject BuiltFrom
        {
            get { return keyFamily; }
        }

        /// <summary>
        /// Gets the composite objects.
        /// </summary>
        /// <value>
        /// The composite objects.
        /// </value>
        public new ISet<IMaintainableObject> CompositeObjects
        {
            get
            {
                ISet<IMaintainableObject> returnSet = base.CompositeObjects;
                returnSet.Add(keyFamily);

                foreach (IDimensionSuperObject dim in dimensions)
                {
                    foreach (IMaintainableObject dimOb in dim.CompositeObjects)
                    {
                        returnSet.Add(dimOb);
                    }
                }

                foreach (IAttributeSuperObject attr in attributes)
                {
                    foreach (IMaintainableObject attrOb in attr.CompositeObjects)
                    {
                        returnSet.Add(attrOb);
                    }
                }

                foreach (IGroupSuperObject grp in groups)
                {
                    foreach (IMaintainableObject grpOb in grp.CompositeObjects)
                    {
                        returnSet.Add(grpOb);
                    }
                }

                foreach (IMaintainableObject pmOb in primaryMeasure.CompositeObjects)
                {
                    returnSet.Add(pmOb);
                }

                return returnSet;
            }
        } 

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets a list of group identifiers, to which a group level attribute attaches.
        /// </summary>
        /// <param name="id">id of the attribute</param>
        /// <returns>
        /// list of group identifiers
        /// </returns>
        public string GetAttributeAttachmentGroup(string id)
        {
            foreach (IAttributeSuperObject a in attributes)
            {
                if (a.Id.Equals(id))
                {
                    return a.AttachmentGroup;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets a referenced codelist from a component with the given id.
        /// If there are no components in the key family that have reference to the given concept
        /// id or if the referenced component is uncoded then null will be returned.
        /// </summary>
        /// <param name="componentId">the id by which to refer to the codelist.</param>
        /// <returns>
        /// the codelist referred to by the component id.
        /// </returns>
        public ICodelistSuperObject GetCodelistByComponentId(string componentId)
        {
            return conceptCodelistMap[componentId];
        }

        /// <summary>
        /// Gets a component from an id.
        /// If no such concept exists, null will be returned.
        /// </summary>
        /// <param name="componentId">the id by which to refer to the component.</param>
        /// <returns>
        /// the component which references the specified id.
        /// </returns>
        public IComponentSuperObject GetComponentById(string componentId)
        {
            return conceptComponentMap[componentId];
        }

        /// <summary>
        /// Gets a dimension, that is referenced by the specified id.
        /// If no such dimension exists for this DataStructure then null will be returned.
        /// </summary>
        /// <param name="dimensionId">the id that the dimension has reference to</param>
        /// <returns>
        /// the dimension which references the specified id.
        /// </returns>
        public IDimensionSuperObject GetDimensionById(string dimensionId)
        {
            return conceptDimensionMap[dimensionId];
        }

        /// <summary>
        /// The get dimensions.
        /// </summary>
        /// <param name="include">The include.</param>
        /// <returns>
        /// The <see cref="IList{T}" /> .
        /// </returns>
        public IList<IDimensionSuperObject> GetDimensions(params SdmxStructureType[] include)
        {
            if (dimensions != null)
            {
                IList<IDimensionSuperObject> returnList = new List<IDimensionSuperObject>();
                foreach (IDimensionSuperObject dim in dimensions)
                {
                    if (include != null && include.Length > 0)
                    {
                        foreach (SdmxStructureType currentType in include)
                        {
                            if (currentType == dim.BuiltFrom.StructureType)
                            {
                                returnList.Add(dim);
                            }
                        }
                    }
                    else
                    {
                        returnList.Add(dim);
                    }
                }
                return returnList;
            }
            return new List<IDimensionSuperObject>();
        }

        /// <summary>
        /// Gets the group with the given id.
        /// <p />
        /// If no groups exist or no groups have the id, then null will be returned.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>
        /// The group.
        /// </returns>
        public IGroupSuperObject GetGroup(string id)
        {
            if (groups != null)
            {
                foreach (IGroupSuperObject currentBean in groups)
                {
                    if (currentBean.Id.Equals(id))
                    {
                        return currentBean;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Gets a subset of the DataStructure attributes.
        /// Gets the attributes with Attachment Level of Group, where the group id is the id given.
        /// If no such attributes exist then an empty list will be returned.
        /// </summary>
        /// <param name="groupId">The group id of the group to return the attributes for</param>
        /// <param name="includeDimensionGroups">If true, this will include attributes which are attached to a dimension group, which group the same dimensions as the
        /// group with the given id</param>
        /// <returns>
        /// list of attributes
        /// </returns>
        public IList<IAttributeSuperObject> GetGroupAttributes(string groupId, bool includeDimensionGroups)
        {
            IList<IAttributeSuperObject> returnList = new List<IAttributeSuperObject>();
            foreach (IAttributeObject attr in BuiltFrom.GetGroupAttributes(groupId, includeDimensionGroups))
            {
                returnList.Add((IAttributeSuperObject)GetComponentById(attr.Id));
            }
            return returnList;
        }

        /// <summary>
        /// Gets the group identifier that matches the dimensions set supplied .
        /// </summary>
        /// <param name="dimensions">a set containing the complete collection of dimensions to be matched with a group</param>
        /// <returns>
        /// the identification of the group which has the same dimensions as the supplied set
        /// </returns>
        public string GetGroupId(ISet<string> dimensions)
        {
            foreach (IGroupSuperObject g in groups)
            {
                ISet<string> grpDims = new HashSet<string>();
                foreach (IDimensionSuperObject d in g.Dimensions)
                {
                    grpDims.Add(d.Id);
                }
                if (grpDims.Equals(dimensions))
                {
                    return g.Id;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the attribute.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns></returns>
        private IList<IAttributeSuperObject> GetAttribute(AttributeAttachmentLevel type)
        {
            IList<IAttributeSuperObject> returnList = new List<IAttributeSuperObject>();
            foreach (IAttributeSuperObject currentAttribute in attributes)
            {
                if (currentAttribute.AttachmentLevel.Equals(type))
                {
                    returnList.Add(currentAttribute);
                }
            }
            return returnList;
        }

        #endregion
    }
}
