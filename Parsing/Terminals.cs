using Grammar;

public class Integer : Terminal, IParsableTerminal
{
    public Integer(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.NUMBER) return null; 

        return new Integer(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        return new Int(int.Parse(Symbol));
    }
}

public class PlusSymbol : Terminal, IParsableTerminal
{
    public PlusSymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.ADD) return null; 

        return new PlusSymbol(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        return new PlusAST();
    }
}

public class MinusSymbol : Terminal, IParsableTerminal
{
    public MinusSymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.SUBTRACT) return null; 

        return new MinusSymbol(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class MultiplySymbol : Terminal, IParsableTerminal
{
    public MultiplySymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.MULTIPLY) return null; 

        return new MultiplySymbol(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class DivideSymbol : Terminal, IParsableTerminal
{
    public DivideSymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.DIVIDE) return null; 

        return new DivideSymbol(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}


public class Variable : Terminal, IParsableTerminal
{
    public Variable(string symbol) : base(symbol)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.VARIABLE) return null; 

        return new Variable(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Whitespace : Terminal, IParsableTerminal
{
    public Whitespace(string symbol) : base(symbol)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.WHITESPACE) return null;

        return new Whitespace(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class LeftParenthesis : Terminal, IParsableTerminal
{
    public LeftParenthesis(string symbol) : base(symbol)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.LPAREN) return null;

        return new LeftParenthesis(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class RightParenthesis : Terminal, IParsableTerminal
{
    public RightParenthesis(string symbol) : base(symbol)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.RPAREN) return null;

        return new RightParenthesis(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}