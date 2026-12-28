using Grammar;

public class Block : Production<Block>, IParsableProduction
{
    public Block() {}

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        if(tokens.IsEmpty) return null;

        ReadOnlySpan<Token> rest = tokens; // working copy: tokens only moves when we succeed

        Block block = new Block();
        
        Terminal newLine = NewLine.Parse(rest[0]);

        if(newLine == null) return null;

        rest = rest.Slice(1);

        Terminal? indent = rest.IsEmpty ? null : NewLine.Parse(rest[0]);

        if(indent == null) return null;

        rest = rest.Slice(1);

        Production assignment = Assignment.Parse(ref rest);

        if(assignment == null) return null;

        tokens = rest;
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
