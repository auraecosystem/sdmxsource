// -----------------------------------------------------------------------
// <copyright file="Base.cs" company="EUROSTAT">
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
    using System;
    using System.Collections.Generic;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Schema;

    public class FxtScope
    {
        public bool Test(XmlSchemaElement el)
        {
            return true;
        }

        public bool Test(XmlSchemaAttribute at)
        {
            return true;
        }

        public bool Test(XmlSchemaType ty)
        {
            return true;
        }
    }

    public class FxtLog
    {
        private readonly Dictionary<XmlQualifiedName, List<FxtAnnotation>> aAttributes =
            new Dictionary<XmlQualifiedName, List<FxtAnnotation>>();

        private readonly Dictionary<XmlQualifiedName, List<FxtAnnotation>> aElements =
            new Dictionary<XmlQualifiedName, List<FxtAnnotation>>();

        private readonly Dictionary<XmlSchemaObject, List<FxtAnnotation>> aObjects =
            new Dictionary<XmlSchemaObject, List<FxtAnnotation>>();

        private readonly Dictionary<XmlQualifiedName, List<FxtAnnotation>> aTypes =
            new Dictionary<XmlQualifiedName, List<FxtAnnotation>>();

        public List<FxtAnnotation> AtAttribute(XmlQualifiedName n)
        {
            if (!aAttributes.ContainsKey(n))
            {
                aAttributes.Add(n, new List<FxtAnnotation>());
            }

            return aAttributes[n];
        }

        public List<FxtAnnotation> AtElement(XmlQualifiedName n)
        {
            if (!aElements.ContainsKey(n))
            {
                aElements.Add(n, new List<FxtAnnotation>());
            }

            return aElements[n];
        }

        public List<FxtAnnotation> AtObject(XmlSchemaObject o)
        {
            if (!aObjects.ContainsKey(o))
            {
                aObjects.Add(o, new List<FxtAnnotation>());
            }

            return aObjects[o];
        }

        public List<FxtAnnotation> AtType(XmlQualifiedName n)
        {
            if (!aTypes.ContainsKey(n))
            {
                aTypes.Add(n, new List<FxtAnnotation>());
            }

            return aTypes[n];
        }
    }

    public interface IFxtTransformation
    {
        void Run();
    }

    public class FxtException : Exception
    {
        public FxtException()
        {
        }

        public FxtException(string msg)
            : base(msg)
        {
        }
    }

    public class FxtInterpreterException : FxtException
    {
        public FxtInterpreterException(string msg)
            : base(msg)
        {
        }
    }

    public class FxtTypeClashException : FxtException
    {
        public FxtTypeClashException(XmlQualifiedName name)
        {
        }
    }

    public class FxtElementClashException : FxtException
    {
        public FxtElementClashException(XmlQualifiedName name)
        {
        }
    }

    public class FxtAttributeClashException : FxtException
    {
        public FxtAttributeClashException(XmlQualifiedName name)
        {
        }
    }

    public abstract class FxtAnnotation
    {
    }

    public abstract class FxtXAnnotation : FxtAnnotation
    {
    }

    public abstract class FxtOAnnotation : FxtAnnotation
    {
    }

    public delegate void interpreter(XmlSchemaSet schemas, XElement trafo, FxtLog log, List<IFxtTransformation> trafos);

    public static class FxtInterpreter
    {
        internal static FxtException ex = new FxtInterpreterException("Requested Xsd transformation not understood.");

        internal static XNamespace FxtNs = "http://www.microsoft.com/FXT";

        public static FxtLog Run(XmlSchemaSet schemas, XElement trafo, interpreter i)
        {
            var trafos = new List<IFxtTransformation>();
            var log = new FxtLog();

            // Compile if necessary
            if (!schemas.IsCompiled)
            {
                schemas.Compile();
            }

            if (trafo == null)
            {
                return log;
            }

            // Interpret trafo
            i(schemas, trafo, log, trafos);

            // Execute trafos
            foreach (var x in trafos)
            {
                x.Run();
            }

            // Re-compile
            foreach (var x in schemas.XmlSchemas())
            {
                schemas.Reprocess(x);
            }

            schemas.Compile();
            return log;
        }
    }
}