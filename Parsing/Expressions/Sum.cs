public class Sum : Production<Sum>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Sum sum = new Sum();

        Production term = Term.Parse(tokenStream);
        sum.Children.Add(term);

        if(tokenStream.Peek().Definition == TokenType.ADD || tokenStream.Peek().Definition == TokenType.SUBTRACT)
        {
            Terminal symbolTerminal = tokenStream.Expect(tokenStream.Peek().Definition, "to make a summation statement");
            Production secondTerm = Term.Parse(tokenStream);

            sum.Children.Add(symbolTerminal);
            sum.Children.Add(secondTerm);
        }

        return sum;
    }

    public override ASTNode? ToAST()
    {
        if(Children.Count == 1)
        {
            return Children[0].ToAST();
        }
        else
        {
            Terminal childTerminal = (Terminal)Children[1];
            if(childTerminal.Token.Definition == TokenType.ADD)
            {
                AddAST addAST = new AddAST();
                addAST.Children.Add(Children[0].ToAST());
                addAST.Children.Add(Children[2].ToAST());

                return addAST; 
            }
            else
            {
                SubtractAST subtractAST = new SubtractAST();
                subtractAST.Children.Add(Children[0].ToAST());
                subtractAST.Children.Add(Children[2].ToAST());

                return subtractAST; 
            }
        }
    }
}

public class SumAST : ASTProduction
{
    public SumAST(List<ASTNode> nodes)
    {
        this.Children = nodes;
    }
}

public class AddAST : ASTProduction;
public class SubtractAST : ASTProduction;