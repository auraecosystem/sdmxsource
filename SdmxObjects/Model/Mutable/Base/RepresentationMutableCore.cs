// -----------------------------------------------------------------------
// <copyright file="RepresentationMutableCore.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     The representation mutable core.
    /// </summary>
    [Serializable]
    public class RepresentationMutableCore : MutableCore, IRepresentationMutableObject
    {
        /// <summary>
        ///     The representation ref.
        /// </summary>
        private IStructureReference representationRef;

        /// <summary>
        ///     The text format.
        /// </summary>
        private ITextFormatMutableObject textFormat;

        /// <summary>
        ///     Initializes a new instance of the <see cref="RepresentationMutableCore" /> class.
        /// </summary>
        public RepresentationMutableCore()
            : base(SdmxStructureType.GetFromEnum(SdmxStructureEnumType.LocalRepresentation))
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="RepresentationMutableCore" /> class.
        /// </summary>
        /// <param name="representation">
        ///     The representation.
        /// </param>
        public RepresentationMutableCore(IRepresentation representation)
            : base(representation)
        {
            if (representation.TextFormat != null)
            {
                this.textFormat = new TextFormatMutableCore(representation.TextFormat);
            }

            if (representation.Representation != null)
            {
                this.representationRef = representation.Representation.CreateMutableInstance();
            }
        }

        /// <summary>
        ///     Gets or sets the representation.
        /// </summary>
        public virtual IStructureReference Representation
        {
            get
            {
                return this.representationRef;
            }

            set
            {
                this.representationRef = value;
            }
        }

        /// <summary>
        ///     Gets or sets the text format.
        /// </summary>
        public virtual ITextFormatMutableObject TextFormat
        {
            get
            {
                return this.textFormat;
            }

            set
            {
                this.textFormat = value;
            }
        }
    }
}