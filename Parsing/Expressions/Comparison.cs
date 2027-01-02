
public class Comparison : Production<Comparison>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Comparison comparison = new Comparison();

        Production sum = Sum.Parse(tokenStream);
        comparison.Children.Add(sum);

        if(!(tokenStream.Peek().Definition == TokenType.EQUALSEQUALS)) return comparison; 

        comparison.Children.Add(CompareOp.Parse(tokenStream));
        comparison.Children.Add(Sum.Parse(tokenStream));

        return comparison;
    }

    public override ASTNode? ToAST()
    {
        if(Children.Count == 1)
        {
            return Children[0].ToAST();
        }
        CompareOp compareOpProduction = (CompareOp)Children[1];
        Terminal compareOpTerminal = (Terminal)compareOpProduction.Children[0];
        switch(compareOpTerminal.Token.Definition)
        {
            case TokenType.EQUALSEQUALS:
            {
                Equality equality = new Equality();
                equality.Children.Add(Children[0].ToAST());
                equality.Children.Add(Children[2].ToAST());

                return equality; 
            }
        }
        throw new NotImplementedException();
    }
}

public class Equality : ASTProduction;