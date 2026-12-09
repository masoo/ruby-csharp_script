using System.Runtime.InteropServices;
using Scripting = Microsoft.CodeAnalysis.CSharp.Scripting;

namespace ruby.csharp_script
{
    /// <summary>
    /// CSharpScript (Roslyn Scripting API) の COM ラッパー。
    /// </summary>
    [ComVisible(true)]
    [Guid("31D3AA19-291D-449C-9B2B-E02B9D6F766C")]
    [ProgId("ruby.csharp_script.CSharpScript")]
    [ClassInterface(ClassInterfaceType.None)]
    [ComDefaultInterface(typeof(CSharpScriptInterface))]
    public class CSharpScript : CSharpScriptInterface
    {
        /// <summary>
        /// C# スクリプトを実行し、最後の式の値 (ReturnValue) を返す。
        /// </summary>
        public object RunAsync(string code)
        {
            return Scripting.CSharpScript.RunAsync(code).GetAwaiter().GetResult().ReturnValue;
        }

        /// <summary>
        /// C# スクリプトを評価し、その結果を返す。
        /// </summary>
        public object EvaluateAsync(string code)
        {
            return Scripting.CSharpScript.EvaluateAsync(code).GetAwaiter().GetResult();
        }
    }
}
