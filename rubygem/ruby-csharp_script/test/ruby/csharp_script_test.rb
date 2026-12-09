require "test_helper"

class Ruby::CSharpScriptTest < Minitest::Test
  def setup
    skip "Windows only" unless Gem.win_platform?
    skip "run `rake dotnet:publish` first" unless File.file?(Ruby::CSharpScript::DEFAULT_MANIFEST)
    @script = Ruby::CSharpScript::CSharpScript.new
  end

  def test_that_it_has_a_version_number
    refute_nil ::Ruby::CSharpScript::VERSION
  end

  def test_evaluate
    assert_equal 2, @script.evaluate("1+1")
  end

  def test_evaluate_string
    assert_equal "Hello, Ruby", @script.evaluate('"Hello, " + "Ruby"')
  end

  def test_run_returns_last_expression
    assert_equal 6, @script.run("var x = 3; x * 2")
  end

  def test_linq_is_available_by_default
    assert_equal 6, @script.evaluate("new[] { 3, 1, 2 }.OrderBy(i => i).Sum()")
  end

  def test_json_is_available_by_default
    assert_equal '{"a":1}', @script.evaluate("JsonSerializer.Serialize(new { a = 1 })")
  end

  def test_compile_error_raises
    error_class = defined?(WIN32OLE::RuntimeError) ? WIN32OLE::RuntimeError : WIN32OLERuntimeError
    assert_raises(error_class) { @script.evaluate("this is not C#") }
  end
end
