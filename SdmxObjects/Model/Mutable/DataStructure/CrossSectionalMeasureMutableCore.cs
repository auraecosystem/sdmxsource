// -----------------------------------------------------------------------
// <copyright file="CrossSectionalMeasureMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.DataStructure
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.DataStructure;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.DataStructure;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     The cross sectional measure mutable core.
    /// </summary>
    [Serializable]
    public class CrossSectionalMeasureMutableCore : ComponentMutableCore, ICrossSectionalMeasureMutableObject
    {
        /// <summary>
        ///     The code.
        /// </summary>
        private string code;

        /// <summary>
        ///     The measure dimension.
        /// </summary>
        private string measureDimension;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CrossSectionalMeasureMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public CrossSectionalMeasureMutableCore(ICrossSectionalMeasure objTarget)
            : base(objTarget)
        {
            this.measureDimension = objTarget.MeasureDimension;
            this.code = objTarget.Code;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CrossSectionalMeasureMutableCore" /> class.
        /// </summary>
        public CrossSectionalMeasureMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.CrossSectionalMeasure))
        {
        }

        /// <summary>
        ///     Gets or sets the code.
        /// </summary>
        public virtual string Code
        {
            get
            {
                return this.code;
            }

            set
            {
                this.code = value;
            }
        }

        /// <summary>
        ///     Gets or sets the measure dimension.
        /// </summary>
        public virtual string MeasureDimension
        {
            get
            {
                return this.measureDimension;
            }

            set
            {
                this.measureDimension = value;
            }
        }
    }
}