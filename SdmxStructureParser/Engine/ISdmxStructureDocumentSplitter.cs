// -----------------------------------------------------------------------
// <copyright file="ISdmxStructureDocumentSplitter.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.Structureparser.Engine
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Util;

    /// <summary>
    ///     TODO: Update summary.
    /// </summary>
    public interface ISdmxStructureDocumentSplitter
    {
        /// <summary>
        ///     Splits an SDMX Structure Document into 2 documents, the first containing a structure document with all structures
        ///     that are not included in the second
        ///     (splitTypes) the second document containing all the structures in splitTypes.  Both documents will contain the same
        ///     header information.  If
        ///     there are no structures in the input document that match the split types, then the returned array will be of size
        ///     1.
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="splitTypes"></param>
        /// <returns></returns>
        IReadableDataLocation[] SplitDocument(Uri uri, params SdmxStructureType[] splitTypes);
    }
}