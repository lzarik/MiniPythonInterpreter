public class Disjunction : Production<Disjunction>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Disjunction disjunction = new Disjunction();
        Production conjunction = Conjunction.Parse(tokenStream);

        disjunction.Children.Add(conjunction);

        if(tokenStream.Check(TokenType.EOF)) return disjunction;

        if(tokenStream.Peek().Lexeme == "or")
        {
            // handle the rest of the parse as many times necessary, maybe use a loop instead
            throw new NotImplementedException("You didn't handle the other case for disjunction");
        }

        return disjunction; 
    }

    public override ASTNode? ToAST()
    {
        if(Children.Count == 1)
        {
            return Children[0].ToAST(); 
        }
        else
        {
            throw new NotImplementedException();
        }
        
    }
}