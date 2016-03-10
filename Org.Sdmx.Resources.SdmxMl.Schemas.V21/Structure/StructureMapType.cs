// -----------------------------------------------------------------------
// <copyright file="StructureMapType.cs" company="EUROSTAT">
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
namespace Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure
{
    using System.Collections.Generic;
    using System.Xml.Linq;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Message;

    using Xml.Schema.Linq;

    /// <summary>
    ///     <para>
    ///         StructureMapType defines the structure for mapping components of one structure to components of another
    ///         structure. A structure may be referenced directly meaning the map applies wherever the structure is used, or it
    ///         may be a reference via a structure usage meaning the map only applies within the context of that usage. Using
    ///         the related structures, one can make extrapolations between maps. For example, if key families, A, B, and C,
    ///         are all grouped in a related structures container, then a map from key family A to C and a map from key family
    ///         B to C could be used to infer a relation between key family A to C.
    ///     </para>
    ///     <para>
    ///         Regular expression: (Annotations?, Name+, Description*, Source, Target, ComponentMap)
    ///     </para>
    /// </summary>
    public partial class StructureMapType
    {
        /// <summary>
        /// The _component maps
        /// </summary>
        private XTypedList<ComponentMapType> _componentMaps;

        /// <summary>
        /// Gets or sets the component map types.
        /// </summary>
        /// <value>
        /// The component map types.
        /// </value>
        public IList<ComponentMapType> ComponentMapTypes
        {
            get
            {
                if (this._componentMaps == null)
                {
                    this._componentMaps = new XTypedList<ComponentMapType>(
                        this, 
                        LinqToXsdTypeManager.Instance, 
                        XName.Get("ComponentMap", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/structure"));
                }

                return this._componentMaps;
            }

            set
            {
                if (value == null)
                {
                    this._componentMaps = null;
                }
                else
                {
                    if (this._componentMaps == null)
                    {
                        this._componentMaps = XTypedList<ComponentMapType>.Initialize(
                            this, 
                            LinqToXsdTypeManager.Instance, 
                            value, 
                            XName.Get("ComponentMap", "http://www.sdmx.org/resources/sdmxml/schemas/v2_1/structure"));
                    }
                    else
                    {
                        XTypedServices.SetList(this._componentMaps, value);
                    }
                }
            }
        }
    }
}