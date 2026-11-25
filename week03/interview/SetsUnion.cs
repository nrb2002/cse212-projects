
using System.Collections.Generic;

public class SetsUnion
{
    // Find union of two sets
    public static HashSet<int> Run(int[] setA, int[] setB)
    {
        HashSet<int> unionSet = new HashSet<int>();

        foreach (int item in setA)
        {
            // Add item to the union set
            unionSet.Add(item);
        }

        foreach (int item in setB)
        {
            // Add item to the union set
            unionSet.Add(item);
        }

        // Return the union set
        return unionSet;
    }
}
