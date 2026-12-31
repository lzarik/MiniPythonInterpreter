using Grammar;

public class Block : Production<Block>, IParsableProduction
{
    public Block() {}

    public static Production Parse(TokenStream tokenStream)
    {
        Block block = new Block();
        
        block.Children.Add(tokenStream.Expect(TokenType.NEWLINE, "to end the statement"));
        block.Children.Add(tokenStream.Expect(TokenType.INDENT, "to start a block"));

        while(tokenStream.Peek().Definition != TokenType.DEDENT)
        {
            block.Children.Add(Statement.Parse(tokenStream));
        }

        block.Children.Add(tokenStream.Expect(TokenType.DEDENT, "to end a block"));
        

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
        //if(token.Definition != TokenType.WHITESPACE) return null;

        return new Whitespace(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
