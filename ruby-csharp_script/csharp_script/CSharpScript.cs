using System.Runtime.InteropServices;
using Scripting = Microsoft.CodeAnalysis.CSharp.Scripting;

namespace ruby.csharp_script
{
    /// <summary>
    /// CSharpScript (Roslyn Scripting API) の COM ラッパー。
    /// </summary>
    /// <remarks>
    /// WIN32OLE / ActCtx.CreateObject は CoCreateInstance で IID_IDispatch を直接要求する。
    /// .NET (Core) の comhost のクラスファクトリは、クラスインターフェースが
    /// AutoDispatch のときしか IID_IDispatch に応じない (None だと E_NOINTERFACE になる)
    /// ので AutoDispatch にして、公開メソッドをリフレクションでレイトバインドさせる。
    /// </remarks>
    [ComVisible(true)]
    [Guid("31D3AA19-291D-449C-9B2B-E02B9D6F766C")]
    [ProgId("ruby.csharp_script.CSharpScript")]
    [ClassInterface(ClassInterfaceType.AutoDispatch)]
    public class CSharpScript
    {
        /// <summary>
        /// C# スクリプトを実行し、最後の式の値 (ReturnValue) を返す。
        /// </summary>
        [DispId(1)]
        public object RunAsync(string code)
        {
            return Scripting.CSharpScript.RunAsync(code, ScriptDefaults.Options).GetAwaiter().GetResult().ReturnValue;
        }

        /// <summary>
        /// C# スクリプトを評価し、その結果を返す。
        /// </summary>
        [DispId(2)]
        public object EvaluateAsync(string code)
        {
            return Scripting.CSharpScript.EvaluateAsync(code, ScriptDefaults.Options).GetAwaiter().GetResult();
        }
    }
}
