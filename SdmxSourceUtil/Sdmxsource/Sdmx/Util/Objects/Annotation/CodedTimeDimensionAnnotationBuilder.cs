// -----------------------------------------------------------------------
// <copyright file="CodedTimeDimensionAnnotationBuilder.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Util.Objects.Annotation
{
    using System.Globalization;

    using Org.Sdmxsource.Sdmx.Api.Exception;
    using Org.Sdmxsource.Sdmx.Api.Model.Mutable.Base;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;

    /// <summary>
    ///     The coded time dimension annotation builder.
    /// </summary>
    /// <typeparam name="TImpl">
    ///     The concrete implementation of <see cref="IAnnotationMutableObject" />
    /// </typeparam>
    public class CodedTimeDimensionAnnotationBuilder<TImpl> : IAnnotationBuilder<IMaintainableRefObject>
        where TImpl : IAnnotationMutableObject, new()
    {
        /// <summary>
        ///     Builds an <see cref="IAnnotationMutableObject" /> from the specified <paramref name="buildFrom" />
        /// </summary>
        /// <param name="buildFrom">
        ///     An Object to build the output object from
        /// </param>
        /// <returns>
        ///     The <see cref="IAnnotableMutableObject" />
        /// </returns>
        /// <exception cref="SdmxException">
        ///     - If anything goes wrong during the build process
        /// </exception>
        public IAnnotationMutableObject Build(IMaintainableRefObject buildFrom)
        {
            var impl = new TImpl
                           {
                               Title = AnnotationConstant.CodeTimeDimensionTitle, 
                               Type =
                                   string.Format(
                                       CultureInfo.InvariantCulture, 
                                       "{0}:{1}({2})", 
                                       buildFrom.AgencyId, 
                                       buildFrom.MaintainableId, 
                                       buildFrom.Version)
                           };
            impl.AddText(
                "en", 
                "The TimeDimension has coded representation. But SDMX v2.1 does not allow coded representation for TimeDimenions.");
            return impl;
        }
    }
}