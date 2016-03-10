// -----------------------------------------------------------------------
// <copyright file="StructureMapMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Mapping
{
    using System;
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Mapping;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Mapping;

    /// <summary>
    ///     The structure map mutable core.
    /// </summary>
    [Serializable]
    public class StructureMapMutableCore : SchemeMapMutableCore, IStructureMapMutableObject
    {
        /// <summary>
        ///     The components.
        /// </summary>
        private readonly IList<IComponentMapMutableObject> _components;

        /// <summary>
        ///     The extension.
        /// </summary>
        private bool _extension;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureMapMutableCore" /> class.
        /// </summary>
        public StructureMapMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.StructureMap))
        {
            this._components = new List<IComponentMapMutableObject>();
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructureMapMutableCore" /> class.
        /// </summary>
        /// <param name="objTarget">
        ///     The obj target.
        /// </param>
        public StructureMapMutableCore(IStructureMapObject objTarget)
            : base(objTarget)
        {
            this._components = new List<IComponentMapMutableObject>();
            this._extension = objTarget.Extension;

            // create mutable list of component maps
            if (objTarget.Components != null)
            {
                foreach (IComponentMapObject componentMapObject in objTarget.Components)
                {
                    this.AddComponent(new ComponentMapMutableCore(componentMapObject));
                }
            }
        }

        /// <summary>
        ///     Gets the components.
        /// </summary>
        public IList<IComponentMapMutableObject> Components
        {
            get
            {
                return this._components;
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating whether extension.
        /// </summary>
        public bool Extension
        {
            get
            {
                return this._extension;
            }

            set
            {
                this._extension = value;
            }
        }

        /// <summary>
        ///     The add component.
        /// </summary>
        /// <param name="component">
        ///     The component.
        /// </param>
        public void AddComponent(IComponentMapMutableObject component)
        {
            this._components.Add(component);
        }

        // has Component Map objTarget
    }
}