require "ruby/csharp_script/version"
require "win32ole"

module Ruby
  module CSharpScript
    PROG_ID = "ruby.csharp_script.CSharpScript".freeze

    # `rake dotnet:publish` で COM サーバ一式がここに出力される
    DEFAULT_MANIFEST = File.expand_path(
      "../../vendor/csharp_script/ruby-csharp_script.X.manifest", __dir__
    ).freeze

    # レジストリ登録なし (Registration-Free) で COM サーバを生成する。
    #
    # ruby.exe 自身のマニフェストは変更できないので、Windows 標準の
    # Microsoft.Windows.ActCtx で .X.manifest からアクティベーションコンテキストを作り、
    # その中で CoCreateInstance させる。
    def self.create_com_object(manifest = nil)
      manifest ||= ENV["RUBY_CSHARP_SCRIPT_MANIFEST"] || DEFAULT_MANIFEST
      unless File.file?(manifest)
        raise LoadError, "COM manifest not found: #{manifest} (run `rake dotnet:publish` first)"
      end

      actctx = WIN32OLE.new("Microsoft.Windows.ActCtx")
      actctx.Manifest = File.expand_path(manifest).tr("/", "\\")
      actctx.CreateObject(PROG_ID)
    end

    class CSharpScript
      attr_reader :csharp_script

      def initialize(manifest: nil)
        @csharp_script = Ruby::CSharpScript.create_com_object(manifest)
      end

      # C# スクリプトを評価して結果を返す
      def evaluate(code)
        @csharp_script.EvaluateAsync(code)
      end
      alias evaluate_async evaluate

      # C# スクリプトを実行し、最後の式の値を返す
      def run(code)
        @csharp_script.RunAsync(code)
      end
      alias run_async run
    end
  end
end
