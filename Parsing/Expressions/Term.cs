using Grammar;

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

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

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
