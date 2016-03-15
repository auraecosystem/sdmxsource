// -----------------------------------------------------------------------
// <copyright file="Deanonymize.cs" company="EUROSTAT">
//   Date Created : 2016-03-15
//   Copyright (c) 2012, 2016 by the European Union. 
//     All rights reserved. This program and the accompanying materials are made
//    available under the terms of the GNU Lesser General Public License v 3.0
//    which accompanies this distribution, and is available at
//    http://www.gnu.org/licenses/lgpl.html
//     This file is part of XObjects.
//     XObjects is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Lesser General Public License as published by
//     the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//     XObjects is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Lesser General Public License for more details.
//     You should have received a copy of the GNU Lesser General Public License
//     along with XObjects.  If not, see <http://www.gnu.org/licenses/>.
//     Contributors:
//     Metadata Technology - initial API and implementation
// </copyright>
// -----------------------------------------------------------------------
namespace Xml.Fxt
{
    using System.Collections.Generic;
    using System.Xml;
    using System.Xml.Schema;

    // Lazy transformation object
    public class ExtractType : IFxtTransformation
    {
        internal XmlSchemaElement element;

        public void Run()
        {
            element.SchemaType.Name = element.Name;
            element.XmlSchema().Add(element.SchemaType);
            element.SchemaType = null;
            element.SchemaTypeName = new XmlQualifiedName(element.Name, element.XmlSchema().TargetNamespace);
        }
    }

    // Mark extracted types this way
    public class ExtractTypeAnnotation : FxtXAnnotation
    {
    }

    public static class FxtDeanonymize
    {
        public static IEnumerable<IFxtTransformation> Deanonymize(
            this XmlSchemaSet schemas, 

            // the schemas to transform
            FxtScope scope, 

            // affected abstractions
            bool strict, 

            // be strict about de-anonymization
            FxtLog log // log transformations and analyses
            )
        {
            // Determine potential ambiguity of local element names
            var recurrence = new Dictionary<string, int>();
            foreach (var el in schemas.LocalXsdElements())
            {
                if (el.SchemaType != null && el.SchemaType is XmlSchemaComplexType)
                {
                    if (!recurrence.ContainsKey(el.Name))
                    {
                        recurrence.Add(el.Name, 1);
                    }
                    else
                    {
                        recurrence[el.Name]++;
                    }
                }
            }

            foreach (var el in schemas.LocalXsdElements())
            {
                // Test whether element is affected
                if (el.SchemaType != null && el.SchemaType is XmlSchemaComplexType && scope.Test(el))
                {
                    // Determine name of new type
                    var qname = new XmlQualifiedName(el.Name, el.XmlSchema().TargetNamespace);

                    // Check for name clashes
                    if (schemas.DefinesXsdType(qname) || recurrence[el.Name] > 1)
                    {
                        if (!strict)
                        {
                            continue; // Skip this candidate
                        }
                        else
                        {
                            throw new FxtTypeClashException(qname);
                        }
                    }

                    // Build and yield transformation
                    var trafo = new ExtractType();
                    trafo.element = el;
                    log.AtType(qname).Add(new ExtractTypeAnnotation());
                    yield return trafo;
                }
            }
        }
    }
}