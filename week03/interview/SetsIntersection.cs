
using System.Collections.Generic;
using System.Linq;

public class SetsIntersection
{
    // Find intersection of two sets
    public static HashSet<int> Run(int[] setA, int[] setB)
    {
        HashSet<int> intersectionSet = new HashSet<int>();

        // Loop through the first set and check if each element exists in the second set
        foreach (int item in setA)
        {
            // If the item exists in setB, add it to the intersection set
            if (setB.Contains(item))
            {
                intersectionSet.Add(item);
            }
        }

        // Return the intersection set
        return intersectionSet;
    }
}
