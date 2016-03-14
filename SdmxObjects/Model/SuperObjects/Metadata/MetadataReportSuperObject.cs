// -----------------------------------------------------------------------
// <copyright file="MetadataReportSuperObject.cs" company="EUROSTAT">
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
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Metadata; 
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     MetadataReportSuperObject class
    /// </summary>
    public class MetadataReportSuperObject : SuperObject, IMetadataReportSuperObject
    {
        /// <summary>
        ///     The built from
        /// </summary>
        private readonly IMetadataReport _builtFrom;

        /// <summary>
        ///     The reported attributes
        /// </summary>
        private readonly IList<IReportedAttributeSuperObject> _reportedAttributes =
            new List<IReportedAttributeSuperObject>();

        /// <summary>
        ///     The target
        /// </summary>
        private readonly ITargetSuperObject _target;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataReportSuperObject" /> class.
        /// </summary>
        /// <param name="rs">The rs.</param>
        /// <param name="builtFrom">The built from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        public MetadataReportSuperObject(
            IReportStructure rs, 
            IMetadataReport builtFrom, 
            IIdentifiableRetrievalManager retrievalManager)
            : base(builtFrom)
        {
            this._builtFrom = builtFrom;
            _target = new TargetSuperObject(builtFrom.Target, retrievalManager);
            foreach (IReportedAttributeObject currentRa in builtFrom.ReportedAttributes)
            {
                IMetadataAttributeObject mabean = GetMetadataAttributeForReportedAttribute(
                    currentRa, 
                    rs.MetadataAttributes);
                _reportedAttributes.Add(new ReportedAttributeSuperObject(mabean, currentRa, retrievalManager));
            }
        }

        /// <summary>
        ///     Gets the built from.
        /// </summary>
        /// <value>
        ///     The built from.
        /// </value>
        public new IMetadataReport BuiltFrom
        {
            get
            {
                return _builtFrom;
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
                if (_target != null)
                {
                    foreach (IMaintainableObject co in _target.CompositeObjects)
                    {
                        returnSet.Add(co);
                    }
                }

                if (_reportedAttributes != null)
                {
                    foreach (IReportedAttributeSuperObject reportedAttributeSuperBean in _reportedAttributes)
                    {
                        foreach (IMaintainableObject co in reportedAttributeSuperBean.CompositeObjects)
                        {
                            returnSet.Add(co);
                        }
                    }
                }

                return returnSet;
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
        ///     Gets the reported attributes.
        /// </summary>
        public IList<IReportedAttributeSuperObject> ReportedAttributes
        {
            get
            {
                return new List<IReportedAttributeSuperObject>(_reportedAttributes);
            }
        }

        /// <summary>
        ///     Gets the target.
        /// </summary>
        public ITargetSuperObject Target
        {
            get
            {
                return _target;
            }
        }

        /// <summary>
        ///     Gets the metadata attribute for reported attribute.
        /// </summary>
        /// <param name="reportedAttribute">The reported attribute.</param>
        /// <param name="attributeBeans">The m attribute beans.</param>
        /// <returns>The metadata attribute object</returns>
        /// <exception cref="SdmxReferenceException">SDMX reference exception</exception>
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