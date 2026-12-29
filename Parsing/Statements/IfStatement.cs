using Grammar;

public class IfStatement : Production<IfStatement>, IParsableProduction
{
    public IfStatement() {}

    private static Dictionary<TokenType, GetTerminal> TokenTypeToProduction = new Dictionary<TokenType, GetTerminal>()
    {
        [TokenType.IF] = If.Parse,  
    };

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        IfStatement ifStatement = new IfStatement(); 
        Terminal keywordTerminal = TokenTypeToProduction.GetValueOrDefault(tokens[FIRST_TOKEN].Definition, null).Invoke(tokens[FIRST_TOKEN]);

        if(keywordTerminal == null) return null;

        tokens = tokens.Slice(1);
        
        // need to add the else in here, handled a little bit differently

        while(!tokens.IsEmpty && tokens[FIRST_TOKEN].Definition != TokenType.COLON)
        {
            while(tokens[FIRST_TOKEN].Definition == TokenType.WHITESPACE) tokens = tokens.Slice(1); 

            Production expression = Expression.Parse(ref tokens); 

            if(expression is null) return null; // need to fill this in with an error message instead

            ifStatement.Children.Add(expression);
        }

        Terminal colon = Colon.Parse(tokens[FIRST_TOKEN]);

        if(colon is null) throw new ArgumentException($"SyntaxError: Expected 'colon' found {tokens[FIRST_TOKEN].Definition}");
    
        tokens = tokens.Slice(1);
        ifStatement.Children.Add(colon);

        Production block = Block.Parse(ref tokens);
        ifStatement.Children.Add(block);

        return ifStatement;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class If : Terminal, IParsableTerminal
{
    public If(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.IF) return null;

        return new If(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Colon : Terminal, IParsableTerminal
{
    public Colon(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.COLON) return null;

        return new Colon(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
