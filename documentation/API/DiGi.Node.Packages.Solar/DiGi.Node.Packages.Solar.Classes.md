#### [DiGi\.Node\.Packages\.Solar](DiGi.Node.Packages.Solar.Overview.md 'DiGi\.Node\.Packages\.Solar\.Overview')

## DiGi\.Node\.Packages\.Solar\.Classes Namespace
### Classes

<a name='DiGi.Node.Packages.Solar.Classes.SolveProgress'></a>

## SolveProgress Class

Passes the progress of the solve on to the job\. The engine reports once before the first batch, with the buildings that need nothing, and once after each batch\.

```csharp
internal sealed class SolveProgress : System.IProgress<long>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → SolveProgress

Implements [System\.IProgress&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')[System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iprogress-1 'System\.IProgress\`1')
### Constructors

<a name='DiGi.Node.Packages.Solar.Classes.SolveProgress.SolveProgress(DiGi.Node.Runtime.Interfaces.INodeStepContext,int,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions)'></a>

## SolveProgress\(INodeStepContext, int, BuildingSolarRadiationSolveOptions\) Constructor

Initializes a new instance of the [SolveProgress](DiGi.Node.Packages.Solar.Classes.md#DiGi.Node.Packages.Solar.Classes.SolveProgress 'DiGi\.Node\.Packages\.Solar\.Classes\.SolveProgress') class\.

```csharp
public SolveProgress(DiGi.Node.Runtime.Interfaces.INodeStepContext nodeStepContext, int buildingCount, DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions buildingSolarRadiationSolveOptions);
```
#### Parameters

<a name='DiGi.Node.Packages.Solar.Classes.SolveProgress.SolveProgress(DiGi.Node.Runtime.Interfaces.INodeStepContext,int,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions).nodeStepContext'></a>

`nodeStepContext` [DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext')

The job\.

<a name='DiGi.Node.Packages.Solar.Classes.SolveProgress.SolveProgress(DiGi.Node.Runtime.Interfaces.INodeStepContext,int,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions).buildingCount'></a>

`buildingCount` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of buildings in the tile\.

<a name='DiGi.Node.Packages.Solar.Classes.SolveProgress.SolveProgress(DiGi.Node.Runtime.Interfaces.INodeStepContext,int,DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions).buildingSolarRadiationSolveOptions'></a>

`buildingSolarRadiationSolveOptions` [DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.solar.classes.buildingsolarradiationsolveoptions 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions')

The options of the solve\.

<a name='DiGi.Node.Packages.Solar.Classes.SolveStep'></a>

## SolveStep Class

Solves the solar radiation of the buildings of one tile\. The solve is the one of DiGi\.GIS\.PostgreSQL\.Solar, which the server and the GIS tray use too; this class only connects it to the job\.

```csharp
public class SolveStep : DiGi.Node.Runtime.Interfaces.INodeStep
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → SolveStep

Implements [DiGi\.Node\.Runtime\.Interfaces\.INodeStep](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestep 'DiGi\.Node\.Runtime\.Interfaces\.INodeStep')
### Methods

<a name='DiGi.Node.Packages.Solar.Classes.SolveStep.ExecuteAsync(DiGi.Node.Runtime.Interfaces.INodeStepContext)'></a>

## SolveStep\.ExecuteAsync\(INodeStepContext\) Method

Runs the step\. An exception means that the step failed; a [System\.OperationCanceledException](https://learn.microsoft.com/en-us/dotnet/api/system.operationcanceledexception 'System\.OperationCanceledException') after [DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext.cancellationtoken 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\.CancellationToken') was cancelled means that it stopped as asked\.

```csharp
public System.Threading.Tasks.Task<DiGi.Node.Runtime.Classes.NodeStepResult> ExecuteAsync(DiGi.Node.Runtime.Interfaces.INodeStepContext nodeStepContext);
```
#### Parameters

<a name='DiGi.Node.Packages.Solar.Classes.SolveStep.ExecuteAsync(DiGi.Node.Runtime.Interfaces.INodeStepContext).nodeStepContext'></a>

`nodeStepContext` [DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestepcontext 'DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext')

What the step sees of the node that runs it\.

Implements [ExecuteAsync\(INodeStepContext\)](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.interfaces.inodestep.executeasync#digi-node-runtime-interfaces-inodestep-executeasync(digi-node-runtime-interfaces-inodestepcontext) 'DiGi\.Node\.Runtime\.Interfaces\.INodeStep\.ExecuteAsync\(DiGi\.Node\.Runtime\.Interfaces\.INodeStepContext\)')

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.Node\.Runtime\.Classes\.NodeStepResult](https://learn.microsoft.com/en-us/dotnet/api/digi.node.runtime.classes.nodestepresult 'DiGi\.Node\.Runtime\.Classes\.NodeStepResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The result\. When it says succeeded, the outputs added must match the manifest of the package, or the job fails\.