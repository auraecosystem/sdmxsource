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

        private readonly IStructureWriterManager _structureWritingManager;// = new StructureWritingManager();

        private readonly IStructureSearchManager _structureSearchManager;// = new StructureSearchManager();

        #endregion

        #region Public Properties

        /// <summary>
        ///     sets the structure search manager
        /// </summary>
        //public IStructureSearchManager structureSearchManager
        //{
        //    set
        //    {
        //        _structureSearchManager = value;
        //    }
        //}

        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="RestStructureQueryManager"/> class.
        /// </summary>
        /// <param name="structureWritingManager">
        /// The structure writer manager.
        /// </param>
        /// /// <param name="structureSearchManager">
        /// The structure search manager.
        /// </param>
        public RestStructureQueryManager(IStructureWriterManager structureWritingManager, IStructureSearchManager structureSearchManager)
        {
            _structureWritingManager = structureWritingManager;
            _structureSearchManager = structureSearchManager;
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
