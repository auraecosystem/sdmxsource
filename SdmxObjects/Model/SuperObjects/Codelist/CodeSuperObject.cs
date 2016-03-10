// -----------------------------------------------------------------------
// <copyright file="CodeSuperObject.cs" company="EUROSTAT">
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
namespace Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Codelist
{
    using System.Collections.Generic;

    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Codelist;
    using Org.Sdmxsource.Sdmx.Api.Model.SuperObjects.Codelist;
    using Org.SdmxSource.Sdmx.SdmxObjects.Model.SuperObjects.Base;

    /// <summary>
    ///     CodeSuperObject
    /// </summary>
    public class CodeSuperObject : ItemSuperObject<ICodelistSuperObject>, ICodeSuperObject
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CodeSuperObject" /> class.
        /// </summary>
        /// <param name="codelist">The codelist.</param>
        /// <param name="code">The code.</param>
        /// <param name="codeChildMap">The code child map.</param>
        /// <param name="parent">The parent.</param>
        public CodeSuperObject(
            ICodelistSuperObject codelist, 
            ICode code, 
            Dictionary<ICode, List<ICode>> codeChildMap, 
            ICodeSuperObject parent)
            : base(code, codelist)
        {
            List<ICode> childCodes;
            codeChildMap.TryGetValue(code, out childCodes);
            Children = new List<ICodeSuperObject>();
            if (childCodes != null)
            {
                foreach (var childCode in childCodes)
                {
                    var child = new CodeSuperObject(codelist, childCode, codeChildMap, this);
                    Children.Add(child);
                }
            }

            this.Parent = parent;
        }

        public ICode BuiltFrom
        {
            get
            {
                return (ICode)base.BuiltFrom;
            }
        }

        public IList<ICodeSuperObject> Children { get; private set; }

        public ICodeSuperObject Parent { get; private set; }

        public bool HasChildren()
        {
            return this.Children != null && this.Children.Count > 0;
        }

        public bool HasParent()
        {
            return this.Parent != null;
        }
    }
}