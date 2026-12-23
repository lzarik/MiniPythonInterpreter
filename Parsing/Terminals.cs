using Grammar;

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

public class MultiplySymbol : Terminal
{
    public MultiplySymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.MULTIPLY) return null; 

        return new MultiplySymbol(token.Lexeme);
    }
}

public class DivideSymbol : Terminal
{
    public DivideSymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.DIVIDE) return null; 

        return new DivideSymbol(token.Lexeme);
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

public class LeftParenthesis : Terminal
{
    public LeftParenthesis(string symbol) : base(symbol)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.LPAREN) return null;

        return new LeftParenthesis(token.Lexeme);
    }
}

public class RightParenthesis : Terminal
{
    public RightParenthesis(string symbol) : base(symbol)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.RPAREN) return null;

        return new RightParenthesis(token.Lexeme);
    }
}