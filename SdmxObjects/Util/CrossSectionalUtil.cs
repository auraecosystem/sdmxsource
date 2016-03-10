// -----------------------------------------------------------------------
// <copyright file="CrossSectionalUtil.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Util
{
    using System.Linq;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V20.Structure;

    /// <summary>
    ///     The cross sectional data structure helper class.
    /// </summary>
    public static class CrossSectionalUtil
    {
        /// <summary>
        ///     Returns true if the specified <paramref name="currentType" /> has SDMX v2.0 cross sectional information.
        /// </summary>
        /// <param name="currentType">
        ///     The KeyFamily instance
        /// </param>
        /// <returns>
        ///     true if the specified <paramref name="currentType" /> has at least some SDMX v2.0 cross sectional information.
        /// </returns>
        public static bool IsCrossSectional(KeyFamilyType currentType)
        {
            bool isCrossSectional =
                currentType.Components.Dimension.All(
                    component =>
                    component.isFrequencyDimension || component.isMeasureDimension
                    || (component.crossSectionalAttachDataSet.HasValue && component.crossSectionalAttachDataSet.Value)
                    || (component.crossSectionalAttachGroup.HasValue && component.crossSectionalAttachGroup.Value)
                    || (component.crossSectionalAttachSection.HasValue && component.crossSectionalAttachSection.Value)
                    || (component.crossSectionalAttachObservation.HasValue
                        && component.crossSectionalAttachObservation.Value));
            if (currentType.Components.Attribute.Count > 0)
            {
                isCrossSectional = isCrossSectional
                                   && currentType.Components.Attribute.All(
                                       component =>
                                       (component.crossSectionalAttachDataSet.HasValue
                                        && component.crossSectionalAttachDataSet.Value)
                                       || (component.crossSectionalAttachGroup.HasValue
                                           && component.crossSectionalAttachGroup.Value)
                                       || (component.crossSectionalAttachSection.HasValue
                                           && component.crossSectionalAttachSection.Value)
                                       || (component.crossSectionalAttachObservation.HasValue
                                           && component.crossSectionalAttachObservation.Value));
            }

            return isCrossSectional;
        }
    }
}