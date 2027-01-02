public class Conjunction : Production<Conjunction>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Conjunction conjunction = new Conjunction();
        Production inversion = Inversion.Parse(tokenStream);
        conjunction.Children.Add(inversion);

        if(tokenStream.Check(TokenType.EOF)) return conjunction;

        if(tokenStream.Peek().Lexeme == "and")
        {
             // handle the rest of the parse as many times necessary, maybe use a loop instead
            throw new NotImplementedException("You didn't handle the other case for conjunction");
        }

        return conjunction; 
    }

    public override ASTNode? ToAST()
    {
        if(Children.Count == 1)
        {
            return Children[0].ToAST();
        }
        throw new NotImplementedException();
    }
}