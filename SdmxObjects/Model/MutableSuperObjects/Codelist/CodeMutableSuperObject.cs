// -----------------------------------------------------------------------
// <copyright file="CodeMutableSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Codelist
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.MutableSuperObjects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.MutableSuperObjects.Base;

    /// <summary>
    ///     CodeMutableSuperObject class
    /// </summary>
    public class CodeMutableSuperObject : ItemMutableSuperObject<CodelistMutableSuperObject, ICodelistSuperObject>, 
                                          ICodeMutableSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CodeMutableSuperObject" /> class.
        /// </summary>
        /// <param name="codelist">The codelist.</param>
        /// <param name="code">The code.</param>
        /// <param name="parent">The parent.</param>
        public CodeMutableSuperObject(
            CodelistMutableSuperObject codelist, 
            ICodeSuperObject code, 
            CodeMutableSuperObject parent)
            : base(codelist, code)
        {
            if (code.HasChildren())
            {
                Children = new List<ICodeMutableSuperObject>();

                foreach (var codeSuperObject in code.Children)
                {
                    Children.Add(new CodeMutableSuperObject(codelist, codeSuperObject, this));
                }
            }

            Parent = parent;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CodeMutableSuperObject" /> class.
        /// </summary>
        public CodeMutableSuperObject()
        {
        }

        /// <summary>
        /// Gets the children.
        /// </summary>
        public IList<ICodeMutableSuperObject> Children { get; private set; }

        /// <summary>
        /// Gets or sets the parent.
        /// </summary>
        public ICodeMutableSuperObject Parent { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        public string Value { get; set; }
    }
}