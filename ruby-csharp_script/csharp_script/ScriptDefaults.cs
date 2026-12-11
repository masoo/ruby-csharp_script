using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Scripting;

namespace ruby.csharp_script
{
    /// <summary>
    /// スクリプトの既定の参照アセンブリと using。
    /// </summary>
    /// <remarks>
    /// Roslyn の ScriptOptions.Default は 25 個のアセンブリしか参照せず、using も空。
    /// .NET 10 ランタイムの BCL は PC 側に入っているので、ランタイムのアセンブリ全部を参照に加え、
    /// よく使う名前空間を既定で import する (gem のサイズは増えない)。
    /// </remarks>
    public static class ScriptDefaults
    {
        public static readonly string[] Imports =
        {
            "System",
            "System.Collections.Generic",
            "System.IO",
            "System.Linq",
            "System.Net.Http",
            "System.Text",
            "System.Text.Json",
            "System.Text.RegularExpressions",
            "System.Threading.Tasks",
        };

        private static readonly Lazy<ScriptOptions> options = new Lazy<ScriptOptions>(Build);

        public static ScriptOptions Options => options.Value;

        private static ScriptOptions Build()
        {
            var references = RuntimeAssemblyPaths()
                .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path));

            return ScriptOptions.Default
                .AddReferences(references)
                .AddImports(Imports);
        }

        /// <summary>
        /// ランタイム (Microsoft.NETCore.App) のマネージドアセンブリのパス。
        /// </summary>
        public static IEnumerable<string> RuntimeAssemblyPaths()
        {
            var runtimeDir = Path.GetDirectoryName(typeof(object).Assembly.Location);

            // ホストが渡した信頼済みアセンブリ一覧のうち、ランタイムディレクトリにあるものだけ使う
            if (AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") is string tpa)
            {
                var paths = tpa.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                    .Where(p => string.Equals(Path.GetDirectoryName(p), runtimeDir, StringComparison.OrdinalIgnoreCase))
                    .ToArray();
                if (paths.Length > 0)
                {
                    return paths;
                }
            }

            // 一覧が取れないときはランタイムディレクトリのマネージド DLL を使う
            return Directory.EnumerateFiles(runtimeDir, "*.dll").Where(IsManagedAssembly);
        }

        private static bool IsManagedAssembly(string path)
        {
            try
            {
                System.Reflection.AssemblyName.GetAssemblyName(path);
                return true;
            }
            catch (BadImageFormatException)
            {
                return false;
            }
        }
    }
}
