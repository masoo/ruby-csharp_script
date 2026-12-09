lib = File.expand_path("lib", __dir__)
$LOAD_PATH.unshift(lib) unless $LOAD_PATH.include?(lib)
require "ruby/csharp_script/version"

Gem::Specification.new do |spec|
  spec.name          = "ruby-csharp_script"
  spec.version       = Ruby::CSharpScript::VERSION
  spec.authors       = ["FUNABARA Masao"]
  spec.email         = ["masao@masoo.jp"]

  spec.summary       = "Library to move the CsharpScript from ruby."
  spec.description   = "Run C# scripts (Roslyn Scripting API) from Ruby via registration-free COM."
  spec.homepage      = "https://github.com/masoo/ruby-csharp_script"
  spec.license       = "MIT"
  spec.required_ruby_version = ">= 3.2"

  spec.files = Dir["lib/**/*.rb", "vendor/csharp_script/**/*", "LICENSE.txt", "README.md"]
  spec.require_paths = ["lib"]

  spec.add_dependency "win32ole"

  spec.add_development_dependency "rake", ">= 13.0"
  spec.add_development_dependency "minitest", "~> 5.0"
end
