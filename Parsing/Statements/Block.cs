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