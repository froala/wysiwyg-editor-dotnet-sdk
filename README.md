# Froala WYSIWYG Editor .NET SDK

Easing the [Froala WYSIWYG HTML Editor](https://github.com/froala/wysiwyg-editor) server side integration in .NET projects.

## Supported versions

| SDK version | ASP.NET Core | ASP.NET (System.Web) |
| --- | --- | --- |
| 6.0 and later | .NET 10 LTS (`net10.0`) | .NET Framework 4.7.1 or later (`net471`) |
| 5.x and earlier | .NET Standard 2.0 with ASP.NET Core 2.2 packages | .NET Framework 4.7.1 or later |

Image resizing uses [Magick.NET](https://github.com/dlemstra/Magick.NET) 15.

### Upgrading from 5.x

- On ASP.NET Core, your application has to target .NET 10 or later. The SDK no longer ships a .NET Standard 2.0 build, and it no longer pulls in the ASP.NET Core 2.2 packages.
- Magick.NET moves from 7.x to 15.x. If your own code uses Magick.NET, for example to build a `MagickGeometry` for `ImageOptions.ResizeGeometry`, it has to use 15.x as well.
- Nothing changes on .NET Framework apart from the Magick.NET version.

## Build

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```
dotnet build src/src.csproj
dotnet test --project tests/FroalaEditorSDK.Tests
```

This builds the SDK for `net10.0` and `net471` and runs the tests on .NET 10.

## Installation

### From NuGet

The SDK is published on NuGet as [FroalaEditorSDK](https://www.nuget.org/packages/FroalaEditorSDK). Add it to your project:

```
dotnet add package FroalaEditorSDK
```

In Visual Studio: right click on your project -> Manage NuGet Packages... -> search for `FroalaEditorSDK` -> Install.

The package brings in Magick.NET for you. On .NET 10 it also adds the ASP.NET Core shared framework, so you don't need any other ASP.NET Core packages.

### From source

1. Clone this repo or download the zip.

2. Add the `src` project to your solution and reference it:

```
dotnet add <your project> reference <path to this repo>/src/src.csproj
```

In Visual Studio: right click on your project -> Add -> Project Reference... -> select `src`.

## Run the examples

The ASP.NET Core example runs on .NET 10:

```
cd demo-core
dotnet run
```

It opens on `http://localhost:5002/` and loads the editor from jsDelivr, at the version in `demo-core/bower.json`. The Amazon S3 example reads `AWS_BUCKET`, `AWS_REGION`, `AWS_KEY_START`, `AWS_ACL`, `AWS_ACCESS_KEY` and `AWS_SECRET_KEY` from the environment.

The `demo` project is the ASP.NET (System.Web) example for .NET Framework. Open `FroalaEditorSDK.sln` in Visual Studio with the ASP.NET workload and run it under IIS Express.

## Documentation

 * [Official documentation](https://www.froala.com/wysiwyg-editor/docs/sdks/dotnet)

## Help
- Found a bug or have some suggestions? Just submit an issue.
- Having trouble with your integration? [Contact Froala Support team](http://froala.com/wysiwyg-editor/contact).


## License

The Froala WYSIWYG Editor .NET SDK is licensed under MIT license. However, in order to use Froala WYSIWYG HTML Editor plugin you should purchase a license for it.

Froala Editor has [3 different licenses](http://froala.com/wysiwyg-editor/pricing) for commercial use.
For details please see [License Agreement](http://froala.com/wysiwyg-editor/terms).

