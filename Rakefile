# リポジトリのルートから gem 側のタスクを呼べるようにする
GEM_DIR = File.expand_path("rubygem/ruby-csharp_script", __dir__)

def gem_rake(*tasks)
  Dir.chdir(GEM_DIR) { ruby "-S", "rake", *tasks }
end

desc "Build the C# COM server (.NET 10) into the gem's vendor/csharp_script"
task("dotnet:publish") { gem_rake "dotnet:publish" }

desc "Run the gem's tests"
task(:test) { gem_rake "test" }

desc "Build the gem package"
task(:build) { gem_rake "build" }

task default: :test
