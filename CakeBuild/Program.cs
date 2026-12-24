using Cake.Common;
using Cake.Common.IO;
using Cake.Common.Tools.DotNet;
using Cake.Common.Tools.DotNet.Clean;
using Cake.Common.Tools.DotNet.Publish;
using Cake.Core;
using Cake.Frosting;
using Cake.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using Vintagestory.API.Common;

namespace CakeBuild
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            return new CakeHost()
                .UseContext<BuildContext>()
                .Run(args);
        }
    }

    public class BuildContext : FrostingContext
    {
        public const string ProjectName = "carboncopyreborn";
        public string BuildConfiguration { get; }
        public string Version { get; }
        public string Name { get; }
        public bool SkipJsonValidation { get; }

        public BuildContext(ICakeContext context)
            : base(context)
        {
            BuildConfiguration = context.Argument("configuration", "Release");
            SkipJsonValidation = context.Argument("skipJsonValidation", false);
            var modInfo = context.DeserializeJsonFromFile<ModInfo>($"../{ProjectName}/modinfo.json");
            Version = modInfo.Version;
            Name = modInfo.ModID;
        }
    }

    [TaskName("ValidateJson")]
    public sealed class ValidateJsonTask : FrostingTask<BuildContext>
    {
        public override void Run(BuildContext context)
        {
            if (context.SkipJsonValidation)
            {
                return;
            }
            var jsonFiles = context.GetFiles($"../{BuildContext.ProjectName}/assets/**/*.json");
            foreach (var file in jsonFiles)
            {
                try
                {
                    var json = File.ReadAllText(file.FullPath);
                    JToken.Parse(json);
                }
                catch (JsonException ex)
                {
                    throw new Exception($"Validation failed for JSON file: {file.FullPath}{Environment.NewLine}{ex.Message}", ex);
                }
            }
        }
    }

    [TaskName("Build")]
    [IsDependentOn(typeof(ValidateJsonTask))]
    public sealed class BuildTask : FrostingTask<BuildContext>
    {
        public override void Run(BuildContext context)
        {
            context.DotNetClean($"../{BuildContext.ProjectName}/{BuildContext.ProjectName}.csproj",
                new DotNetCleanSettings
                {
                    Configuration = context.BuildConfiguration
                });


            context.DotNetPublish($"../{BuildContext.ProjectName}/{BuildContext.ProjectName}.csproj",
                new DotNetPublishSettings
                {
                    Configuration = context.BuildConfiguration
                });
        }
    }

    [TaskName("Package")]
    [IsDependentOn(typeof(BuildTask))]
    public sealed class PackageTask : FrostingTask<BuildContext>
    {
        public override void Run(BuildContext context)
        {
            string releaseDirectory = Path.GetFullPath("../Releases", context.Environment.WorkingDirectory.FullPath);
            string archiveName = $"{context.Name}_v{context.Version}.zip";
            string archivePath = Path.Combine(releaseDirectory, archiveName);
            if (File.Exists(archivePath))
            {
                throw new IOException($"Release ZIP already exists: {archivePath}. Move it before packaging this version again.");
            }

            Directory.CreateDirectory(releaseDirectory);
            string stagingName = $".package-{Guid.NewGuid():N}";
            DirectoryInfo staging = Directory.CreateDirectory(Path.Combine(releaseDirectory, stagingName));
            string stagedArchive = Path.Combine(releaseDirectory, stagingName + ".zip");
            try
            {
                string source = $"../{BuildContext.ProjectName}";
                context.CopyFiles($"{source}/bin/{context.BuildConfiguration}/Mods/mod/publish/*", staging.FullName);
                if (context.DirectoryExists($"{source}/assets"))
                {
                    context.CopyDirectory($"{source}/assets", Path.Combine(staging.FullName, "assets"));
                }
                context.CopyFile($"{source}/modinfo.json", Path.Combine(staging.FullName, "modinfo.json"));
                if (context.FileExists($"{source}/modicon.png"))
                {
                    context.CopyFile($"{source}/modicon.png", Path.Combine(staging.FullName, "modicon.png"));
                }

                context.Zip(staging.FullName, stagedArchive);
                File.Move(stagedArchive, archivePath, overwrite: false);
            }
            finally
            {
                File.Delete(stagedArchive);
                staging.Delete(recursive: true);
            }
        }
    }

    [TaskName("Default")]
    [IsDependentOn(typeof(PackageTask))]
    public class DefaultTask : FrostingTask
    {
    }
}
