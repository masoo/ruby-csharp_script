using System.Runtime.InteropServices;

namespace ruby.csharp_script
{
    /// <summary>
    /// Ruby (WIN32OLE) から呼び出すための dispinterface。
    /// .NET (Core) は型ライブラリを生成できないため、IDispatch 専用にして
    /// 名前解決 (GetIDsOfNames) をランタイムのリフレクション実装に任せる。
    /// </summary>
    [ComVisible(true)]
    [Guid("0DF69598-0477-4865-9133-69EBBB8EB1C3")]
    [InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
    public interface CSharpScriptInterface
    {
        [DispId(1)]
        object RunAsync(string code);

        [DispId(2)]
        object EvaluateAsync(string code);
    }
}
