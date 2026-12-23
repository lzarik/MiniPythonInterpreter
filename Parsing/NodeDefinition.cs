using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using Grammar;

public abstract class Node
{
    public Node() {}
}
public abstract class Terminal : Node
{
    public string Symbol { get; private set; }
    public Terminal(string symbol)
    {
        this.Symbol = symbol;
    }

    public override string ToString()
    {
        return $"{GetType().Name}: \"{Symbol}\"";
    }
}

public abstract class Production : Node
{
    public Token Token { get; private set; }
    public List<Node> Children;
    public Production(Token token)
    {
        Token = token;
        Children = new List<Node>();
    }

    public override string ToString()
    {
        return GetType().Name;
    }
}

public class Integer : Terminal
{
    public Integer(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.NUMBER) return null; 

        return new Integer(token.Lexeme);
    }
}

public class PlusSymbol : Terminal
{
    public PlusSymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.ADD) return null; 

        return new PlusSymbol(token.Lexeme);
    }
}

public class MinusSymbol : Terminal
{
    public MinusSymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.SUBTRACT) return null; 

        return new MinusSymbol(token.Lexeme);
    }
}


public class Variable : Terminal
{
    public Variable(string symbol) : base(symbol)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.VARIABLE) return null; 

        return new Variable(token.Lexeme);
    }
}

public class Whitespace : Terminal
{
    public Whitespace(string symbol) : base(symbol)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.WHITESPACE) return null;

        return new Whitespace(token.Lexeme);
    }
}

public class Plus : Production
{
    public Plus(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.ADD) return null;

        Plus plus = new Plus(token);
        plus.Children.Add(PlusSymbol.Parse(token));

        return plus;
    }
}

public class Minus : Production
{
    public Minus(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.SUBTRACT) return null;

        Minus minus = new Minus(token);
        minus.Children.Add(MinusSymbol.Parse(token));

        return minus;
    }
}

public class Term : Production
{
    public Term(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        Term term = new Term(token);

        List<Func<Token, Terminal>> funcs = new List<Func<Token, Terminal>>()
        {
          Variable.Parse,
          Integer.Parse,
        };

        foreach(Func<Token, Terminal> function in funcs)
        {
            Terminal result = function.Invoke(token);

            if(result == null) continue;

            term.Children.Add(result);

            return term;
        }

        return null; 
    }
}

public class Operation : Production
{
    public Operation(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        Operation operation = new Operation(token); 

        List<Func<Token, Production>> funcs = new List<Func<Token, Production>>()
        {
          Plus.Parse,
          Minus.Parse,
        };

        foreach(Func<Token, Production> function in funcs)
        {
            Production result = function.Invoke(token);

            if(result == null) continue;

            operation.Children.Add(result);

            return operation;
        }

        return null; 
    }
}

public delegate Production GetNode(ref ReadOnlySpan<Token> tokens);

public class Expression : Production
{
    public Expression(Token token) : base(token)
    {
    }

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Expression expression = new Expression(tokens[0]);

        Production firstTerm = Term.Parse(tokens[0]);
        expression.Children.Add(firstTerm);
        tokens = tokens.Slice(1);

        if(tokens.IsEmpty) 
        {

            return expression;
        }

        while(tokens[0].Definition == TokenType.WHITESPACE)
        {
            tokens = tokens.Slice(1);
        }

        if(tokens[0].Definition == TokenType.ADD || tokens[0].Definition == TokenType.SUBTRACT)
        {
            Production op = Operation.Parse(tokens[0]);
            tokens = tokens.Slice(1);
           

            while(tokens[0].Definition == TokenType.WHITESPACE)
            {
                tokens = tokens.Slice(1);
            }
            
            Production secondTerm = Expression.Parse(ref tokens);

            expression.Children.Add(op);
            expression.Children.Add(secondTerm);
        }

        return expression;
    }
}

public class Assignment : Production
{
    public Assignment(Token token) : base(token) {}

    public static Production Parse(ReadOnlySpan<Token> tokens)
    {
        Terminal variableName = Variable.Parse(tokens[0]);

        if(variableName == null) return null;

        Assignment assignment = new Assignment(tokens[0]);
        tokens = tokens.Slice(1);

        return assignment;
    }
}

public class Statement : Production
{
    public Statement(Token token) : base(token)
    {
    }

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        GetNode getNode = Expression.Parse;

        List<GetNode> tryParses = new List<GetNode>()
        {
            Expression.Parse,
        };

        foreach(GetNode parse in tryParses)
        {
            Production output = parse.Invoke(ref tokens);

            if(output == null) continue;

            return output;
        }

        return null;
    }
}

public class Program
{
    public List<Production> Children;
    public Program()
    {
        Children = new List<Production>();
    }

    public static Production Parse(ReadOnlySpan<Token> tokens)
    {
        return Statement.Parse(ref tokens);
    }
}