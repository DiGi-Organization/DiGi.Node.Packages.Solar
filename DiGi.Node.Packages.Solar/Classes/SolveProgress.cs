using DiGi.GIS.PostgreSQL.Solar.Classes;
using DiGi.Node.Runtime.Interfaces;
using System;
using System.Globalization;

namespace DiGi.Node.Packages.Solar.Classes
{
    /// <summary>
    /// Passes the progress of the solve on to the job. The engine reports once before the first batch, with the buildings that need nothing, and once after each batch.
    /// </summary>
    internal sealed class SolveProgress : IProgress<long>
    {
        private readonly int buildingBatchSize;
        private readonly int buildingCount;
        private readonly int buildingCountMax;
        private readonly INodeStepContext nodeStepContext;
        private int batch;
        private long batchCount;
        private long total;

        /// <summary>
        /// Initializes a new instance of the <see cref="SolveProgress"/> class.
        /// </summary>
        /// <param name="nodeStepContext">The job.</param>
        /// <param name="buildingCount">The number of buildings in the tile.</param>
        /// <param name="buildingSolarRadiationSolveOptions">The options of the solve.</param>
        public SolveProgress(INodeStepContext nodeStepContext, int buildingCount, BuildingSolarRadiationSolveOptions buildingSolarRadiationSolveOptions)
        {
            this.nodeStepContext = nodeStepContext;
            this.buildingCount = buildingCount;
            buildingBatchSize = buildingSolarRadiationSolveOptions.BuildingBatchSize;
            buildingCountMax = buildingSolarRadiationSolveOptions.BuildingCountMax ?? int.MaxValue;
        }

        /// <inheritdoc/>
        public void Report(long value)
        {
            if (batch == 0)
            {
                long pendingCount = Math.Min(buildingCount - value, buildingCountMax);
                total = value + pendingCount;
                batchCount = (pendingCount + buildingBatchSize - 1) / buildingBatchSize;
            }

            // The batch that runs now; after the last one, the last one. A job has one tile.
            batch++;
            nodeStepContext.Report(value, total, string.Create(CultureInfo.InvariantCulture, $"Tile 1/1, batch {Math.Min(batch, batchCount)}/{batchCount}"));
        }
    }
}
