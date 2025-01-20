// -----------------------------------------------------------------------
// <copyright file="AvailabilityQueryWriterManagerImpl.cs" company="EUROSTAT">
//   Date Created : 2025-01-09
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of SdmxAPI.
//     SdmxAPI is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     SdmxAPI is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with SdmxAPI.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Org.Sdmxsource.Sdmx.Querybuilder.Manager.Common
{
    using System;
    using System.Linq;
    using Org.Sdmxsource.Sdmx.Api.Builder.Common;
    using Org.Sdmxsource.Sdmx.Api.Factory.Common;
    using Org.Sdmxsource.Sdmx.Api.Manager.Query.Common;
    using Org.Sdmxsource.Sdmx.Api.Model.Format;
    using Org.Sdmxsource.Sdmx.Api.Model.Query;


    /// <summary> 
    /// Checks each <see cref="IAvailabilityQueryWriterFactory"/> registered to the Spring objects framework asking each one in turn to obtain a query writer.  
    /// The first <see cref="IAvailabilityQueryWriterFactory"/> to respond with a not null value, will be used. 
    /// </summary> 
    public class AvailabilityQueryWriterManager : IAvailabilityQueryWriterManager
    {
        private readonly IAvailabilityQueryWriterFactory[] _availabilityQueryWriterFactories;

        public AvailabilityQueryWriterManager(params IAvailabilityQueryWriterFactory[] availabilityQueryWriterFactories)
        {
            _availabilityQueryWriterFactories = availabilityQueryWriterFactories ?? throw new ArgumentNullException(nameof(availabilityQueryWriterFactories));
            if (!availabilityQueryWriterFactories.Any())
            {
                throw new ArgumentException("Empty availability query common factories");
            }
        }

        public void WriteAvailabilityQuery<T>(IAvailableConstraintQueryWithComponentFilters dataQuery, IAvailabilityQueryWithWriterFormat<T> availabilityQueryFormat)
        {
            IAvailabilityQueryWriter availabilityQueryWriter = _availabilityQueryWriterFactories
                 .Select(factory => factory.GetAvailabilityQueryWriter(availabilityQueryFormat))
                 .Where(writer => writer != null)
                 .FirstOrDefault() ?? throw new NotImplementedException($"Unsupported data query format: {availabilityQueryFormat}");

            availabilityQueryWriter.WriteAvailabilityQuery(dataQuery);
        }

    }
}