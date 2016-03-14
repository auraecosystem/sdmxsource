// -----------------------------------------------------------------------
// <copyright file="NameableMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Base;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Mutable.Base;

    /// <summary>
    ///     NameableMutableSuperObject class
    /// </summary>
    public class NameableMutableSuperObject : IdentifiableMutableObject, INameableMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="NameableMutableSuperObject" /> class.
        /// </summary>
        /// <param name="identifiable">The identifiable.</param>
        public NameableMutableSuperObject(INameableSuperObject identifiable)
            : base(identifiable)
        {
            // HACK This is a hack
            Descriptions = new List<ITextTypeWrapperMutableObject>();
            Names = new List<ITextTypeWrapperMutableObject>();
            if (identifiable.Descriptions != null)
            {
                foreach (var culture in identifiable.Descriptions.Keys)
                {
                    var mmean = new TextTypeWrapperMutableCore
                                    {
                                        Locale = culture.TwoLetterISOLanguageName, 
                                        Value = identifiable.Descriptions[culture]
                                    };
                    Descriptions.Add(mmean);
                }
            }

            if (identifiable.Names != null)
            {
                foreach (var cultureInfo in identifiable.Names.Keys)
                {
                    var mbean = new TextTypeWrapperMutableCore
                                    {
                                        Locale = cultureInfo.TwoLetterISOLanguageName, 
                                        Value = identifiable.Names[cultureInfo]
                                    };
                    Names.Add(mbean);
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="NameableMutableSuperObject" /> class.
        /// </summary>
        /// <param name="identifiable">The identifiable.</param>
        public NameableMutableSuperObject(INameableObject identifiable)
            : base(identifiable)
        {
            if (identifiable.Description != null)
            {
                Descriptions = new List<ITextTypeWrapperMutableObject>();
                Names = new List<ITextTypeWrapperMutableObject>();

                foreach (var textTypeWrapper in identifiable.Descriptions)
                {
                    Descriptions.Add(new TextTypeWrapperMutableCore(textTypeWrapper));
                }
            }

            if (identifiable.Name != null)
            {
                foreach (var textTypeWrapper in identifiable.Names)
                {
                    Names.Add(new TextTypeWrapperMutableCore(textTypeWrapper));
                }
            }
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="NameableMutableSuperObject" /> class.
        /// </summary>
        public NameableMutableSuperObject()
        {
            Descriptions = new List<ITextTypeWrapperMutableObject>();
            Names = new List<ITextTypeWrapperMutableObject>();
        }

        /// <summary>
        /// Gets the descriptions.
        /// </summary>
        public IList<ITextTypeWrapperMutableObject> Descriptions { get; private set; }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name
        {
            get
            {
                if (Names != null && Names.Count > 0)
                {
                    return Names[0].Value;
                }

                return null;
            }
        }

        /// <summary>
        /// Gets the names.
        /// </summary>
        public IList<ITextTypeWrapperMutableObject> Names { get; private set; }
    }
}