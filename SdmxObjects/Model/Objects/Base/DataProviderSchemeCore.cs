// -----------------------------------------------------------------------
// <copyright file="DataProviderSchemeCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base
{
    using System;

    using log4net;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;
    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Constants.InterfaceConstant;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;
    using Org.Sdmxsource.Util;

    using OrganisationSchemeType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.OrganisationSchemeType;
    using OrganisationType = Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure.OrganisationType;

    /// <summary>
    ///     The data provider scheme object core.
    /// </summary>
    [Serializable]
    public class DataProviderSchemeCore :
        OrganisationSchemeCore
            <IDataProvider, IDataProviderScheme, IDataProviderSchemeMutableObject, IDataProviderMutableObject>, 
        IDataProviderScheme
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog LOG = LogManager.GetLogger(typeof(DataProviderSchemeCore));

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataProviderSchemeCore" /> class.
        /// </summary>
        /// <param name="itemMutableObject">
        ///     The sdmxObject.
        /// </param>
        public DataProviderSchemeCore(IDataProviderSchemeMutableObject itemMutableObject)
            : base(itemMutableObject)
        {
            LOG.Debug("Building IDataProviderScheme from Mutable Object");
            if (itemMutableObject.Items != null)
            {
                foreach (IDataProviderMutableObject dataProviderMutableObject in itemMutableObject.Items)
                {
                    this.AddInternalItem(new DataProviderCore(dataProviderMutableObject, this));
                }
            }

            if (LOG.IsDebugEnabled)
            {
                LOG.Debug("IDataProviderScheme Built " + base.Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2.1 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataProviderSchemeCore" /> class.
        /// </summary>
        /// <param name="type">
        ///     The type.
        /// </param>
        public DataProviderSchemeCore(DataProviderSchemeType type)
            : base(type, SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataProviderScheme))
        {
            LOG.Debug("Building IDataProviderScheme from 2.1 SDMX");
            if (ObjectUtil.ValidCollection(type.Organisation))
            {
                foreach (DataProvider currentDataProvider in type.Organisation)
                {
                    this.AddInternalItem(new DataProviderCore(currentDataProvider.Content, this));
                }
            }

            if (LOG.IsDebugEnabled)
            {
                LOG.Debug("IDataProviderScheme Built " + this.Urn);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM V2 SCHEMA                 //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataProviderSchemeCore" /> class.
        /// </summary>
        /// <param name="organisationScheme">
        ///     The agencyScheme.
        /// </param>
        /// <exception cref="SdmxSemmanticException">
        ///     Throws SdmxSemmanticException.
        /// </exception>
        public DataProviderSchemeCore(OrganisationSchemeType organisationScheme)
            : base(
                organisationScheme, 
                SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DataProviderScheme), 
                organisationScheme.validTo, 
                organisationScheme.validFrom, 
                DataProviderScheme.FixedVersion, 
                TertiaryBool.GetFromEnum(TertiaryBoolEnumType.False), 
                organisationScheme.agencyID, 
                DataProviderScheme.FixedId, 
                organisationScheme.uri, 
                organisationScheme.Name, 
                organisationScheme.Description, 
                CreateTertiary(organisationScheme.isExternalReference), 
                organisationScheme.Annotations)
        {
            LOG.Debug("Building IDataProviderScheme from 2.0 SDMX");
            try
            {
                if (organisationScheme.DataProviders != null)
                {
                    foreach (DataProvidersType dataProvidersType in organisationScheme.DataProviders)
                    {
                        foreach (OrganisationType dataProvider in dataProvidersType.DataProvider)
                        {
                            this.AddInternalItem(new DataProviderCore(dataProvider, this));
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

            if (LOG.IsDebugEnabled)
            {
                LOG.Debug("IDataProviderScheme Built " + this.Urn);
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DataProviderSchemeCore" /> class.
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
        private DataProviderSchemeCore(IDataProviderScheme agencyScheme, Uri actualLocation, bool isServiceUrl)
            : base(agencyScheme, actualLocation, isServiceUrl)
        {
            LOG.Debug("Stub IDataProviderScheme Built");
        }

        /// <summary>
        ///     Gets the id.
        /// </summary>
        public override string Id
        {
            get
            {
                return DataProviderScheme.FixedId;
            }
        }

        /// <summary>
        ///     Gets the mutable instance.
        /// </summary>
        public override IDataProviderSchemeMutableObject MutableInstance
        {
            get
            {
                return new DataProviderSchemeMutableCore(this);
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
        ///     Gets the version.
        /// </summary>
        public override string Version
        {
            get
            {
                return DataProviderScheme.FixedVersion;
            }
        }

        /// <summary>
        ///     The deep equals.
        /// </summary>
        /// <param name="sdmxObject">
        ///     The agencyScheme.
        /// </param>
        /// <param name="includeFinalProperties"> </param>
        /// <returns>
        ///     The <see cref="bool" /> .
        /// </returns>
        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            if (sdmxObject.StructureType == this.StructureType)
            {
                return this.DeepEqualsInternal((IDataProviderScheme)sdmxObject, includeFinalProperties);
            }

            return false;
        }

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
        ///     The <see cref="IDataProviderScheme" /> .
        /// </returns>
        public override IDataProviderScheme GetStub(Uri actualLocation, bool isServiceUrl)
        {
            return new DataProviderSchemeCore(this, actualLocation, isServiceUrl);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////DEEP VALIDATION                         //////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM ITSELF, CREATES STUB OBJECT //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////    

        ///////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////BUILD FROM MUTABLE OBJECTS             //////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////////////
    }
}