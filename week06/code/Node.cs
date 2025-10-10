public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    public void Insert(int value)
    {
        if (value == Data)
        {
            return;
        }

        if (value < Data)
        {
            // Inserir à esquerda
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else // O valor é maior que Data
        {
            // Inserir à direita
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    public bool Contains(int value)
    {
        if (value == Data)
        {
            return true;
        }

        if (value < Data)
        {
            if (Left is null)
                return false;
            else
                return Left.Contains(value);
        }
        else 
        {
            if (Right is null)
                return false;
            else
                return Right.Contains(value);
        }
    }

    public int GetHeight()
     {
        // Calcula a altura da subárvore esquerda. Se Left for null, a altura é 0.
        int leftHeight = Left?.GetHeight() ?? 0;

        // Calcula a altura da subárvore direita. Se Right for null, a altura é 0.
        int rightHeight = Right?.GetHeight() ?? 0;

        // A altura do nó atual é 1 (para contar a si mesmo) mais a altura da maior subárvore.
        return 1 + Math.Max(leftHeight, rightHeight);
    }
}