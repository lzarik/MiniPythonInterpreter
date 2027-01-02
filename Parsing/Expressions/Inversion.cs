public class Inversion : Production<Inversion>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Inversion inversion = new Inversion();

        if(tokenStream.Peek().Lexeme == "not")
        {
            throw new NotImplementedException("You have not implemented this yet in inversion");
        }
        else
        {
            Production comparison = Comparison.Parse(tokenStream);
            inversion.Children.Add(comparison);

            return inversion; 
        }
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