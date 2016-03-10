// -----------------------------------------------------------------------
// <copyright file="XmlEmbededResourceResolver.cs" company="EUROSTAT">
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
namespace Org.Sdmxsource.XmlHelper
{
    using System;
    using System.IO;
    using System.Net;
    using System.Reflection;
    using System.Xml;

    /// <summary>
    ///     The xml embeded resource resolver.
    /// </summary>
    public class XmlEmbededResourceResolver : XmlUrlResolver
    {
        /// <summary>
        ///     The root path
        /// </summary>
        private readonly string _rootDir;

        /// <summary>
        ///     Initializes a new instance of the <see cref="XmlEmbededResourceResolver" /> class.
        /// </summary>
        /// <param name="rootDir">
        ///     The root namespace for "res://" type Uri
        /// </param>
        public XmlEmbededResourceResolver(string rootDir)
        {
            this._rootDir = rootDir;
        }

        /// <summary>
        ///     When overridden in a derived class, sets the credentials used to authenticate Web requests.
        /// </summary>
        /// <returns>
        ///     An <see cref="T:System.Net.ICredentials" /> object. If this property is not set, the value defaults to null;
        ///     that is, the XmlResolver has no user credentials.
        /// </returns>
        public override ICredentials Credentials
        {
            set
            {
                throw new NotImplementedException("Credentials is not implemented");
            }
        }

        /// <summary>
        ///     When overridden in a derived class, maps a URI to an object containing the actual resource.
        /// </summary>
        /// <returns>
        ///     A System.IO.Stream object or null if a type other than stream is specified.
        /// </returns>
        /// <param name="absoluteUri">
        ///     The URI returned from <see cref="M:System.Xml.XmlResolver.ResolveUri(System.Uri,System.String)" /> .
        /// </param>
        /// <param name="role">
        ///     The current version1 does not use this parameter when resolving URIs. This is provided for future extensibility
        ///     purposes. For example, this can be mapped to the xlink:role and used as an implementation specific argument in
        ///     other scenarios.
        /// </param>
        /// <param name="returnObject">
        ///     The type of object to return. The current version1 only returns System.IO.Stream objects.
        /// </param>
        /// <exception cref="T:System.Xml.XmlException">
        ///     <paramref name="returnObject" />
        ///     is not a Stream type.
        /// </exception>
        /// <exception cref="T:System.UriFormatException">
        ///     The specified URI is not an absolute URI.
        /// </exception>
        /// <exception cref="T:System.ArgumentNullException">
        ///     <paramref name="absoluteUri" />
        ///     is null.
        /// </exception>
        /// <exception cref="T:System.Exception">
        ///     There is a runtime error (for example, an interrupted server connection).
        /// </exception>
        public override object GetEntity(Uri absoluteUri, string role, Type returnObject)
        {
            if (absoluteUri == null)
            {
                throw new ArgumentNullException("absoluteUri");
            }

            Stream stream;

            ////Console.WriteLine("Attempting to retrieve: {0}", absoluteUri);
            switch (absoluteUri.Scheme)
            {
                case "res":

                    try
                    {
                        Assembly assembly = Assembly.GetExecutingAssembly();
                        string resourceName = absoluteUri.AbsolutePath;
                        if (resourceName.StartsWith("/", StringComparison.Ordinal))
                        {
                            resourceName = resourceName.Substring(1);
                        }

                        resourceName = string.Format("{0}.{1}", this._rootDir, resourceName);
                        stream = assembly.GetManifestResourceStream(resourceName);
                    }
                    catch (Exception e)
                    {
                        Console.Out.WriteLine(e.ToString());
                        throw;
                    }

                    return stream;

                default:

                    // Handle file:// and http:// 
                    // requests from the XmlUrlResolver base class
                    stream = (Stream)base.GetEntity(absoluteUri, role, returnObject);
                    return stream;
            }
        }
    }
}