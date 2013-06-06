using System.IO;
using Org.Sdmxsource.Sdmx.Api.Manager.Output;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval;
using Org.Sdmxsource.Sdmx.Api.Manager.Retrieval.Rest;
using Org.Sdmxsource.Sdmx.Api.Model.Format;
using Org.Sdmxsource.Sdmx.Api.Model.Objects;
using Org.Sdmxsource.Sdmx.Api.Model.Query;

namespace Org.Sdmxsource.Sdmx.Structureparser.Manager.Rest
{
    public class RestStructureQueryManager : IRestStructureQueryManager
    {
        #region Static Fields

        private static IStructureWriterManager _structureWritingManager = new StructureWritingManager();

        private static IStructureSearchManager _structureSearchManager = new StructureSearchManager();

        #endregion

        #region Public Properties

        /// <summary>
        ///     sets the structure search manager
        /// </summary>
        public static IStructureSearchManager structureSearchManager
        {
            set
            {
                _structureSearchManager = value;
            }
        }

        #endregion

        #region Public Methods and Operators

        public void GetStructures(IRestStructureQuery query, Stream outPutStream, IStructureFormat outputFormat)
        {
            ISdmxObjects beans = _structureSearchManager.GetMaintainables(query);
            _structureWritingManager.WriteStructures(beans, outputFormat, outPutStream);
        }

        #endregion
    }
}
