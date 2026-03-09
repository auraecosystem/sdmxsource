// -----------------------------------------------------------------------
// <copyright file="MetadataProvisionAgreementCore.cs" company="EUROSTAT">
//   DateTime Created : 2023-04-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
using System;
using System.Collections.Generic;
using System.Linq;
using log4net;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Diff;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.MetadataStructure
{
    /// <summary>
    /// MetadataProvisionAgreementCore
    /// </summary>
    public class MetadataProvisionAgreementCore : MaintainableObjectCore<IMetadataProvisionAgreement, IMetadataProvisionAgreementMutable>, IMetadataProvisionAgreement
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(MetadataProvisionAgreementCore));
        private static readonly long serialVersionUID = 184L;
        private CrossReferenceImpl metadataflowRef;
        private CrossReferenceImpl metaDataProviderRef;
        private List<IStructureReference> targets = new List<IStructureReference>();

        /// <summary>
        /// MetadataProvisionAgreementCore
        /// </summary>
        /// <param name="bean"></param>
        /// <exception cref="SdmxSemmanticException"></exception>
        public MetadataProvisionAgreementCore(IMetadataProvisionAgreementMutable bean) : base(bean)
        {
            _log.Debug("Building MetadataProvisionAgreementBean from Mutable Bean");
            try
            {
                if (bean.MetadataflowRef != null)
                {
                    metadataflowRef = new CrossReferenceImpl(this, bean.MetadataflowRef);
                }
                if (bean.MetadataProviderRef != null)
                {
                    metaDataProviderRef = new CrossReferenceImpl(this, bean.MetadataProviderRef);
                }
                if (bean.Targets != null)
                {
                    targets = bean.Targets.Select(target => target.CreateCopy()).ToList();
                }
            }
            catch (Exception th)
            {
                throw new SdmxSemmanticException(th, ExceptionCode.ObjectStructureConstructionError, this);
            }

            try
            {
                Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }

            if (_log.IsDebugEnabled)
            {
                _log.DebugFormat("ProvisionAgreementBean Built {0}", Urn);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="bean"></param>
        /// <param name="includeFinalProperties"></param>
        /// <param name="diff"></param>
        /// <returns></returns>
        public override bool DeepEquals(ISdmxObject bean, bool includeFinalProperties, IDiffReport diff)
        {
            if (bean == null)
            {
                return false;
            }

            if (bean.StructureType == StructureType)
            {
                var that = (IMetadataProvisionAgreement)bean;
                bool returnVal = true;
                if (!base.Equivalent(metadataflowRef, that.MetadataflowRef, diff))
                {
                    returnVal = false;
                }
                if (!base.Equivalent(metaDataProviderRef, that.MetadataProviderRef, diff))
                {
                    returnVal = false;
                }
                if (!EquivalentCollection(this, targets, that.Targets, "Target", diff))
                {
                    returnVal = false;
                }
                return base.DeepEqualsInternal(that, includeFinalProperties, diff) && returnVal;
            }
            return false;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <exception cref="SdmxSemmanticException"></exception>
        private void Validate()
        {
            if (!IsExternalReference.IsTrue)
            {
                if (metaDataProviderRef == null)
                {
                    throw new SdmxSemmanticException("The Metadata Provision Agreement is missing a reference to a metadata provider.");
                }
                if (!metaDataProviderRef.MaintainableReference.Version.Equals(MetaDataProviderScheme.FixedVersion))
                {
                    throw new SdmxSemmanticException("Version 2.0 Data Provider Scheme is no longer supported.  Data Provider Scheme has a fixed version of 1.0 in SDMX 2.1");
                }
                if (metadataflowRef == null)
                {
                    throw new SdmxSemmanticException("The Metadata Provision Agreement is missing a reference to a Metadataflow");
                }
                if (metaDataProviderRef.TargetReference != SdmxStructureEnumType.MetadataProvider)
                {
                    throw new SdmxSemmanticException("Illegal reference to '" + metaDataProviderRef.TargetReference + "'. The Metadata Provision Agreement must reference a metadata provider.");
                }
                if (metadataflowRef.TargetReference != SdmxStructureEnumType.MetadataFlow)
                {
                    throw new SdmxSemmanticException("Illegal reference to '" + metadataflowRef.TargetReference + "'. The Metadata Provision Agreement must reference a Metadataflow.");
                }
            }
            
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public ICrossReference MetadataflowRef => metadataflowRef;
        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public ICrossReference MetadataProviderRef => metaDataProviderRef;
        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public IList<IStructureReference> Targets => targets;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override ISet<ICrossReference> CrossReferences => GetCrossReferences();

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public IList<ICrossReference> CrossReferencedConstrainables
        {
            get
            {
                List<ICrossReference> returnList = new List<ICrossReference>();
                returnList.Add(MetadataflowRef);
                returnList.Add(MetadataProviderRef);
                return returnList;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override IMetadataProvisionAgreementMutable MutableInstance
        {   
            get
            { 
                return new MetadataProvisionAgreementMutableCore(this); 
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="actualLocation"></param>
        /// <param name="isServiceUrl"></param>
        /// <returns></returns>
        public override IMetadataProvisionAgreement GetStub(Uri actualLocation, bool isServiceUrl)
        {
            if (actualLocation == null)
            {
                return this;
            }
            IMetadataProvisionAgreementMutable mutable = MutableInstance;
            mutable.ExternalReference = TertiaryBool.ParseBoolean(true);
            if (isServiceUrl)
            {
                mutable.ServiceURL = actualLocation;
            }
            else
            {
                mutable.StructureURL = actualLocation;
            }
            return mutable.ImmutableInstance;
        }

        private HashSet<ICrossReference> GetCrossReferences()
        {
            var references = new HashSet<ICrossReference>();
            if (metaDataProviderRef != null)
            {
                references.Add(metaDataProviderRef);
            }
            if (metadataflowRef != null)
            {
                references.Add(metadataflowRef);
            }
            return references;
        }
    }
}
