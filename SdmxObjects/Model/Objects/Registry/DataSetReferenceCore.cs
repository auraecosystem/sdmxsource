// -----------------------------------------------------------------------
// <copyright file="DataSetReferenceCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Registry
{
    #region Using directives

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Common;
    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Registry;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Registry;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Util;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;
    using Org.Sdmxsource.Util;

    #endregion

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public class DataSetReferenceCore : SdmxStructureCore, IDataSetReference
    {
        private readonly ICrossReference _dataProviderReference;

        private readonly string _datasetId;

        public DataSetReferenceCore(IDataSetReferenceMutableObject mutableObject, IMetadataTargetKeyValues parent)
            : base(mutableObject, parent)
        {
            this._datasetId = mutableObject.DatasetId;
            if (mutableObject.DataProviderReference != null)
            {
                this._dataProviderReference = new CrossReferenceImpl(this, mutableObject.DataProviderReference);
                try
                {
                    Validate();
                }
                catch (SdmxSemmanticException e)
                {
                    throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
                }
            }
        }

        public DataSetReferenceCore(SetReferenceType sRefType, IMetadataTargetKeyValues parent)
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.DatasetReference), parent)
        {
            this._datasetId = sRefType.ID;
            this._dataProviderReference = RefUtil.CreateReference(this, sRefType.DataProvider);
            try
            {
                Validate();
            }
            catch (SdmxSemmanticException e)
            {
                throw new SdmxSemmanticException(e, ExceptionCode.FailValidation, this);
            }
        }

        public ICrossReference DataProviderReference
        {
            get
            {
                return _dataProviderReference;
            }
        }

        public string DatasetId
        {
            get
            {
                return _datasetId;
            }
        }

        public override bool DeepEquals(ISdmxObject sdmxObject, bool includeFinalProperties)
        {
            if (sdmxObject == null)
            {
                return false;
            }

            var that = sdmxObject as IDataSetReference;
            if (that != null)
            {
                if (!ObjectUtil.Equivalent(this.DataProviderReference, that.DataProviderReference))
                {
                    return false;
                }

                if (!ObjectUtil.Equivalent(this.DatasetId, that.DatasetId))
                {
                    return false;
                }
            }

            return false;
        }

        private void Validate()
        {
            if (!ObjectUtil.ValidString(_datasetId))
            {
                throw new SdmxSemmanticException("Dataset Reference missing mandatory 'id' identifier");
            }

            if (_dataProviderReference == null)
            {
                throw new SdmxSemmanticException("Dataset Reference missing mandatory 'data provider reference'");
            }
        }
    }
}