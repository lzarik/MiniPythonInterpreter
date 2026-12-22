using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata.Ecma335;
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

    public static Production Parse(List<Token> tokens, int current, out int end)
    {
        Expression expression = new Expression(tokens[current]);

        Terminal firstTerm = Term.Parse(tokens[current]);
        expression.Children.Add(firstTerm);
        current++;
        end = current;

        if(current >= tokens.Count) return expression;

        while(tokens[current].Definition == TokenType.WHITESPACE)
        {
            current++; 
        }

        if(tokens[current].Definition == TokenType.ADD || tokens[current].Definition == TokenType.SUBTRACT)
        {
            Production op = Operator.Parse(tokens[current]);
            current++; 
           

            while(tokens[current].Definition == TokenType.WHITESPACE)
            {
                current++; 
            }
            end = current;
            
            Production secondTerm = Expression.Parse(tokens, current, out end);

            expression.Children.Add(op);
            expression.Children.Add(secondTerm);
        }

        return expression;
    }
}

public class Statement : Production
{
    public Statement(Token token) : base(token)
    {
    }

    public static Production Parse(List<Token> tokens, int start, out int end)
    {
        return Expression.Parse(tokens, start, out end);
    }
}

public class Program
{
    public List<Production> Children;
    public Program()
    {
        Children = new List<Production>();
    }

    public static Production Parse(List<Token> tokens, int start, out int end)
    {
        return Statement.Parse(tokens, start, out end);
    }
}