// -----------------------------------------------------------------------
// <copyright file="ReferenceExamples.cs" company="EUROSTAT">
//   Date Created : 2015-05-13
//   Copyright (c) 2015 by the European   Commission, represented by Eurostat.   All rights reserved.
// 
//   Licensed under the European Union Public License (EUPL) version 1.1. 
//   If you do not accept this license, you are not allowed to make any use of this file.
// </copyright>
// -----------------------------------------------------------------------
namespace GuideTests.Chapter0
{
    using System;

    using Org.Sdmxsource.Sdmx.Api.Constants;
    using Org.Sdmxsource.Sdmx.Api.Model.Objects.Reference;
    using Org.Sdmxsource.Sdmx.Util.Objects.Reference;

    public class ReferenceExamples
    {
        public IStructureReference CreateCategorySchemeReference()
        {
            IStructureReference reference = new StructureReferenceImpl(
                "SDMX", 
                "SDMXStatMatDomainsWD1", 
                "1.0", 
                SdmxStructureEnumType.CategoryScheme);
            return reference;
        }

        public IStructureReference CreateCategorySchemeReferenceFromUrn()
        {
            Uri urn = new Uri("urn:sdmx:org.sdmx.infomodel.categoryscheme.CategoryScheme=SDMX:SDMXStatMatDomainsWD1(1.0)");
            IStructureReference reference = new StructureReferenceImpl(urn);
            return reference;
        }

        public IStructureReference CreateCategoryReference()
        {
            IStructureReference reference = new StructureReferenceImpl(
                "SDMX",
                "SDMXStatMatDomainsWD1",
                "1.0",
                SdmxStructureEnumType.Category,
                "1",
                "1");
            return reference;
        }

        public IStructureReference CreateSdmxCodelistsReference()
        {
            IStructureReference reference = new StructureReferenceImpl("SDMX", null, null, SdmxStructureEnumType.CodeList);
            return reference;
        }
    }
}