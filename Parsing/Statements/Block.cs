using Grammar;

public class Block : Production<Block>, IParsableProduction
{
    public Block() {}

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        if(tokens.IsEmpty) return null;

        Block block = new Block();
        
        Terminal newLine = NewLine.Parse(tokens[FIRST_TOKEN]);

        if(newLine == null) return null;

        tokens = tokens.Slice(1);

        Terminal? indent = tokens.IsEmpty ? null : Indent.Parse(tokens[FIRST_TOKEN]);

        if(indent == null) return null;

        tokens = tokens.Slice(1);

        while(!tokens.IsEmpty && tokens[FIRST_TOKEN].Definition is not TokenType.DEDENT)
        {
            while(tokens[FIRST_TOKEN].Definition == TokenType.WHITESPACE) tokens = tokens.Slice(1);

            Production statement = Statement.Parse(ref tokens);
            block.Children.Add(statement);
        }

        Terminal dedent = Dedent.Parse(tokens[FIRST_TOKEN]);

        block.Children.Add(dedent);
        tokens = tokens.Slice(1);
        
        return block;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class NewLine : Terminal, IParsableTerminal
{
    public NewLine(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.NEWLINE) return null;

        return new NewLine(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Indent : Terminal, IParsableTerminal
{
    public Indent(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.INDENT) return null;

        return new NewLine(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Dedent : Terminal, IParsableTerminal
{
    public Dedent(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.DEDENT) return null;

        return new NewLine(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Whitespace : Terminal, IParsableTerminal
{
    public Whitespace(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.WHITESPACE) return null;

        return new Whitespace(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
