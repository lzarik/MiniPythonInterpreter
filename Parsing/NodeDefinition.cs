using System.Reflection.Metadata.Ecma335;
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
}

public abstract class Production : Node
{
    public Token Token { get; private set; }
    public List<Terminal> Children;
    public Production(Token token)
    {
        Token = token;
        Children = new List<Terminal>();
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

public class Plus : Production
{
    public Plus(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.ADD) return null;

        return new Plus(token);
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

        return new Minus(token);
    }
}

public class Term : Production
{
    public Term(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        List<Func<Token, Terminal>> funcs = new List<Func<Token, Terminal>>()
        {
          Variable.Parse,
          Integer.Parse,
        };

        foreach(Func<Token, Terminal> function in funcs)
        {
            Terminal result = function.Invoke(token);

            if(result == null) continue;

            return result;
        }

        return null; 
    }
}

public class Operator : Production
{
    public Operator(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        List<Func<Token, Production>> funcs = new List<Func<Token, Production>>()
        {
          Plus.Parse,
          Minus.Parse,
        };

        foreach(Func<Token, Production> function in funcs)
        {
            Production result = function.Invoke(token);

            if(result == null) continue;

            return result;
        }

        return null; 
    }
}

public class Expression : Production
{
    public Expression(Token token) : base(token)
    {
    }

    public static Production Parse(List<Token> tokens)
    {
        Expression expression = new Expression(tokens[0]);

        return expression;
    }
}

public class Statement : Production
{
    public Statement(Token token) : base(token)
    {
    }

    public static Production Parse(List<Token> tokens)
    {
        return Expression.Parse(tokens);
    }
}

public class Program : Production
{
    public Program(Token token) : base(token)
    {
    }

    public static Production Parse(List<Token> tokens)
    {
        return Statement.Parse(tokens);
    }
}