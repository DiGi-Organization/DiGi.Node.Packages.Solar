#### [DiGi\.Node\.Packages\.Solar](DiGi.Node.Packages.Solar.Overview.md 'DiGi\.Node\.Packages\.Solar\.Overview')

## DiGi\.Node\.Packages\.Solar Namespace
### Classes

<a name='DiGi.Node.Packages.Solar.Create'></a>

## Create Class

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.Node.Packages.Solar.Create.BuildingSolarRadiationSolveOptions(string)'></a>

## Create\.BuildingSolarRadiationSolveOptions\(string\) Method

Makes the options of the solve from the parameters of the job, checked against the rules of the schema in `NodePackage.json`\.

`countyIds`, `skipExisting` and `tileSize` are checked and not used: the server applies them when it makes the tiles.

```csharp
public static DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationSolveOptions? BuildingSolarRadiationSolveOptions(string? parametersJson);
```
#### Parameters

<a name='DiGi.Node.Packages.Solar.Create.BuildingSolarRadiationSolveOptions(string).parametersJson'></a>

`parametersJson` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The parameters as JSON text\.

#### Returns
[DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.solar.classes.buildingsolarradiationsolveoptions 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationSolveOptions')  
The options with the defaults for what is missing, or null when a parameter is unknown, of another type or out of range, or `countyIds` is missing\.

<a name='DiGi.Node.Packages.Solar.Create.MapText(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult)'></a>

## Create\.MapText\(this BuildingSolarRadiationTileResult\) Method

Makes the map file of a tile: a line for each solved building, with its value at the largest radius it was solved for, where the shading is most complete\.

A building is left out when it has no value, or when its reference holds a comma, a quote or a line break: one such line would make the server refuse the whole output.

```csharp
public static string? MapText(this DiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult? buildingSolarRadiationTileResult);
```
#### Parameters

<a name='DiGi.Node.Packages.Solar.Create.MapText(thisDiGi.GIS.PostgreSQL.Solar.Classes.BuildingSolarRadiationTileResult).buildingSolarRadiationTileResult'></a>

`buildingSolarRadiationTileResult` [DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.postgresql.solar.classes.buildingsolarradiationtileresult 'DiGi\.GIS\.PostgreSQL\.Solar\.Classes\.BuildingSolarRadiationTileResult')

The results of the tile\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The text as `text/csv`, the numbers in invariant culture, or null when there is no result\.

<a name='DiGi.Node.Packages.Solar.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.Node.Packages.Solar.Query.AnnualIrradiation(thisDiGi.GIS.Classes.BuildingSolarRadiationResult)'></a>

## Query\.AnnualIrradiation\(this BuildingSolarRadiationResult\) Method

Gets the solar radiation a building receives in a year for each square metre of its receiving surfaces: the energy of all of them over their area, with shading\.

```csharp
public static System.Nullable<double> AnnualIrradiation(this DiGi.GIS.Classes.BuildingSolarRadiationResult? buildingSolarRadiationResult);
```
#### Parameters

<a name='DiGi.Node.Packages.Solar.Query.AnnualIrradiation(thisDiGi.GIS.Classes.BuildingSolarRadiationResult).buildingSolarRadiationResult'></a>

`buildingSolarRadiationResult` [DiGi\.GIS\.Classes\.BuildingSolarRadiationResult](https://learn.microsoft.com/en-us/dotnet/api/digi.gis.classes.buildingsolarradiationresult 'DiGi\.GIS\.Classes\.BuildingSolarRadiationResult')

The result of the building at one radius\.

#### Returns
[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')  
The value in kWh/m², or null when there is no surface with an area or the value is no number\.