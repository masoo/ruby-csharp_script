ruby-csharp_script
====

## Description
Library to move the CsharpScript from ruby.

Ruby から C# スクリプト（Roslyn Scripting API）を実行するライブラリです。
C# 側は .NET 10 の COM サーバで、**レジストリ登録なし（Registration-Free COM）** で Ruby の `WIN32OLE` から呼び出します。
`regasm` / `regsvr32` / インストーラーも管理者権限も不要です。

## 必要なもの

- Windows x64
- Ruby x64（RubyInstaller など）
- [.NET 10 ランタイム](https://dotnet.microsoft.com/download/dotnet/10.0)（実行時）
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)（ビルド時。Visual Studio は不要）

## ビルド（VS Code / コマンドライン）

リポジトリのルートで実行します（PowerShell）。

```powershell
bundle install
bundle exec rake dotnet:publish   # C# COM サーバを rubygem/ruby-csharp_script/vendor/csharp_script に出力
bundle exec rake test
```

VS Code では「Tasks: Run Task」から `gem: build COM server into vendor/` と `gem: test` を実行できます。

`dotnet:publish` は WSL / Linux 上でもクロスビルドできます（実行は Windows のみ）。

## 使い方

```ruby
require "ruby/csharp_script"

script = Ruby::CSharpScript::CSharpScript.new
script.evaluate("1 + 1")              #=> 2
script.run("var x = 3; x * 2")        #=> 6
script.evaluate("new[] { 3, 1, 2 }.OrderBy(i => i).Sum()")  #=> 6
```

スクリプトからは .NET 10 ランタイムの標準ライブラリ（BCL）をすべて参照できます。
次の名前空間は `using` を書かなくても使えます。

`System` / `System.Collections.Generic` / `System.IO` / `System.Linq` / `System.Net.Http` /
`System.Text` / `System.Text.Json` / `System.Text.RegularExpressions` / `System.Threading.Tasks`

それ以外の名前空間は、スクリプトの先頭に `using System.Xml.Linq;` のように書くか、完全な名前で書いてください。

## 仕組み

1. `dotnet publish` が `ruby-csharp_script.comhost.dll`（ネイティブの COM エントリ）と
   `ruby-csharp_script.X.manifest`（CLSID / ProgID と DLL を結び付ける Side-by-Side マニフェスト）を生成します。
2. Ruby 側は Windows 標準の `Microsoft.Windows.ActCtx` にそのマニフェストを渡し、
   `CreateObject("ruby.csharp_script.CSharpScript")` でオブジェクトを生成します。
   レジストリは参照・変更しません。
3. 別の場所に置いたマニフェストを使う場合は、環境変数 `RUBY_CSHARP_SCRIPT_MANIFEST` か
   `CSharpScript.new(manifest: "...")` で指定できます。

## Licence
[MIT License](https://github.com/masoo/ruby-csharp_script/blob/master/LICENSE)

## Author

[FUNABARA Masao](https://github.com/masoo/)
