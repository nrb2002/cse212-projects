public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    /// <summary>
    /// Problem 1: Update the Insert function of the Node class to only allow unique
    /// values to be added to the tree (thus creating a sorted set). 
    /// The Insert function is already written to correctly insert values 
    /// into the tree. 
    /// However, the current implementation will cause duplicate values to
    /// be added to the tree.
    /// </summary>
    /// <param name="value">The value to insert.</param>
    
    public void Insert(int value)
    {
        // TODO Start Problem 1

        if (value < Data)
        {
            // Check if value exists
            if (value == Data)
            {
                return; // Value already exists, do not insert duplicates
            }

            // Insert to the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else
        {
            // Insert to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    /// <summary>
    /// Problem 2: Implement the Contains function in the Node class. 
    /// This function is called by the Contains function in the 
    /// BinarySearchTree to search for a value in the tree. 
    /// If the value is found, true should be returned; 
    /// otherwise return false. Hint: study the Insert function. 
    /// You will need to use recursion to solve this problem.
    /// </summary>
    /// <param name="value">The value to search for.</param>
    /// <returns>true if the value is found, false otherwise.</returns>
    
    public bool Contains(int value)
    {
        // TODO Start Problem 2

        // Base case: if the current node's data matches the value, return true
        if (value == Data)
        {
            return true;
        }

        // Recursive case: search in the left or right subtree
        if (value < Data && Left != null)
        {
            return Left.Contains(value);
        }

        if (value > Data && Right != null)
        {
            return Right.Contains(value);
        }

        return false;
    }

    /// <summary>
    /// Problem 4: Implement the GetHeight function in the Node class to 
    /// get the height of the BinarySearchTree. 
    /// The height of any tree (or subtree) is defined as one plus the 
    /// height of either the left subtree or the right subtree (whichever 
    /// one is bigger). 
    /// If the tree has only the root node, then this would be 1 plus the 
    /// maximum height of either subtree which would be 0. 
    /// Therefore, the height of a tree with only the root node is 1. 
    /// You will need to use recursion to solve this problem.
    /// </summary>
    /// <returns>The height of the tree.</returns>
    /// 
    public int GetHeight()
    {
        // TODO Start Problem 4
        // return 0; // Replace this line with the correct return statement(s)

        int leftHeight = Left == null ? 0 : Left.GetHeight(); // If the left child is null, its height is 0; otherwise, get the height of the left subtree
        int rightHeight = Right == null ? 0 : Right.GetHeight(); // If the right child is null, its height is 0; otherwise, get the height of the right subtree

        return Math.Max(leftHeight, rightHeight) + 1; // The height of the current node is 1 plus the maximum height of its subtrees
    }
}