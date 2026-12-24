#### [DiGi\.Node\.Packages\.Solar](DiGi.Node.Packages.Solar.Overview.md 'DiGi\.Node\.Packages\.Solar\.Overview')

## DiGi\.Node\.Packages\.Solar\.Constants Namespace
### Classes

<a name='DiGi.Node.Packages.Solar.Constants.MapFile'></a>

## MapFile Class

The map file of the step\. Its columns are those the manifest declares\.

```csharp
public static class MapFile
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → MapFile
### Fields

<a name='DiGi.Node.Packages.Solar.Constants.MapFile.Header'></a>

## MapFile\.Header Field

The header: the county part, the building and the one value, in kWh/m² per year\.

```csharp
public const string Header = "countyId,reference,annualIrradiation";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.Node.Packages.Solar.Constants.MapFile.Name'></a>

## MapFile\.Name Field

The name of the file\.

```csharp
public const string Name = "map.csv";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')