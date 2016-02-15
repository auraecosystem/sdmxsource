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
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Metadata;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Metadata
{
    class MetadataReportSuperObject : SuperObject, IMetadataReportSuperObject
    {
        private static long serialVersionUID = 212629478840566281L;

        #region Fields

        /// <summary>
        /// The target
        /// </summary>
        private ITargetSuperObject target;

        /// <summary>
        /// The reported attributes
        /// </summary>
        private IList<IReportedAttributeSuperObject> reportedAttributes = new List<IReportedAttributeSuperObject>();

        /// <summary>
        /// The built from
        /// </summary>
        private IMetadataReport builtFrom;
        
        #endregion

        #region Constructors and destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataReportSuperObject"/> class.
        /// </summary>
        /// <param name="rs">The rs.</param>
        /// <param name="builtFrom">The built from.</param>
        /// <param name="retrievalManager">The retrieval manager.</param>
        public MetadataReportSuperObject(IReportStructure rs,
                IMetadataReport builtFrom,
                IIdentifiableRetrievalManager retrievalManager)
            : base(builtFrom)
        {
            this.builtFrom = builtFrom;
            target = new TargetSuperObject(builtFrom.Target, retrievalManager);
            foreach (IReportedAttributeObject currentRa in builtFrom.ReportedAttributes)
            {
                IMetadataAttributeObject maBean = GetMetadataAttributeForReportedAttribute(currentRa, rs.MetadataAttributes);
                reportedAttributes.Add(new ReportedAttributeSuperObject(maBean, currentRa, retrievalManager));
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
        public new IMetadataReport BuiltFrom
        {
            get { return builtFrom; }
        }

        /// <summary>
        /// Gets the id.
        /// </summary>
        public string Id
        {
            get { return builtFrom.Id; }
        }

        /// <summary>
        /// Gets the reported attributes.
        /// </summary>
        public IList<IReportedAttributeSuperObject> ReportedAttributes
        {
            get { return new List<IReportedAttributeSuperObject>(reportedAttributes); }
        }

        /// <summary>
        /// Gets the target.
        /// </summary>
        public ITargetSuperObject Target
        {
            get { return target; }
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
                if (target != null)
                {
                    foreach (IMaintainableObject co in target.CompositeObjects)
                    {
                        returnSet.Add(co);
                    }
                }
                if (reportedAttributes != null)
                {
                    foreach (IReportedAttributeSuperObject reportedAttributeSuperBean in reportedAttributes)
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
        
        #endregion

        #region Methods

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
            IStructureReference sRef = new StructureReferenceImpl
                (maint,
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MetadataAttribute),
                ids);
            throw new SdmxReferenceException(maint, sRef);
        }

        #endregion
    }
}
