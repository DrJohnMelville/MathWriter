using MathWriter.Services;

namespace MathWriter.Tests;

public sealed class ExpressionEvaluatorTests
{
    private readonly ExpressionEvaluator _sut = new();

    private double Eval(string expr)
    {
        var (result, error) = _sut.Evaluate(expr);
        Assert.Null(error);
        return result;
    }

    private string Error(string expr)
    {
        var (_, error) = _sut.Evaluate(expr);
        Assert.NotNull(error);
        return error!;
    }

    // ---- Basic arithmetic ----

    [Theory]
    [InlineData("1 + 2", 3)]
    [InlineData("10 - 3", 7)]
    [InlineData("4 * 5", 20)]
    [InlineData("10 / 4", 2.5)]
    [InlineData("2 ^ 10", 1024)]
    [InlineData("-3", -3)]
    [InlineData("--3", 3)]
    [InlineData("2 + 3 * 4", 14)]        // precedence
    [InlineData("(2 + 3) * 4", 20)]      // parentheses
    [InlineData("2 ^ 3 ^ 2", 512)]       // right-associative: 2^(3^2) = 2^9 = 512
    public void Arithmetic_ReturnsCorrectResult(string expr, double expected)
    {
        Assert.Equal(expected, Eval(expr), precision: 10);
    }

    // ---- Constants ----

    [Fact] public void Constant_Pi() => Assert.Equal(Math.PI, Eval("pi"), precision: 10);
    [Fact] public void Constant_E()  => Assert.Equal(Math.E,  Eval("e"),  precision: 10);

    // ---- Functions ----

    [Theory]
    [InlineData("sqrt(4)",     2)]
    [InlineData("abs(-7)",     7)]
    [InlineData("ceil(1.2)",   2)]
    [InlineData("floor(1.9)",  1)]
    [InlineData("round(1.5)",  2)]
    [InlineData("exp(0)",      1)]
    public void Functions_ReturnCorrectResult(string expr, double expected)
    {
        Assert.Equal(expected, Eval(expr), precision: 10);
    }

    [Fact] public void Log_Base10()    => Assert.Equal(2,        Eval("log(100)"), precision: 10);
    [Fact] public void Ln_Natural()    => Assert.Equal(1,        Eval("ln(e)"),    precision: 10);
    [Fact] public void Sin_Zero()      => Assert.Equal(0,        Eval("sin(0)"),   precision: 10);
    [Fact] public void Cos_Zero()      => Assert.Equal(1,        Eval("cos(0)"),   precision: 10);
    [Fact] public void Tan_Zero()      => Assert.Equal(0,        Eval("tan(0)"),   precision: 10);
    [Fact] public void Asin_Zero()     => Assert.Equal(0,        Eval("asin(0)"),  precision: 10);
    [Fact] public void Acos_One()      => Assert.Equal(0,        Eval("acos(1)"),  precision: 10);
    [Fact] public void Atan_Zero()     => Assert.Equal(0,        Eval("atan(0)"),  precision: 10);

    // ---- Compound expressions ----

    [Fact]
    public void CompoundExpression_Trigonometric()
    {
        // sin^2 + cos^2 = 1
        double result = Eval("sin(pi/6)^2 + cos(pi/6)^2");
        Assert.Equal(1, result, precision: 10);
    }

    [Fact]
    public void CompoundExpression_NestedFunctions()
    {
        double result = Eval("sqrt(exp(ln(4)))");
        Assert.Equal(2, result, precision: 10);
    }

    // ---- Error cases ----

    [Fact]
    public void Error_UnknownIdentifier()
    {
        string error = Error("foo");
        Assert.Contains("foo", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Error_UnmatchedParenthesis()
    {
        string error = Error("(1 + 2");
        Assert.NotEmpty(error);
    }

    [Fact]
    public void Error_TrailingCharacters()
    {
        string error = Error("1 + 2 $");
        Assert.NotEmpty(error);
    }

    [Fact]
    public void Error_EmptyExpression_ReturnsError()
    {
        var (result, error) = _sut.Evaluate("   ");
        Assert.NotNull(error);
    }

    [Fact]
    public void Error_UnknownFunction()
    {
        string error = Error("foo(1)");
        Assert.Contains("foo", error, StringComparison.OrdinalIgnoreCase);
    }
}
