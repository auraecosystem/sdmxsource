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

using System.Collections.Generic;

using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Model.Metadata;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.ConceptScheme;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Metadata;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata
{
    /// <summary>
    /// ReportedAttributeSuperObject
    /// </summary>
    public class ReportedAttributeSuperObject : SuperObject, IReportedAttributeSuperObject
    {
        #region Fields

        /// <summary>
        /// The reported attributes
        /// </summary>
        private readonly IList<IReportedAttributeSuperObject> _reportedAttributes = new List<IReportedAttributeSuperObject>();

        /// <summary>
        /// The built from
        /// </summary>
        private readonly IReportedAttributeObject _builtFrom;

        /// <summary>
        /// The concept
        /// </summary>
        private readonly IConceptObject _concept;

        /// <summary>
        /// The codelist
        /// </summary>
        private readonly ICodelistObject _codelist; 

        #endregion

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportedAttributeSuperObject"/> class.
        /// </summary>
        /// <param name="correspondingMA">The corresponding ma.</param>
        /// <param name="builtFrom">The built from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        public ReportedAttributeSuperObject(
            IMetadataAttributeObject correspondingMA,
            IReportedAttributeObject builtFrom,
            IIdentifiableRetrievalManager retrievalManager)
            : base(builtFrom)
        {
            this._builtFrom = builtFrom;
            _concept = retrievalManager.GetIdentifiableObject<IConceptObject>(correspondingMA.ConceptRef);
            if (correspondingMA.HasCodedRepresentation())
            {
                _codelist = retrievalManager.GetIdentifiableObject<ICodelistObject>(correspondingMA.Representation.Representation);
            }
            if (builtFrom.ReportedAttributes != null)
            {
                foreach (IReportedAttributeObject currentRA in builtFrom.ReportedAttributes)
                {
                    IMetadataAttributeObject maBean = GetMetadataAttributeForReportedAttribute(currentRA, correspondingMA.MetadataAttributes);
                    _reportedAttributes.Add(new ReportedAttributeSuperObject(maBean, currentRA, retrievalManager));
                }
            }
        }
        
        #endregion

        #region Public Properties

        /// <summary>
        /// Gets the built from.
        /// </summary>
        /// <value>
        /// The built from.
        /// </value>
        public new IReportedAttributeObject BuiltFrom
        {
            get { return _builtFrom; }
        }

        /// <summary>
        /// Gets the codelist.
        /// </summary>
        public ICodelistObject Codelist
        {
            get { return _codelist; }
        }

        /// <summary>
        /// Gets the concept.
        /// </summary>
        public IConceptObject Concept
        {
            get { return _concept; }
        }

        /// <summary>
        /// Gets a value indicating whether this is the coded representation.
        /// </summary>
        public bool HasCodedRepresentation
        {
            get { return this._codelist != null; }
        }

        /// <summary>
        /// Gets a value indicating whether the IReportedAttributeObject has a simple value, in which case getSimpleValue will return a not null value
        /// </summary>
        /// <value>
        /// The &lt; see cref= " bool " / &gt; .
        /// </value>
        public bool HasSimpleValue
        {
            get { return _builtFrom.HasSimpleValue(); }
        }

        /// <summary>
        /// Gets the id.
        /// </summary>
        public string Id
        {
            get { return _builtFrom.Id; }
        }

        /// <summary>
        /// Gets the metadata text.
        /// </summary>
        public IList<ITextTypeWrapper> MetadataText
        {
            get { return _builtFrom.MetadataText; }
        }

        /// <summary>
        /// Gets a value indicating whether the getMetadataText returns an empty list
        /// </summary>
        public bool Presentational
        {
            get { return _builtFrom.Presentational; }
        }

        public IList<IReportedAttributeSuperObject> ReportedAttributes
        {
            get { return new List<IReportedAttributeSuperObject>(_reportedAttributes); }
        }

        /// <summary>
        /// Gets a simple value for this attribute, returns null if there is no simple value
        /// </summary>
        public string SimpleValue
        {
            get { return _builtFrom.SimpleValue; }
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
                if (_concept != null)
                {
                    returnSet.Add(_concept.MaintainableParent);
                }
                if (_codelist != null)
                {
                    returnSet.Add(_codelist);
                }
                if (_reportedAttributes != null)
                {
                    foreach (IReportedAttributeSuperObject reportedAttribute in _reportedAttributes)
                    {
                        foreach (IMaintainableObject co in reportedAttribute.CompositeObjects)
                        {
                            returnSet.Add(co);
                        }
                    }
                }
                return returnSet;
            }
        }

        #endregion

        #region Public Methods and Operators

        /// <summary>
        /// Gets the metadata attribute for reported attribute.
        /// </summary>
        /// <param name="reportedAttribute">The reported attribute.</param>
        /// <param name="mAttributeBeans">The m attribute beans.</param>
        /// <returns></returns>
        /// <exception cref="SdmxReferenceException"></exception>
        private IMetadataAttributeObject GetMetadataAttributeForReportedAttribute(
                                            IReportedAttributeObject reportedAttribute,
                                            IList<IMetadataAttributeObject> mAttributeBeans)
        {
            foreach (IMetadataAttributeObject currentMAttribute in mAttributeBeans)
            {
                if (currentMAttribute.Id.Equals(reportedAttribute.Id))
                {
                    return currentMAttribute;
                }
            }
            IMaintainableObject maint = reportedAttribute.GetParent<IMaintainableObject>(false);

            IList<string> ids = new List<string>();
            ids.Add(reportedAttribute.Id);
            IStructureReference sRef = new StructureReferenceImpl(maint,
                    SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataAttribute),
                    ids);
            throw new SdmxReferenceException(maint, sRef);
        }
        
        #endregion

    }
}
