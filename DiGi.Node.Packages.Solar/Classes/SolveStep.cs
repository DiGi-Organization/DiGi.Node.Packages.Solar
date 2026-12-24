using DiGi.EPW.Classes;
using DiGi.GIS.PostgreSQL.Solar;
using DiGi.GIS.PostgreSQL.Solar.Classes;
using DiGi.Node.Runtime.Classes;
using DiGi.Node.Runtime.Interfaces;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Packages.Solar.Classes
{
    /// <summary>
    /// Solves the solar radiation of the buildings of one tile. The solve is the one of DiGi.GIS.PostgreSQL.Solar, which the server and the GIS tray use too; this class only connects it to the job.
    /// </summary>
    public class SolveStep : INodeStep
    {
        /// <inheritdoc/>
        public async Task<NodeStepResult> ExecuteAsync(INodeStepContext nodeStepContext)
        {
            CancellationToken cancellationToken = nodeStepContext.CancellationToken;
            Stopwatch stopwatch = Stopwatch.StartNew();

            if (Create.BuildingSolarRadiationSolveOptions(nodeStepContext.ParametersJson) is not BuildingSolarRadiationSolveOptions buildingSolarRadiationSolveOptions)
            {
                return NodeStepResult.Failed("The parameters are not valid.");
            }

            if (!nodeStepContext.Inputs.TryGetValue("tile", out INodeStepInput? nodeStepInput_Tile) || await nodeStepInput_Tile.SingleAsync<BuildingSolarRadiationTile>(cancellationToken).ConfigureAwait(false) is not BuildingSolarRadiationTile buildingSolarRadiationTile)
            {
                return NodeStepResult.Failed("The input tile holds no tile.");
            }

            if (!nodeStepContext.Inputs.TryGetValue("weather", out INodeStepInput? nodeStepInput_Weather) || await nodeStepInput_Weather.SingleAsync<EPWFile>(cancellationToken).ConfigureAwait(false) is not EPWFile ePWFile)
            {
                return NodeStepResult.Failed("The input weather holds no weather file.");
            }

            SolveProgress solveProgress = new(nodeStepContext, buildingSolarRadiationTile.GetBuildings(false)?.Count ?? 0, buildingSolarRadiationSolveOptions);
            if (buildingSolarRadiationTile.BuildingSolarRadiationTileResult(ePWFile, buildingSolarRadiationSolveOptions, solveProgress, cancellationToken) is not BuildingSolarRadiationTileResult buildingSolarRadiationTileResult)
            {
                return NodeStepResult.Failed("The tile could not be solved.");
            }

            await nodeStepContext.AddOutputAsync("results", buildingSolarRadiationTileResult, cancellationToken).ConfigureAwait(false);

            await File.WriteAllTextAsync(Path.Combine(nodeStepContext.ScratchDirectory!, Constants.MapFile.Name), buildingSolarRadiationTileResult.MapText(), cancellationToken).ConfigureAwait(false);
            await nodeStepContext.AddOutputFileAsync("map", Constants.MapFile.Name, cancellationToken).ConfigureAwait(false);

            // Each of the three counts a building once per radius. Failed is all that has no result, whatever the reason.
            JsonObject jsonObject = new()
            {
                ["solved"] = buildingSolarRadiationTileResult.SolvedCount,
                ["skipped"] = buildingSolarRadiationTileResult.SkippedExistingCount,
                ["failed"] = buildingSolarRadiationTileResult.FailedCount + buildingSolarRadiationTileResult.NotSolvableCount + buildingSolarRadiationTileResult.OverCeilingCount,
                ["failedSamples"] = new JsonArray([.. (buildingSolarRadiationTileResult.FailureSamples ?? []).Select(x => (JsonNode)x)]),
                ["durationSeconds"] = Math.Round(stopwatch.Elapsed.TotalSeconds, 1)
            };

            return NodeStepResult.Succeeded(jsonObject.ToJsonString());
        }
    }
}
