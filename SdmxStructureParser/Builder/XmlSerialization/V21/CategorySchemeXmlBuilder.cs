// -----------------------------------------------------------------------
// <copyright file="CategorySchemeXmlBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21
{
    using System.Collections.Generic;

    using Org.Sdmx.Resources.SdmxMl.Schemas.V21.Structure;
    using Org.Sdmxsource.Sdmx.Api.Builder;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.CategoryScheme;
    using Org.Sdmxsource.Sdmx.Structureparser.Builder.XmlSerialization.V21.Assemblers;

    /// <summary>
    ///     The category scheme xml bean builder.
    /// </summary>
    public class CategorySchemeXmlBuilder : ItemSchemeAssembler, IBuilder<CategorySchemeType, ICategorySchemeObject>
    {
        /// <summary>
        ///     The category bean assembler bean.
        /// </summary>
        private readonly CategoryAssembler _categoryAssemblerBean = new CategoryAssembler();

        /// <summary>
        ///     The build.
        /// </summary>
        /// <param name="buildFrom">
        ///     The build from.
        /// </param>
        /// <returns>
        ///     The <see cref="CategorySchemeType" />.
        /// </returns>
        public virtual CategorySchemeType Build(ICategorySchemeObject buildFrom)
        {
            // Create outgoing build
            var builtObj = new CategorySchemeType();

            // Populate it from inherited super
            this.AssembleItemScheme(builtObj, buildFrom);

            // Populate it using this class's specifics
            foreach (ICategoryObject eachCat in buildFrom.Items)
            {
                var newCat = new Category();
                builtObj.Item.Add(newCat);
                this._categoryAssemblerBean.Assemble(newCat.Content, eachCat);
                this.AssembleChildCategories(newCat.Content, eachCat);
            }

            return builtObj;
        }

        /// <summary>
        ///     Recursively pickup and assemble child Categories of Categories
        /// </summary>
        /// <param name="catType">
        ///     parent destination Category xml bean
        /// </param>
        /// <param name="catBean">
        ///     parent source Category bean
        /// </param>
        private void AssembleChildCategories(CategoryType catType, ICategoryObject catBean)
        {
            var stack = new Stack<KeyValuePair<CategoryType, ICategoryObject>>();
            stack.Push(new KeyValuePair<CategoryType, ICategoryObject>(catType, catBean));

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                catType = current.Key;
                catBean = current.Value;
                foreach (ICategoryObject eachCat in catBean.Items)
                {
                    var newCat = new Category();
                    catType.Item.Add(newCat);
                    this._categoryAssemblerBean.Assemble(newCat.Content, eachCat);
                    stack.Push(new KeyValuePair<CategoryType, ICategoryObject>(newCat.Content, eachCat));

                    ////this.AssembleChildCategories(newCat, eachCat);
                }
            }
        }
    }
}