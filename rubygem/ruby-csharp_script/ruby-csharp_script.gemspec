lib = File.expand_path("lib", __dir__)
$LOAD_PATH.unshift(lib) unless $LOAD_PATH.include?(lib)
require "ruby/csharp_script/version"

Gem::Specification.new do |spec|
  spec.name          = "ruby-csharp_script"
  spec.version       = Ruby::CSharpScript::VERSION
  spec.authors       = ["FUNABARA Masao"]
  spec.email         = ["masao@masoo.jp"]

  spec.summary       = "Library to move the CsharpScript from ruby."
  spec.description   = "Run C# scripts (Roslyn Scripting API) from Ruby via registration-free COM. " \
                       "Windows x64 only. Requires the .NET 10 runtime (https://dotnet.microsoft.com/download/dotnet/10.0)."
  spec.homepage      = "https://github.com/masoo/ruby-csharp_script"
  spec.license       = "MIT"
  spec.required_ruby_version = ">= 3.2"

  # The bundled COM server (comhost.dll) is a Windows x64 native DLL
  spec.platform = "x64-mingw-ucrt"
  spec.requirements << ".NET 10 runtime (Microsoft.NETCore.App 10.0 or later, x64)"
  spec.post_install_message = "ruby-csharp_script requires the .NET 10 runtime: " \
                              "https://dotnet.microsoft.com/download/dotnet/10.0"

  spec.files = Dir["lib/**/*.rb", "vendor/csharp_script/**/*", "LICENSE.txt", "README.md", "CODE_OF_CONDUCT.md"]
                 .reject { |f| File.directory?(f) || f.end_with?(".pdb") }
  spec.require_paths = ["lib"]

  spec.add_dependency "win32ole", "~> 1.9"

  spec.add_development_dependency "rake", "~> 13.0"
  spec.add_development_dependency "minitest", "~> 5.0"
end
