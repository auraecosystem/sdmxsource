// -----------------------------------------------------------------------
// <copyright file="ReportedAttributeSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata
{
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

    /// <summary>
    ///     ReportedAttributeSuperObject class
    /// </summary>
    public class ReportedAttributeSuperObject : SuperObject, IReportedAttributeSuperObject
    {
        /// <summary>
        ///     The built from
        /// </summary>
        private readonly IReportedAttributeObject _builtFrom;

        /// <summary>
        ///     The codelist
        /// </summary>
        private readonly ICodelistObject _codelist;

        /// <summary>
        ///     The concept
        /// </summary>
        private readonly IConceptObject _concept;

        /// <summary>
        ///     The reported attributes
        /// </summary>
        private readonly IList<IReportedAttributeSuperObject> _reportedAttributes =
            new List<IReportedAttributeSuperObject>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="ReportedAttributeSuperObject" /> class.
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
                _codelist =
                    retrievalManager.GetIdentifiableObject<ICodelistObject>(
                        correspondingMA.Representation.Representation);
            }

            if (builtFrom.ReportedAttributes != null)
            {
                foreach (IReportedAttributeObject currentRA in builtFrom.ReportedAttributes)
                {
                    IMetadataAttributeObject mabean = GetMetadataAttributeForReportedAttribute(
                        currentRA, 
                        correspondingMA.MetadataAttributes);
                    _reportedAttributes.Add(new ReportedAttributeSuperObject(mabean, currentRA, retrievalManager));
                }
            }
        }

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        /// <value>
        ///     The built from.
        /// </value>
        public new IReportedAttributeObject BuiltFrom
        {
            get
            {
                return _builtFrom;
            }
        }

        /// <summary>
        ///     Gets the codelist.
        /// </summary>
        public ICodelistObject Codelist
        {
            get
            {
                return _codelist;
            }
        }

        /// <summary>
        ///     Gets the composite objects.
        /// </summary>
        /// <value>
        ///     The composite objects.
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

        /// <summary>
        ///     Gets the concept.
        /// </summary>
        public IConceptObject Concept
        {
            get
            {
                return _concept;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether this is the coded representation.
        /// </summary>
        public bool HasCodedRepresentation
        {
            get
            {
                return this._codelist != null;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the IReportedAttributeObject has a simple value, in which case getSimpleValue will
        ///     return a not null value
        /// </summary>
        /// <value>
        ///     The &lt; see cref= " bool " / &gt; .
        /// </value>
        public bool HasSimpleValue
        {
            get
            {
                return _builtFrom.HasSimpleValue();
            }
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public string Id
        {
            get
            {
                return _builtFrom.Id;
            }
        }

        /// <summary>
        ///     Gets the metadata text.
        /// </summary>
        public IList<ITextTypeWrapper> MetadataText
        {
            get
            {
                return _builtFrom.MetadataText;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether the getMetadataText returns an empty list
        /// </summary>
        public bool Presentational
        {
            get
            {
                return _builtFrom.Presentational;
            }
        }

        /// <summary>
        /// Gets the reported attributes.
        /// </summary>
        public IList<IReportedAttributeSuperObject> ReportedAttributes
        {
            get
            {
                return new List<IReportedAttributeSuperObject>(_reportedAttributes);
            }
        }

        /// <summary>
        ///     Gets a simple value for this attribute, returns null if there is no simple value
        /// </summary>
        public string SimpleValue
        {
            get
            {
                return _builtFrom.SimpleValue;
            }
        }

        /// <summary>
        ///     Gets the metadata attribute for reported attribute.
        /// </summary>
        /// <param name="reportedAttribute">The reported attribute.</param>
        /// <param name="attributeBeans">The m attribute beans.</param>
        /// <returns>The attribute object</returns>
        /// <exception cref="SdmxReferenceException">SDMX Reference exception</exception>
        private IMetadataAttributeObject GetMetadataAttributeForReportedAttribute(
            IReportedAttributeObject reportedAttribute, 
            IList<IMetadataAttributeObject> attributeBeans)
        {
            foreach (IMetadataAttributeObject currentMAttribute in attributeBeans)
            {
                if (currentMAttribute.Id.Equals(reportedAttribute.Id))
                {
                    return currentMAttribute;
                }
            }

            IMaintainableObject maint = reportedAttribute.GetParent<IMaintainableObject>(false);

            IList<string> ids = new List<string>();
            ids.Add(reportedAttribute.Id);
            IStructureReference sref = new StructureReferenceImpl(
                maint, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataAttribute), 
                ids);
            throw new SdmxReferenceException(maint, sref);
        }
    }
}