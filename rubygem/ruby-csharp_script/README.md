# ruby-csharp_script

Run C# scripts (Roslyn Scripting API) from Ruby on Windows, via registration-free COM.

See the [repository README](https://github.com/masoo/ruby-csharp_script#readme) for build steps and details.

```ruby
require "ruby/csharp_script"

script = Ruby::CSharpScript::CSharpScript.new
script.evaluate("1 + 1") #=> 2
```

## License

The gem is available as open source under the terms of the [MIT License](http://opensource.org/licenses/MIT).
