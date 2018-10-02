namespace Org.Sdmxsource.Sdmx.Structureparser.Factory
{
    using System;
    using System.IO;
    using System.Security;
    using System.Xml;

    using Api.Builder;
    using Api.Constants;
    using Api.Exception;
    using Api.Factory;
    using Api.Model.Objects;
    using Api.Util;

    using Builder.SdmxObjects;

    using log4net;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using SdmxObjects.Model;

    using Util.Sdmx;

    /// <inheritdoc />
    /// <summary>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <seealso cref="T:Org.Sdmxsource.Sdmx.Api.Factory.IStructureParserFactory" />
    internal class SdmxJsonStructureParserFactoryV1WS<T> : IStructureParserFactory where T : class, IBuilder<ISdmxObjects, JObject>
    {
        /// <summary>
        ///     The log.
        /// </summary>
        private static readonly ILog _log = LogManager.GetLogger(typeof(SdmxJsonStructureParserFactoryV1WS<T>));

        /// <summary>
        ///     The sdmx objects builder.
        /// </summary>
        private readonly T _sdmxBeansJsonBuilder;

        /// <summary>
        ///     If set to a value other than <see cref="SdmxSchemaEnumType.Null" />, this SDMX schema will be assumed for all input
        /// </summary>
        private readonly SdmxSchemaEnumType _sdmxSchema;

        ///// <summary>
        /////     Initializes a new instance of the <see cref="SdmxJsonStructureParserFactory" /> class.
        ///// </summary>
        //public SdmxJsonStructureParserFactory()
        //    : this(null, null)
        //{
        //}

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxJsonStructureParserFactory" /> class.
        /// </summary>
        /// <param name="sdmxBeansJsonBuilder">The SDMX beans builder.</param>
        public SdmxJsonStructureParserFactoryV1WS(
            T sdmxBeansJsonBuilder)
            : this(sdmxBeansJsonBuilder, null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SdmxJsonStructureParserFactory" /> class.
        /// </summary>
        /// <param name="sdmxBeansJsonBuilder">The SDMX beans builder.</param>
        /// <param name="sdmxStructureJsonFormat">The SDMX Structure Json Format.</param>
        public SdmxJsonStructureParserFactoryV1WS(
            T sdmxBeansJsonBuilder,
            SdmxStructureJsonFormat sdmxStructureJsonFormat)
        {
            this._sdmxSchema = SdmxSchemaEnumType.Json;
            if (sdmxBeansJsonBuilder == null)
            {
                if (sdmxStructureJsonFormat.SdmxOutputFormat.EnumType == StructureOutputFormatEnumType.Json)
                {
                    this._sdmxBeansJsonBuilder = (new SdmxObjectsJsonBuilder(sdmxStructureJsonFormat)) as T;
                }
                else
                {
                    this._sdmxBeansJsonBuilder = (new SdmxObjectsJsonV1Builder(sdmxStructureJsonFormat)) as T;
                }

            }
            else
            {
                this._sdmxBeansJsonBuilder = sdmxBeansJsonBuilder;
            }
        }

        /// <summary>
        /// Returns the <see cref="ISdmxObjects" />.
        /// </summary>
        /// <param name="dataLocation">The data location.</param>
        /// <returns>The <see cref="ISdmxObjects" />.</returns>
        /// <exception cref="SdmxException">
        /// Error while attempting to process SDMX-Json Structure file
        /// </exception>
        /// <exception cref="ArgumentNullException"><paramref name="dataLocation"/> is <see langword="null" />.</exception>
        /// <exception cref="SecurityException">The <see cref="T:System.Xml.XmlReader" /> does not have sufficient permissions to access the location of the XML data.</exception>
        /// <exception cref="SdmxSyntaxException">Can not get Scheme Version from SDMX message.  Unable to determine structure type from Namespaces- please ensure this is a valid SDMX document</exception>
        /// <exception cref="XmlException">An error occurred while parsing the XML. </exception>
        /// <exception cref="SdmxException">
        /// Error while attempting to process SDMX-Json Structure file
        /// or
        /// Error while attempting to process SDMX-Json Structure file
        /// </exception>
        public ISdmxObjects GetSdmxObjects(IReadableDataLocation dataLocation)
        {
            if (dataLocation == null)
            {
                throw new ArgumentNullException("dataLocation");
            }

            SdmxSchema schemaVersion =
                SdmxSchema.GetFromEnum(
                    this._sdmxSchema == SdmxSchemaEnumType.Null
                        ? SdmxMessageUtil.GetSchemaVersion(dataLocation)
                        : this._sdmxSchema);

            _log.Debug("Schema Version : " + schemaVersion.EnumType);

            if (schemaVersion.EnumType == SdmxSchemaEnumType.Edi)
            {
                return null;
            }

            if (schemaVersion.EnumType == SdmxSchemaEnumType.Json)
            {
                try
                {
                    using (StreamReader sr = new StreamReader(dataLocation.InputStream))
                    using (JsonTextReader reader = new JsonTextReader(sr))
                    {
                        return this.ParseSdmxJsonStructureMessage((JObject)JToken.ReadFrom(reader));
                    }
                }
                catch (JsonException e)
                {
                    throw new SdmxException("Error while attempting to process SDMX-Json Structure file", e);
                }
                catch (IOException e)
                {
                    throw new SdmxException("Error while attempting to process SDMX-Json Structure file", e);
                }
            }

            return null;
        }

        /// <summary>
        /// Parses the SDMX json structure message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <returns>The <see cref="ISdmxObjects"/></returns>
        private ISdmxObjects ParseSdmxJsonStructureMessage(JObject message)
        {
            return this._sdmxBeansJsonBuilder.Build(message);
        }
    }
}