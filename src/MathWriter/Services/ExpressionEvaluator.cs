using System.Globalization;

namespace MathWriter.Services;

/// <summary>
/// A simple recursive-descent parser for arithmetic expressions.
/// Supports: +, -, *, /, ^ (power), unary minus, parentheses,
/// and the functions: sin, cos, tan, sqrt, abs, log, ln, exp, ceil, floor, round.
/// Also recognises the constants: pi, e.
/// </summary>
public sealed class ExpressionEvaluator
{
    private string _input = string.Empty;
    private int _pos;

    public (double Result, string? Error) Evaluate(string expression)
    {
        _input = expression.Trim();
        _pos = 0;
        try
        {
            double result = ParseExpression();
            SkipWhitespace();
            if (_pos < _input.Length)
                return (double.NaN, $"Unexpected character '{_input[_pos]}' at position {_pos}.");
            return (result, null);
        }
        catch (Exception ex)
        {
            return (double.NaN, ex.Message);
        }
    }

    private double ParseExpression() => ParseAddSub();

    private double ParseAddSub()
    {
        double left = ParseMulDiv();
        while (true)
        {
            SkipWhitespace();
            if (_pos < _input.Length && _input[_pos] == '+') { _pos++; left += ParseMulDiv(); }
            else if (_pos < _input.Length && _input[_pos] == '-') { _pos++; left -= ParseMulDiv(); }
            else break;
        }
        return left;
    }

    private double ParseMulDiv()
    {
        double left = ParsePower();
        while (true)
        {
            SkipWhitespace();
            if (_pos < _input.Length && _input[_pos] == '*') { _pos++; left *= ParsePower(); }
            else if (_pos < _input.Length && _input[_pos] == '/') { _pos++; left /= ParsePower(); }
            else break;
        }
        return left;
    }

    private double ParsePower()
    {
        double @base = ParseUnary();
        SkipWhitespace();
        if (_pos < _input.Length && _input[_pos] == '^')
        {
            _pos++;
            double exp = ParsePower(); // right-associative recursive call
            return Math.Pow(@base, exp);
        }
        return @base;
    }

    private double ParseUnary()
    {
        SkipWhitespace();
        if (_pos < _input.Length && _input[_pos] == '-') { _pos++; return -ParseUnary(); }
        if (_pos < _input.Length && _input[_pos] == '+') { _pos++; return ParseUnary(); }
        return ParsePrimary();
    }

    private double ParsePrimary()
    {
        SkipWhitespace();
        if (_pos >= _input.Length)
            throw new InvalidOperationException("Unexpected end of expression.");

        // Parenthesised sub-expression
        if (_input[_pos] == '(')
        {
            _pos++;
            double val = ParseExpression();
            SkipWhitespace();
            if (_pos >= _input.Length || _input[_pos] != ')')
                throw new InvalidOperationException("Missing closing parenthesis.");
            _pos++;
            return val;
        }

        // Number literal
        if (char.IsDigit(_input[_pos]) || _input[_pos] == '.')
            return ParseNumber();

        // Identifier: constant or function
        if (char.IsLetter(_input[_pos]))
        {
            string name = ParseIdentifier();
            SkipWhitespace();
            // Function call
            if (_pos < _input.Length && _input[_pos] == '(')
            {
                _pos++;
                double arg = ParseExpression();
                SkipWhitespace();
                if (_pos >= _input.Length || _input[_pos] != ')')
                    throw new InvalidOperationException($"Missing closing parenthesis after '{name}(…'.");
                _pos++;
                return ApplyFunction(name, arg);
            }
            // Constant
            return name.ToLowerInvariant() switch
            {
                "pi" => Math.PI,
                "e"  => Math.E,
                _    => throw new InvalidOperationException($"Unknown identifier '{name}'.")
            };
        }

        throw new InvalidOperationException($"Unexpected character '{_input[_pos]}' at position {_pos}.");
    }

    private double ParseNumber()
    {
        int start = _pos;
        while (_pos < _input.Length && (char.IsDigit(_input[_pos]) || _input[_pos] == '.'))
            _pos++;
        // Optional exponent
        if (_pos < _input.Length && (_input[_pos] == 'e' || _input[_pos] == 'E'))
        {
            _pos++;
            if (_pos < _input.Length && (_input[_pos] == '+' || _input[_pos] == '-'))
                _pos++;
            while (_pos < _input.Length && char.IsDigit(_input[_pos]))
                _pos++;
        }
        string token = _input[start.._pos];
        if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
            throw new InvalidOperationException($"Invalid number '{token}'.");
        return result;
    }

    private string ParseIdentifier()
    {
        int start = _pos;
        while (_pos < _input.Length && (char.IsLetterOrDigit(_input[_pos]) || _input[_pos] == '_'))
            _pos++;
        return _input[start.._pos];
    }

    private static double ApplyFunction(string name, double arg) =>
        name.ToLowerInvariant() switch
        {
            "sin"   => Math.Sin(arg),
            "cos"   => Math.Cos(arg),
            "tan"   => Math.Tan(arg),
            "asin"  => Math.Asin(arg),
            "acos"  => Math.Acos(arg),
            "atan"  => Math.Atan(arg),
            "sqrt"  => Math.Sqrt(arg),
            "abs"   => Math.Abs(arg),
            "log"   => Math.Log10(arg),
            "ln"    => Math.Log(arg),
            "exp"   => Math.Exp(arg),
            "ceil"  => Math.Ceiling(arg),
            "floor" => Math.Floor(arg),
            "round" => Math.Round(arg),
            _       => throw new InvalidOperationException($"Unknown function '{name}'.")
        };

    private void SkipWhitespace()
    {
        while (_pos < _input.Length && char.IsWhiteSpace(_input[_pos]))
            _pos++;
    }
}
