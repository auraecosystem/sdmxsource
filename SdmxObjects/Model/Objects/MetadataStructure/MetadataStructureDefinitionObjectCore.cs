// -----------------------------------------------------------------------
// <copyright file="MetadataStructureDefinitionObjectCore.cs" company="EUROSTAT">
//   Date Created : 2013-01-29
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxObjects.
//     SdmxObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.MetadataStructure
{
    using System;
    using System.Collections.Generic;

    using log4net;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Diff;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.MetadataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.MetadataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Util;
    using Org.Sdmxsource.Util.Extensions;

    using ReportStructureType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.ReportStructureType;

    /// <summary>
    ///     The metadata structure definition object core.
    /// </summary>
    [Serializable]
    public class MetadataStructureDefinitionObjectCore :
        MaintainableObjectCore<IMetadataStructureDefinitionObject, IMetadataStructureDefinitionMutableObject>, 
        IMetadataStructureDefinitionObject
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog Log = LogManager.GetLogger(typeof(MetadataStructureDefinitionObjectCore));

        /// <summary>
        ///     The metadata target.
        /// </summary>
        private readonly IList<IMetadataTarget> _metadataTarget;

        /// <summary>
        ///     The report structures.
        /// </summary>
        private readonly IList<IReportStructure> _reportStructures;

        /// <summary>
        /// The metadata attributes.
        /// </summary>
        private readonly IList<IMetadataAttributeObject> _metadataAttributes;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataStructureDefinitionObjectCore" /> class.
        /// </summary>
        /// <param name="itemMutableObject">
        ///     The agencyScheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public MetadataStructureDefinitionObjectCore(IMetadataStructureDefinitionMutableObject itemMutableObject)
            : base(itemMutableObject)
        {
            this._reportStructures = new List<IReportStructure>();
            this._metadataTarget = new List<IMetadataTarget>();
            this._metadataAttributes = new List<IMetadataAttributeObject>();
            Log.Debug("Building IMetadataStructureDefinitionObject from Mutable Object");
            try
            {
                if (itemMutableObject.ReportStructures?.Count > 0)
                {
                    // SDMX 2.x
                    foreach (IReportStructureMutableObject current in itemMutableObject.ReportStructures)
                    {
                        this._reportStructures.Add(new ReportStructureCore(this, current));
                    }

                    if (itemMutableObject.MetadataTargets != null)
                    {
                        foreach (IMetadataTargetMutableObject m in itemMutableObject.MetadataTargets)
                        {
                            this._metadataTarget.Add(new MetadataTargetCore(this, m));
                        }
                    }
                }
                else if(itemMutableObject.MetadataAttributes != null)
                {
                    // SDMX 3.0.0
                    foreach (var m in itemMutableObject.MetadataAttributes)
                    {
                        this._metadataAttributes.Add(new MetadataAttributeObjectCore(this,m));
                    }
                }
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }

            if (Log.IsDebugEnabled)
            {
                Log.DebugFormat("IMetadataStructureDefinitionObject Built {0}", this.Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataStructureDefinitionObjectCore" /> class.
        /// </summary>
        /// <param name="metadataStructure">
        ///     The agencyScheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public MetadataStructureDefinitionObjectCore(MetadataStructureType metadataStructure)
            : base(metadataStructure, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Msd))
        {
            this._reportStructures = new List<IReportStructure>();
            this._metadataTarget = new List<IMetadataTarget>();
            this._metadataAttributes = new List<IMetadataAttributeObject>();
            Log.Debug("Building IMetadataStructureDefinitionObject from 2.1 SDMX");
            try
            {
                if (metadataStructure.MetadataStructureComponents != null)
                {
                    if (metadataStructure.MetadataStructureComponents.MetadataTarget != null)
                    {
                        foreach (MetadataTarget currentMetadataTarget in
                            metadataStructure.MetadataStructureComponents.MetadataTarget)
                        {
                            this._metadataTarget.Add(new MetadataTargetCore(currentMetadataTarget.Content, this));
                        }
                    }

                    if (metadataStructure.MetadataStructureComponents.ReportStructure != null)
                    {
                        foreach (
                            ReportStructure currentRs in metadataStructure.MetadataStructureComponents.ReportStructure)
                        {
                            this._reportStructures.Add(new ReportStructureCore(this, currentRs.Content));
                        }
                    }
                }
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }

            if (Log.IsDebugEnabled)
            {
                Log.DebugFormat("IMetadataStructureDefinitionObject Built {0}", this.Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataStructureDefinitionObjectCore" /> class.
        /// </summary>
        /// <param name="metadataStructureDefinition">
        ///     The agencyScheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public MetadataStructureDefinitionObjectCore(MetadataStructureDefinitionType metadataStructureDefinition)
            : base(
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Msd), 
                metadataStructureDefinition.PassNoNull("metadataStructureDefinition").validTo, 
                metadataStructureDefinition.PassNoNull("metadataStructureDefinition").validFrom, 
                metadataStructureDefinition.PassNoNull("metadataStructureDefinition").version, 
                CreateTertiary(metadataStructureDefinition.PassNoNull("metadataStructureDefinition").isFinal), 
                metadataStructureDefinition.PassNoNull("metadataStructureDefinition").agencyID, 
                metadataStructureDefinition.PassNoNull("metadataStructureDefinition").id, 
                metadataStructureDefinition.PassNoNull("metadataStructureDefinition").uri, 
                metadataStructureDefinition.PassNoNull("metadataStructureDefinition").Name, 
                metadataStructureDefinition.PassNoNull("metadataStructureDefinition").Description, 
                CreateTertiary(metadataStructureDefinition.PassNoNull("metadataStructureDefinition").isExternalReference), 
                metadataStructureDefinition.PassNoNull("metadataStructureDefinition").Annotations)
        {
            this._reportStructures = new List<IReportStructure>();
            this._metadataTarget = new List<IMetadataTarget>();
            this._metadataAttributes = new List<IMetadataAttributeObject>();
            Log.Debug("Building IMetadataStructureDefinitionObject from 2.0 SDMX");
            try
            {
                // add any Target Identifier as MetadataTarget
                var targetIdentifiers = metadataStructureDefinition.TargetIdentifiers;
                if (targetIdentifiers != null)
                {
                    IMetadataTarget fullTarget = null;
                    if (targetIdentifiers.FullTargetIdentifier != null)
                    {
                        fullTarget = new MetadataTargetCore(targetIdentifiers.FullTargetIdentifier, this);
                        this._metadataTarget.Add(fullTarget);
                    }

                    if (targetIdentifiers.PartialTargetIdentifier != null)
                    {
                        foreach (var partialTargetIdentifierType in targetIdentifiers.PartialTargetIdentifier)
                        {
                            this._metadataTarget.Add(
                                new MetadataTargetCore(partialTargetIdentifierType, fullTarget, this));
                        }
                    }
                }

                // FUNC 2.1 do we support backward compatability here???
                if (metadataStructureDefinition.ReportStructure != null)
                {
                    foreach (ReportStructureType currentRs in metadataStructureDefinition.ReportStructure)
                    {
                        this._reportStructures.Add(new ReportStructureCore(this, currentRs));
                    }
                }
            }
            catch (SdmxSemmanticException ex)
            {
                throw new SdmxSemmanticException(ex, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th)
            {
                throw new SdmxException(th, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }

            try
            {
                this.Validate();
            }
            catch (SdmxSemmanticException ex1)
            {
                throw new SdmxSemmanticException(ex1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }
            catch (Exception th1)
            {
                throw new SdmxException(th1, ExceptionCode.ObjectStructureConstructionError, this.Urn);
            }

            if (Log.IsDebugEnabled)
            {
                Log.DebugFormat("IMetadataStructureDefinitionObject Built {0}", this.Urn);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MetadataStructureDefinitionObjectCore" /> class.
        /// </summary>
        /// <param name="agencyScheme">
        ///     The agencyScheme.
        /// </param>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        private MetadataStructureDefinitionObjectCore(
            IMetadataStructureDefinitionObject agencyScheme, 
            Uri actualLocation, 
            bool isServiceUrl)
            : base(agencyScheme, actualLocation, isServiceUrl)
        {
            this._reportStructures = new List<IReportStructure>();
            this._metadataTarget = new List<IMetadataTarget>();
            this._metadataAttributes = new List<IMetadataAttributeObject>();
            Log.Debug("Stub IMetadataStructureDefinitionObject Built");
        }

        /// <summary>
        ///     Gets the metadata targets.
        /// </summary>
        public virtual IList<IMetadataTarget> MetadataTargets
        {
            get
            {
                return new List<IMetadataTarget>(this._metadataTarget);
            }
        }

        /// <summary>
        ///     Gets the mutable instance.
        /// </summary>
        public override IMetadataStructureDefinitionMutableObject MutableInstance
        {
            get
            {
                return new MetadataStructureDefinitionMutableCore(this);
            }
        }

        /// <summary>
        ///     Gets the report structures.
        /// </summary>
        public virtual IList<IReportStructure> ReportStructures
        {
            get
            {
                return new List<IReportStructure>(this._reportStructures);
            }
        }

        /// <summary>
        ///     Gets the Urn
        /// </summary>
        public override sealed Uri Urn
        {
            get
            {
                return base.Urn;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The agencyScheme.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <param name="diffReport"></param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties,IDiffReport diffReport)
        {
            if (sdmxObject != null && sdmxObject.StructureType == this.StructureType)
            {
                var that = (IMetadataStructureDefinitionObject)sdmxObject;
                var retValue = true;
                if (!this.Equivalent(this._reportStructures, that.ReportStructures, includeFinalProperties, "ReportStructures", diffReport))
                {
                    retValue = false;
                }

                if (!this.Equivalent(this._metadataTarget, that.MetadataTargets, includeFinalProperties, "MetadataTargets", diffReport))
                {
                    retValue = false;
                }

                if (!this.Equivalent(this.MetadataAttributes, that.MetadataAttributes, includeFinalProperties, "MetadataAttributes", diffReport))
                {
                    retValue = false;
                }

                return this.DeepEqualsMaintainable(that, includeFinalProperties, diffReport) && retValue;
            }

            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////GETTERS                                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     The get stub.
        /// </summary>
        /// <param name="actualLocation">
        ///     The actual location.
        /// </param>
        /// <param name="isServiceUrl">
        ///     The is service url.
        /// </param>
        /// <returns>
        ///     The <see cref="IMetadataStructureDefinitionObject" /> .
        /// </returns>
        public override IMetadataStructureDefinitionObject GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return new MetadataStructureDefinitionObjectCore(this, actualLocation, isServiceUrl);
        }

        /// <summary>
        ///     Gets all of the metadata attribute objects.
        /// </summary>
        /// <returns>List of metadata attributes </returns>
        public IList<IMetadataAttributeObject> MetadataAttributes
        {
            get
            {
                var result = new List<IMetadataAttributeObject>();

                foreach (var reportStructure in ReportStructures)
                {
                    foreach (var metadataAttributeObject in reportStructure.MetadataAttributes)
                    {
                        AddMetadataAttribute(result, metadataAttributeObject);
                    }
                }

                result.AddAll(this._metadataAttributes);
                return result;
            }
        }

        /// <summary>
        ///     Get composites internal.
        /// </summary>
        /// <returns>
        ///     The composites
        /// </returns>
        protected override ISet<ISdmxObject> GetCompositesInternal()
        {
            ISet<ISdmxObject> composites = base.GetCompositesInternal();
            this.AddToCompositeSet(this._reportStructures, composites);
            this.AddToCompositeSet(this._metadataTarget, composites);
            return composites;
        }

        /// <summary>
        /// Adds all of the metadata attributes.
        /// </summary>
        /// <param name="result">The result list.</param>
        /// <param name="metadataAttributeObject">The metadataAttributeObject.</param>
        private void AddMetadataAttribute(ICollection<IMetadataAttributeObject> result, IMetadataAttributeObject metadataAttributeObject)
        {
            if (!metadataAttributeObject.Presentational.IsTrue)
            {
                result.Add(metadataAttributeObject);
            }

            if (metadataAttributeObject.MetadataAttributes == null)
            {
                return;
            }

            foreach (var metadataAttribute in metadataAttributeObject.MetadataAttributes)
            {
                AddMetadataAttribute(result, metadataAttribute);
            }
        }

        /// <summary>
        ///     The validate.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void Validate()
        {
            if (!this.IsExternalReference.IsTrue)
            {
                //if (!ObjectUtil.ValidCollection(this._metadataTarget))
                //{
                //    throw new SdmxSemmanticException(
                //        "Metadata CategorisationStructure Definition requires at least one Metadata Target");
                //}

                //if (!ObjectUtil.ValidCollection(this._reportStructures))
                //{
                //    throw new SdmxSemmanticException(
                //        "Metadata CategorisationStructure Definition requires at least one Report CategorisationStructure");
                //}
            }

            ISet<string> metadataTargetIds = new HashSet<string>();

            foreach (IMetadataTarget currentTarget in this._metadataTarget)
            {
                metadataTargetIds.Add(currentTarget.Id);
            }

            foreach (IReportStructure currentReportStructure in this._reportStructures)
            {
                foreach (string currentTarget0 in currentReportStructure.TargetMetadatas)
                {
                    if (!metadataTargetIds.Contains(currentTarget0))
                    {
                        throw new SdmxSemmanticException(
                            "Report CategorisationStructure references undefined metadata target '" + currentTarget0
                            + "'");
                    }
                }
            }


            //this fails for older versions (2.0)
            //HashSet<ICrossReference> conceptIds = new HashSet<ICrossReference>();
            //foreach (var maBean in this.GetMetadataAttributes())
            //{
            //    var conceptRef = maBean.ConceptRef;
            //    if (conceptIds.Contains(conceptRef))
            //    {
            //        throw new SdmxSemmanticException(ExceptionCode.DuplicateConcept, maBean.Urn);
            //    }
            //    conceptIds.Add(conceptRef);
            //}


            // FUNC 2.1 Validation
            // Set<string> identiferComponentId = new HashSet<string>();
            // if(targetIdentifiers != null) {
            // IFullTargetIdentifier Ifti = targetIdentifiers.getFullTargetIdentifier();
            // if(Ifti == null) {
            // throw new SdmxSemmanticException(ExceptionCode.ObjectMissingRequiredElement, this.structureType, "FullTargetIdentifier");
            // }
            // Set<string> identifierComponent = new HashSet<string>();
            // Set<string> identifierComponentUrns = new HashSet<string>();
            // if(Ifti.getIdentifierComponents() != null) {
            // for(IIdentifierComponent Iic : Ifti.getIdentifierComponents()) {
            // if(identifierComponentUrns.contains(Iic.getUrn())) {
            // throw new SdmxSemmanticException(ExceptionCode.DuplicateUrn, Iic.getUrn());
            // }
            // identifierComponentUrns.add(Iic.getUrn());
            // identifierComponent.add(Iic.getId());
            // }
            // }
            // identiferComponentId.add(Ifti.getId());
            // if(targetIdentifiers.getPartialTargetIdentifiers() != null) {
            // Set<string> partialTargetIdentifierUrns = new HashSet<string>();
            // for(IPartialTargetIdentifier Ipti : targetIdentifiers.getPartialTargetIdentifiers()) {
            // if(partialTargetIdentifierUrns.contains(Ipti.getUrn())) {
            // throw new SdmxSemmanticException(ExceptionCode.DuplicateUrn, Ipti.getUrn());
            // }
            // partialTargetIdentifierUrns.add(Ipti.getUrn());
            // if(Ifti.getId().equals(Ipti.getId())) {
            // throw new SdmxSemmanticException(ExceptionCode.PartialTargetIdDuplicatesFullTargetId, Ipti.getId()); 
            // }
            // identiferComponentId.add(Ipti.getId());
            // if(Ipti.getIdentifierComponentRef() != null) {
            // for(string ftiRef : Ipti.getIdentifierComponentRef()) {
            // if(!identifierComponent.contains(ftiRef)) {
            // throw new SdmxSemmanticException(ExceptionCode.ReferenceError, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.FullTargetIdentifier), SdmxStructureType.GetFromEnum(SdmxStructureEnumType.PartialTargetIdentifier), Ipti); 
            // }
            // }
            // }
            // }
            // }
            // }
            // //VALIDATE REPORT STRUCTURES
            // Set<string> conceptIds;
            // Set<string> reportStructureUrns = new HashSet<string>();
            // for(IReportStructure Irs : reportStructures) {
            // if(reportStructureUrns.contains(Irs.getUrn())) {
            // throw new SdmxSemmanticException(ExceptionCode.DuplicateUrn, Irs.getUrn());
            // }
            // reportStructureUrns.add(Irs.getUrn());
            // conceptIds = new HashSet<string>();
            // try {
            // if(!identiferComponentId.contains(Irs.getTarget())) {
            // throw new SdmxSemmanticException(ExceptionCode.ReportStructureInvalidIdentifierReference, Irs.getTarget()); 
            // }
            // if(Irs.getMetadataAttributes() == null || Irs.getMetadataAttributes().size() == 0) {
            // throw new SdmxSemmanticException(ExceptionCode.ObjectMissingRequiredElement, this.getUrn(), "MetadataAttribute");
            // }
            // for(IMetadataAttributeObject Ima : Irs.getMetadataAttributes()) {
            // string conceptId = Ima.getConceptRef().getId();
            // if(conceptIds.contains(conceptId)) {
            // throw new SdmxSemmanticException(ExceptionCode.DuplicateConcept, Ima.getUrn());
            // }
            // conceptIds.add(conceptId);
            // }
            // } catch(ValidationException e) {
            // throw new SdmxSemmanticException(e, ExceptionCode.FAIL_VALIDATION, new Object[] {Irs.getUrn()});
            // }
            // }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////VALIDATION                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM ITSELF, CREATES STUB OBJECT //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////    
    }
}