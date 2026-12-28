using Grammar;

public class Term : Production<Term>, IParsableProduction
{
    public Term()
    {
    }

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {

        throw new NotImplementedException("Need to fix the implementation for term");
        Term term = new Term();

        List<Func<Token, Terminal>> funcs = new List<Func<Token, Terminal>>()
        {
          Variable.Parse,
          Integer.Parse,
        };

        foreach(Func<Token, Terminal> function in funcs)
        {
            Terminal result = function.Invoke(tokens[0]);

            if(result == null) continue;

            term.Children.Add(result);

            return term;
        }

        return null; 
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class Integer : Terminal, IParsableTerminal
{
    public Integer(Token token) : base(token) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.NUMBER) return null; 

        return new Integer(token);
    }

    public override ASTNode? ToAST()
    {
        return new Int(int.Parse(Token.Lexeme));
    }
}

public class Variable : Terminal, IParsableTerminal
{
    public Variable(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.VARIABLE) return null; 

        return new Variable(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
