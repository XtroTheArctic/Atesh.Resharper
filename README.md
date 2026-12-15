# Atesh.Resharper

A ReSharper extension providing:

- **Member Order Inspection:** Inspects C# files for incorrect ordering of member declarations.
- **Public API:** Treats externally accessible declarations in library projects as implicitly used, including protected and protected internal declarations accessible through inheritance. Enabled by default and configurable under ReSharper > Options > Code Inspection > Atesh.
- **Overridable Method Parameters:** Treats parameters of externally accessible overridable methods as implicitly used regardless of project output type. Internal and private protected methods retain normal unused-parameter inspections. Enabled by default and independently configurable under ReSharper > Options > Code Inspection > Atesh.

## Build and installation

1. Add a package source under Extension Manager in the ReSharper Options window:
   - Name: `Atesh.Resharper`
   - Source: `<solution path>\Atesh.Resharper\bin`
2. Build the project.
3. Make sure the compiled DLL is included in the package through the following entry in `Atesh.Resharper.csproj`:

   ```xml
   <ItemGroup>
     <Content Include="bin\net472\Atesh.Resharper.dll" PackagePath="dotFiles" Pack="true" />
   </ItemGroup>
   ```

   If the target framework changes, update the DLL path accordingly.

4. Right-click the project in Visual Studio and select **Pack**.
5. Install the package through ReSharper's Extension Manager.

## Development package versioning

ReSharper will not recognize a package as an update unless its version is increased.

For local development builds, manually set the version in the project file using this format:

```xml
<Version>99.2026.1214.1329</Version>
```

The `99` prefix identifies a development build override, followed by the date and time in `yyyy.mmdd.hhmm` format.

- Increase the version manually before installing each new development build.
- Never commit a development build override version. Restore the version to `0` before committing.

After development is finished:

1. Uninstall the last development build.
2. Delete development override packages from `Atesh.Resharper\bin` and `%LocalAppData%\JetBrains\plugins`.
3. Install the new release package if available, or reinstall the previous release.

## ReSharper SDK upgrades

Keep the SDK version, JetBrains package references and Wave compatibility settings in the ReSharper SDK section of the project file up to date.

The Wave package reference is required. During the SDK upgrade from 2021.3.3 to 2022.1.1, removing the Wave dependency after a package lookup error caused ReSharper's Extension Manager to stop detecting the plugin. Restoring the dependency resolved the issue.
