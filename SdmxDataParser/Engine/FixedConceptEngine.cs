// -----------------------------------------------------------------------
// <copyright file="FixedConceptEngine.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.Sdmx.DataParser.Engine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Org.Sdmxsource.Sdmx.Api.Engine;
    using Org.Sdmxsource.Sdmx.Api.Model.Data;
    using Org.Sdmxsource.Sdmx.SdmxObjects.Model.Data;

    /// <summary>
    ///     The fixed concept engine.
    /// </summary>
    public class FixedConceptEngine : IFixedConceptEngine
    {
        /// <summary>
        ///     Gets the fixed concepts.
        /// </summary>
        /// <param name="dre">The data reader engine</param>
        /// <param name="includeObs">The include observation</param>
        /// <param name="includeAttributes">The include attributes</param>
        /// <returns>
        ///     The list of key values
        /// </returns>
        public IList<IKeyValue> GetFixedConcepts(IDataReaderEngine dre, bool includeObs, bool includeAttributes)
        {
            dre.Reset();
            var conceptMap = new Dictionary<string, string>(StringComparer.Ordinal);
            var skipConcepts = new HashSet<string>(StringComparer.Ordinal);

            while (dre.MoveNextKeyable())
            {
                var key = dre.CurrentKey;
                if (includeAttributes)
                {
                    ProcessKeyValues(key.Attributes, conceptMap, skipConcepts);
                }

                ProcessKeyValues(key.Key, conceptMap, skipConcepts);
                if (includeObs)
                {
                    while (dre.MoveNextObservation())
                    {
                        var obs = dre.CurrentObservation;
                        if (includeAttributes)
                        {
                            ProcessKeyValues(obs.Attributes, conceptMap, skipConcepts);
                        }

                        if (obs.CrossSection)
                        {
                            ProcessKeyValue(obs.CrossSectionalValue, conceptMap, skipConcepts);
                        }
                    }
                }
            }

            var fixedKeyValues = new List<IKeyValue>(conceptMap.Select(pair => new KeyValueImpl(pair.Value, pair.Key)));
            return fixedKeyValues;
        }

        /// <summary>
        ///     Processes the key value.
        /// </summary>
        /// <param name="keyValue">The key value.</param>
        /// <param name="conceptMap">The concept map.</param>
        /// <param name="skipConcepts">The skip concepts.</param>
        private static void ProcessKeyValue(
            IKeyValue keyValue, 
            IDictionary<string, string> conceptMap, 
            ISet<string> skipConcepts)
        {
            string currentConcept = keyValue.Concept;
            if (skipConcepts.Contains(currentConcept))
            {
                return;
            }

            string value;
            if (!conceptMap.TryGetValue(currentConcept, out value))
            {
                conceptMap.Add(currentConcept, keyValue.Code);
            }
            else if (!value.Equals(keyValue.Code))
            {
                conceptMap.Remove(currentConcept);
                skipConcepts.Add(currentConcept);
            }
        }

        /// <summary>
        ///     Processes the key values.
        /// </summary>
        /// <param name="keyValues">The key values.</param>
        /// <param name="conceptMap">The concept map.</param>
        /// <param name="skipConcepts">The skip concepts.</param>
        private static void ProcessKeyValues(
            IEnumerable<IKeyValue> keyValues, 
            IDictionary<string, string> conceptMap, 
            ISet<string> skipConcepts)
        {
            foreach (var keyValue in keyValues)
            {
                ProcessKeyValue(keyValue, conceptMap, skipConcepts);
            }
        }
    }
}