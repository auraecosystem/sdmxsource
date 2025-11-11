// -----------------------------------------------------------------------
// <copyright file="DimensionCore.cs" company="EUROSTAT">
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
using System;
using System.Collections.Generic;

using log4net;

using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
using Org.Sdmxsource.Sdmx.Api.Builder;
using Org.Sdmxsource.Sdmx.Api.Constants;
using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
using Org.Sdmxsource.Sdmx.Api.Exception;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
using Org.Sdmxsource.Util;
using Org.Sdmxsource.Util.Extensions;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.DataStructure
{
    /// <summary>
    ///     The dimension core.
    /// </summary>
    /// <remarks>
    ///     In this implementation the coded representation Time dimension is allowed.
    ///     It is a convention requested by Eurostat to allow coded TimeDimensions.
    ///     See <c>CITnet</c> JIRA ticket SDMXRI-22:
    ///     <a href="https://webgate.ec.europa.eu/CITnet/jira/browse/SDMXRI-22">SDMXRI-22</a>
    ///     Also the original ticket in AGILIS JIRA: <a href="http://www.agilis-sa.gr:8070/browse/SODIHD-1209">SODIHD-1209</a>
    /// </remarks>
    [Serializable]
    public class DimensionCore : ComponentCore, IDimension
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(DimensionCore));

        /// <summary>
        ///     The concept role.
        /// </summary>
        private readonly IList<ICrossReference> _conceptRole = new List<ICrossReference>();

        /// <summary>
        ///     The freq dimension.
        /// </summary>
        private readonly bool _freqDimension;

        /// <summary>
        ///     The measure dimension.
        /// </summary>
        private readonly bool _measureDimension;

        /// <summary>
        ///     The position.
        /// </summary>
        private readonly int _position;

        /// <summary>
        ///     The time dimension.
        /// </summary>
        private readonly bool _timeDimension;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionCore" /> class.
        /// </summary>
        /// <param name="itemMutableObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="position0">
        ///     The position 0.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        public DimensionCore(IDimensionMutableObject itemMutableObject, int position0, IDimensionList parent)
            : base(itemMutableObject, parent)
        {
            try
            {
                _position = position0;
                _measureDimension = itemMutableObject.MeasureDimension;
                _timeDimension = itemMutableObject.TimeDimension;
                if (itemMutableObject.ConceptRole != null)
                {
                    foreach (IStructureReference currentConceptRole in itemMutableObject.ConceptRole)
                    {
                        _conceptRole.Add(new CrossReferenceImpl(this, currentConceptRole));
                    }
                }

                ValidateDimension();
            }
            catch (Exception e)
            {
                throw new SdmxSemmanticException("IsError creating structure: " + this, e);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionCore" /> class.
        /// </summary>
        /// <param name="dimension">
        ///     The dimension.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="position0">
        ///     The position 0.
        /// </param>
        public DimensionCore(DimensionType dimension, IDimensionList parent, int position0)
            : base(dimension, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dimension), parent)
        {
            // Ignore given position completely
            // if (dimension.position.HasValue)
            // {
            //        this._position = dimension.position.Value;
            // }
            // else
            {
                _position = position0;
            }

            if (ObjectUtil.ValidCollection(dimension.ConceptRole))
            {
                foreach (ConceptReferenceType conceptReference in dimension.ConceptRole)
                {
                    _conceptRole.Add(RefUtil.CreateReference(this, conceptReference));
                }
            }

            ValidateDimension();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionCore" /> class.
        /// </summary>
        /// <param name="dimension">
        ///     The dimension.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="position0">
        ///     The position 0.
        /// </param>
        public DimensionCore(MeasureDimensionType dimension, IDimensionList parent, int position0)
            : base(
                dimension, 
                dimension.PassNoNull("dimension.").GetTypedLocalRepresentation<MeasureDimensionRepresentationType>(), 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MeasureDimension), 
                parent)
        {
            _measureDimension = true;
          //  this._position = dimension.position.HasValue ? dimension.position.Value : position0;
          // Ignore given position
            _position = position0;

            if (ObjectUtil.ValidCollection(dimension.ConceptRole))
            {
                foreach (ConceptReferenceType conceptReference in dimension.ConceptRole)
                {
                    _conceptRole.Add(RefUtil.CreateReference(this, conceptReference));
                }
            }

            ValidateDimension();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionCore" /> class.
        /// </summary>
        /// <param name="dimension">
        ///     The dimension.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="position0">
        ///     The position 0.
        /// </param>
        public DimensionCore(TimeDimensionType dimension, IDimensionList parent, int position0)
            : base(dimension, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.TimeDimension), parent)
        {
            _timeDimension = true;
            // Really ignore position for time dimension
            // if (dimension.position.HasValue)
            // {
            //     this._position = dimension.position.Value;
            // }
            // else
            {
                _position = position0;
            }

            if (ObjectUtil.ValidCollection(dimension.ConceptRole))
            {
                foreach (ConceptReferenceType conceptReference in dimension.ConceptRole)
                {
                    _conceptRole.Add(RefUtil.CreateReference(this, conceptReference));
                }
            }

            ValidateDimension();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionCore" /> class.
        /// </summary>
        /// <param name="dimension">
        ///     The dimension.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="position0">
        ///     The position 0.
        /// </param>
        public DimensionCore(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.DimensionType dimension, 
            IDimensionList parent, 
            int position0)
            : this(dimension, parent, position0, null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionCore" /> class.
        /// </summary>
        /// <param name="dimension">
        ///     The dimension.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="position0">
        ///     The position 0.
        /// </param>
        /// <param name="componentRoleBuilder">The component role builder (Optional)</param>
        public DimensionCore(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.DimensionType dimension,
            IDimensionList parent,
            int position0,
            IBuilder<IStructureReference, ComponentRole> componentRoleBuilder)
            : base(
                dimension, 
                GetDimensionType(dimension), 
                dimension.PassNoNull("dimension.").Annotations, 
                dimension.PassNoNull("dimension.").TextFormat, 
                dimension.PassNoNull("dimension.").codelistAgency, 
                dimension.PassNoNull("dimension.").codelist, 
                dimension.PassNoNull("dimension.").codelistVersion, 
                dimension.PassNoNull("dimension.").conceptSchemeAgency, 
                dimension.PassNoNull("dimension.").conceptSchemeRef, 
                GetConceptSchemeVersion(dimension), 
                dimension.PassNoNull("dimension.").conceptAgency, 
                dimension.PassNoNull("dimension.").conceptRef, 
                parent)
        {
            if (parent == null)
            {
                throw new ArgumentNullException("parent");
            }

            if (parent.MaintainableParent is ICrossSectionalDataStructureObject)
            {
                _measureDimension = dimension.isMeasureDimension;
            }

            _position = position0;
            _freqDimension = dimension.isFrequencyDimension;
            BuildConceptRoles(dimension, componentRoleBuilder);

            ValidateDimension();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionCore" /> class.
        /// </summary>
        /// <param name="dimension">
        ///     The dimension.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="position0">
        ///     The position 0.
        /// </param>
        public DimensionCore(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.TimeDimensionType dimension, 
            IDimensionList parent, 
            int position0)
            : base(
                dimension, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.TimeDimension), 
                dimension.PassNoNull("dimension").Annotations, 
                dimension.PassNoNull("dimension").TextFormat, 
                dimension.PassNoNull("dimension").codelistAgency, 
                dimension.PassNoNull("dimension").codelist, 
                dimension.PassNoNull("dimension").codelistVersion, 
                dimension.PassNoNull("dimension").conceptSchemeAgency, 
                dimension.PassNoNull("dimension").conceptSchemeRef, 
                GetConceptSchemeVersion(dimension), 
                dimension.PassNoNull("dimension").conceptAgency, 
                dimension.PassNoNull("dimension").conceptRef, 
                parent)
        {
            _timeDimension = true;
            _position = position0;
            ValidateDimension();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionCore" /> class.
        /// </summary>
        /// <param name="dimension">
        ///     The dimension.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="position0">
        ///     The position 0.
        /// </param>
        public DimensionCore(
            Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure.DimensionType dimension, 
            IDimensionList parent, 
            int position0)
            : base(
                dimension, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dimension), 
                dimension.PassNoNull("dimension").Annotations, 
                dimension.PassNoNull("dimension").codelist, 
                dimension.PassNoNull("dimension").concept, 
                parent)
        {
            _measureDimension = false;
            _position = position0;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DimensionCore" /> class.
        /// </summary>
        /// <param name="dimension">
        ///     The dimension.
        /// </param>
        /// <param name="parent">
        ///     The parent.
        /// </param>
        /// <param name="position0">
        ///     The position 0.
        /// </param>
        public DimensionCore(
            Org.Sdmx.Resources.SdmxMl.Schemas.V10.Structure.TimeDimensionType dimension, 
            IDimensionList parent, 
            int position0)
            : base(
                dimension, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.Dimension), 
                dimension.PassNoNull("dimension").Annotations, 
                dimension.PassNoNull("dimension").codelist, 
                dimension.PassNoNull("dimension").concept, 
                parent)
        {
            _timeDimension = true;
            _position = position0;
            ValidateDimension();
        }

        /// <summary>
        ///     Gets the concept role.
        /// </summary>
        public IList<ICrossReference> ConceptRole
        {
            get
            {
                return new List<ICrossReference>(_conceptRole);
            }
        }

        /// <summary>
        ///     Gets a value indicating whether frequency dimension.
        /// </summary>
        public bool FrequencyDimension
        {
            get
            {
                if (_freqDimension)
                {
                    return true;
                }

                return Id.Equals("FREQ");
            }
        }

        /// <summary>
        ///     Gets a value indicating whether measure dimension.
        /// </summary>
        public bool MeasureDimension
        {
            get
            {
                return _measureDimension;
            }
        }

        /// <summary>
        ///     Gets the position.
        /// </summary>
        public int Position
        {
            get
            {
                return _position;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether time dimension.
        /// </summary>
        public bool TimeDimension
        {
            get
            {
                return _timeDimension;
            }
        }

        /// <summary>
        ///     The compare to.
        /// </summary>
        /// <param name="other">
        ///     The other.
        /// </param>
        /// <returns>
        ///     The <see cref="int" /> .
        /// </returns>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws Validate exception.
        /// </exception>
        /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null" />.</exception>
        public int CompareTo(IDimension other)
        {
            if (other == null)
            {
                throw new ArgumentNullException("other");
            }

            if (other.Position == Position)
            {
                if (!other.Equals(this))
                {
                    throw new SdmxSemmanticException(
                        "Two dimensions (" + Id + " & " + other.Id
                        + ") can not share the same dimension position : " + Position);
                }
            }

            return (other.Position > Position) ? -1 : +1;
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The sdmxObject.
        /// </param>
        /// <param name="includeFinalProperties">The include final properties flag.</param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == StructureType)
            {
                var that = (IDimension)sdmxObject;
                if (_measureDimension != that.MeasureDimension)
                {
                    return false;
                }

                if (_timeDimension != that.TimeDimension)
                {
                    return false;
                }

                if (Position != that.Position)
                {
                    return false;
                }

                if (!ObjectUtil.EquivalentCollection(_conceptRole, that.ConceptRole))
                {
                    return false;
                }

                return DeepEqualsComponent(that, includeFinalProperties);
            }

            return false;
        }

        /// <summary>
        ///     The get parent ids.
        /// </summary>
        /// <param name="includeDifferentTypes">
        ///     The include different types.
        /// </param>
        /// <returns>
        ///     The <see cref="IList{T}" /> .
        /// </returns>
        protected internal override IList<string> GetParentIds(bool includeDifferentTypes)
        {
            IList<string> returnList = new List<string>();
            returnList.Add(Id);
            return returnList;
        }

        /// <summary>
        ///     Returns concept scheme version. It tries to detect various conventions
        /// </summary>
        /// <param name="dimension">
        ///     The dimension.
        /// </param>
        /// <returns>
        ///     The concept scheme version; otherwise null
        /// </returns>
        private static string GetConceptSchemeVersion(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.TimeDimensionType dimension)
        {
            if (!string.IsNullOrWhiteSpace(dimension.conceptVersion))
            {
                return dimension.conceptVersion;
            }

            if (!string.IsNullOrWhiteSpace(dimension.ConceptSchemeVersionEstat))
            {
                return dimension.ConceptSchemeVersionEstat;
            }

            var extDimension = dimension as Org.Sdmx.Resources.SdmxMl.Schemas.V20.extension.structure.TimeDimensionType;
            if (extDimension != null && !string.IsNullOrWhiteSpace(extDimension.conceptSchemeVersion))
            {
                return extDimension.conceptSchemeVersion;
            }

            return null;
        }

        /// <summary>
        ///     Returns concept scheme version. It tries to detect various conventions
        /// </summary>
        /// <param name="dimension">
        ///     The dimension.
        /// </param>
        /// <returns>
        ///     The concept scheme version; otherwise null
        /// </returns>
        private static string GetConceptSchemeVersion(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.DimensionType dimension)
        {
            if (!string.IsNullOrWhiteSpace(dimension.conceptVersion))
            {
                return dimension.conceptVersion;
            }

            if (!string.IsNullOrWhiteSpace(dimension.ConceptSchemeVersionEstat))
            {
                return dimension.ConceptSchemeVersionEstat;
            }

            var extDimension = dimension as Org.Sdmx.Resources.SdmxMl.Schemas.V20.extension.structure.DimensionType;
            if (extDimension != null && !string.IsNullOrWhiteSpace(extDimension.conceptSchemeVersion))
            {
                return extDimension.conceptSchemeVersion;
            }

            return null;
        }

        /// <summary>
        ///     Return the specified <paramref name="dimension" /> type.
        /// </summary>
        /// <param name="dimension">
        ///     The dimension.
        /// </param>
        /// <returns>
        ///     The <see cref="SdmxStructureType" />.
        /// </returns>
        private static SdmxStructureType GetDimensionType(
            Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.DimensionType dimension)
        {
            return
                SdmxStructureType.GetFromEnum(
                    dimension.isMeasureDimension
                        ? SdmxStructureEnumType.MeasureDimension
                        : SdmxStructureEnumType.Dimension);
        }

        /// <summary>
        /// Builds the concept roles.
        /// </summary>
        /// <param name="dimension">The dimension.</param>
        /// <param name="componentRoleBuilder">The component role builder.</param>
        private void BuildConceptRoles(Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.DimensionType dimension, IBuilder<IStructureReference, ComponentRole> componentRoleBuilder)
        {
            if (componentRoleBuilder != null)
            {
                if (dimension.isCountDimension)
                {
                    _conceptRole.Add(new CrossReferenceImpl(this, componentRoleBuilder.Build(ComponentRole.Count)));
                }

                if (dimension.isEntityDimension)
                {
                    _conceptRole.Add(new CrossReferenceImpl(this, componentRoleBuilder.Build(ComponentRole.Entity)));
                }

                if (dimension.isIdentityDimension)
                {
                    _conceptRole.Add(new CrossReferenceImpl(this, componentRoleBuilder.Build(ComponentRole.Identity)));
                }

                if (dimension.isNonObservationTimeDimension)
                {
                    _conceptRole.Add(new CrossReferenceImpl(this, componentRoleBuilder.Build(ComponentRole.NonObservationalTime)));
                }
            }
        }

        /// <summary>
        ///     The validate dimension.
        /// </summary>
        /// <exception cref="SdmxSemmanticException">Throws Validate exception.</exception>
        private void ValidateDimension()
        {
            // FUNC 2.1 validate only the allowed text format attributes have been set
            if (_timeDimension)
            {
                OriginalId = DimensionObject.TimeDimensionFixedId;
                if (HasCodedRepresentation())
                {
                    // This is exception is comment out because it was requested by Eurostat to allow coded TimeDimensions. 
                    // See CITnet JIRA ticket SDMXRI-22:
                    // https://webgate.ec.europa.eu/CITnet/jira/browse/SDMXRI-22
                    // Also the original ticket in Agilis JIRA: http://www.agilis-sa.gr:8070/browse/SODIHD-1209
                    // Also read the documentation at  sdmx_maintenance > 2013 > QTM 2013 budget Framework Contract 60402.2012.001-2012.112 LOT2 > 2013.433-SC000030-FC112Lot2-SDMX_tools_corrective_and_evolutive_maintenance-QTM > QTM-2 > Deliverables 
                    // CIRCABC link: https://circabc.europa.eu/w/browse/91272b61-b03a-431f-ae91-75db31e324cf
                    // This is part of QTM-4/2014. 
                    // based on the above. DO NOT UNCOMMENT the following line when sync with SdmxSource.Java:
                    // throw new SdmxSemmanticException("Time Dimensions can not have coded representation");
                    _log.Debug("Time Dimensions can not have coded representation.");
                }
                else if (LocalRepresentation == null || LocalRepresentation.TextFormat == null)
                {
                    IRepresentationMutableObject rep = new RepresentationMutableCore();
                    TextFormatMutableCore textFormatMutable = new TextFormatMutableCore();
                    textFormatMutable.TextType = Api.Constants.TextType.GetFromEnum(TextEnumType.ObservationalTimePeriod);
                    rep.TextFormat = textFormatMutable;
                    LocalRepresentation = new RepresentationCore(rep, this);
                }
                else if (LocalRepresentation.TextFormat.TextType != null)
                {
                    if (!LocalRepresentation.TextFormat.TextType.IsValidTimeDimensionTextType)
                    {
                        // STRIP THE INVALID TEXT FORMAT
                        _log.InfoFormat("Invalid Text Format found on Time Dimensions, removing Text Format : {0}", LocalRepresentation.TextFormat.TextType);
                        IRepresentationMutableObject representationMutableCore = new RepresentationMutableCore();
                        representationMutableCore.TextFormat = new TextFormatMutableCore();
                        LocalRepresentation = new RepresentationCore(representationMutableCore, this);
                    }
                }
            }
            else
            {
                if (Id.Equals(DimensionObject.TimeDimensionFixedId))
                {
                    throw new SdmxSemmanticException(
                        "Only the Time Dimensions can have the id: " + DimensionObject.TimeDimensionFixedId);
                }
            }

            if(LocalRepresentation != null && LocalRepresentation.TextFormat != null && LocalRepresentation.TextFormat.TextType != null)
            {
                if(LocalRepresentation.TextFormat.TextType.ToEnumType() == TextEnumType.Xhtml)
                {
                    throw new SdmxSemmanticException(
                        "Xhtml is not a valid TextType for dimension :" + Id);
                }
            }
            if (_measureDimension)
            {
                StructureType = SdmxStructureType.GetFromEnum(SdmxStructureEnumType.MeasureDimension);

                if (Representation == null || Representation.Representation == null)
                {
                    throw new SdmxSemmanticException("Measure Dimensions missing representation");
                }

                if (MaintainableParent is ICrossSectionalDataStructureObject)
                {
                    // Ignore this
                }
                else
                {
                    if (Representation.Representation.TargetReference.EnumType
                        != SdmxStructureEnumType.ConceptScheme)
                    {
                        throw new SdmxSemmanticException(
                            "Measure Dimensions representation must reference a concept scheme, currently it references a "
                            + Representation.Representation.TargetReference.GetType());
                    }
                }
            }

            if (_measureDimension && _timeDimension)
            {
                throw new SdmxSemmanticException("Dimensions can not be both a measure dimension and a time dimension");
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP EQUALS                             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS              //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}