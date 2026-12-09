using System.Globalization;

namespace ScientificCalculator;

/// <summary>
/// Small recursive-descent expression parser. Supports + - * / ^, parentheses,
/// postfix percent and factorial, constants pi/e, and scientific functions.
/// Trigonometric functions use degrees.
/// </summary>
public sealed class ExpressionParser
{
    private readonly string _text;
    private int _position;

    public ExpressionParser(string text) => _text = text;

    public double Parse()
    {
        double value = ParseExpression();
        SkipWhiteSpace();
        if (_position < _text.Length)
            throw new FormatException($"Unexpected character: '{_text[_position]}'.");
        return value;
    }

    private double ParseExpression()
    {
        double value = ParseTerm();
        while (true)
        {
            SkipWhiteSpace();
            if (Match('+')) value += ParseTerm();
            else if (Match('-')) value -= ParseTerm();
            else return value;
        }
    }

    private double ParseTerm()
    {
        double value = ParsePower();
        while (true)
        {
            SkipWhiteSpace();
            if (Match('*')) value *= ParsePower();
            else if (Match('/'))
            {
                double divisor = ParsePower();
                if (divisor == 0) throw new DivideByZeroException("Cannot divide by zero.");
                value /= divisor;
            }
            else return value;
        }
    }

    private double ParsePower()
    {
        double value = ParseUnary();
        SkipWhiteSpace();
        if (Match('^'))
            value = Math.Pow(value, ParsePower());
        return value;
    }

    private double ParseUnary()
    {
        SkipWhiteSpace();
        if (Match('+')) return ParseUnary();
        if (Match('-')) return -ParseUnary();
        return ParsePostfix();
    }

    private double ParsePostfix()
    {
        double value = ParsePrimary();
        while (true)
        {
            SkipWhiteSpace();
            if (Match('%')) value /= 100.0;
            else if (Match('!')) value = Factorial(value);
            else return value;
        }
    }

    private double ParsePrimary()
    {
        SkipWhiteSpace();

        if (Match('('))
        {
            double value = ParseExpression();
            SkipWhiteSpace();
            Expect(')');
            return value;
        }

        if (_position < _text.Length && (char.IsDigit(_text[_position]) || _text[_position] == '.'))
            return ParseNumber();

        if (_position < _text.Length && char.IsLetter(_text[_position]))
        {
            string name = ParseIdentifier().ToLowerInvariant();
            if (name == "pi") return Math.PI;
            if (name == "e") return Math.E;

            SkipWhiteSpace();
            Expect('(');
            double argument = ParseExpression();
            SkipWhiteSpace();
            Expect(')');
            return ApplyFunction(name, argument);
        }

        throw new FormatException("Expected a number, constant, function or parenthesis.");
    }

    private double ParseNumber()
    {
        int start = _position;
        bool decimalSeen = false;

        while (_position < _text.Length)
        {
            char c = _text[_position];
            if (char.IsDigit(c)) { _position++; continue; }
            if (c == '.' && !decimalSeen) { decimalSeen = true; _position++; continue; }
            break;
        }

        if (_position < _text.Length && (_text[_position] == 'e' || _text[_position] == 'E'))
        {
            int exponentStart = _position++;
            if (_position < _text.Length && (_text[_position] == '+' || _text[_position] == '-')) _position++;
            int digitsStart = _position;
            while (_position < _text.Length && char.IsDigit(_text[_position])) _position++;
            if (digitsStart == _position) _position = exponentStart;
        }

        string token = _text[start.._position];
        if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            throw new FormatException($"Invalid number: {token}");
        return value;
    }

    private string ParseIdentifier()
    {
        int start = _position;
        while (_position < _text.Length && char.IsLetter(_text[_position])) _position++;
        return _text[start.._position];
    }

    private static double ApplyFunction(string name, double x)
    {
        const double toRadians = Math.PI / 180.0;
        const double toDegrees = 180.0 / Math.PI;

        double result = name switch
        {
            "sin" => Math.Sin(x * toRadians),
            "cos" => Math.Cos(x * toRadians),
            "tan" => Math.Tan(x * toRadians),
            "asin" => Math.Asin(x) * toDegrees,
            "acos" => Math.Acos(x) * toDegrees,
            "atan" => Math.Atan(x) * toDegrees,
            "sqrt" => x < 0 ? throw new ArithmeticException("Square root of a negative number is not real.") : Math.Sqrt(x),
            "ln" => x <= 0 ? throw new ArithmeticException("ln requires a positive number.") : Math.Log(x),
            "log" => x <= 0 ? throw new ArithmeticException("log requires a positive number.") : Math.Log10(x),
            "abs" => Math.Abs(x),
            "exp" => Math.Exp(x),
            "floor" => Math.Floor(x),
            "ceil" => Math.Ceiling(x),
            _ => throw new FormatException($"Unknown function: {name}")
        };

        if (!double.IsFinite(result))
            throw new ArithmeticException("Invalid mathematical result.");
        return result;
    }

    private static double Factorial(double x)
    {
        if (x < 0 || x > 170 || x != Math.Truncate(x))
            throw new ArithmeticException("Factorial is supported for whole numbers from 0 to 170.");
        double result = 1;
        for (int i = 2; i <= (int)x; i++) result *= i;
        return result;
    }

    private bool Match(char expected)
    {
        if (_position < _text.Length && _text[_position] == expected)
        {
            _position++;
            return true;
        }
        return false;
    }

    private void Expect(char expected)
    {
        if (!Match(expected))
            throw new FormatException($"Expected '{expected}'.");
    }

    private void SkipWhiteSpace()
    {
        while (_position < _text.Length && char.IsWhiteSpace(_text[_position])) _position++;
    }
}
