
using System;
using System.Collections.Generic;

public class SetsIntersection_Tests
{
    public static void Run()
    {
        TestIntersectionWithCommonElements();
        TestIntersectionWithNoCommonElements();
        TestIntersectionWithIdenticalSets();
    }

    private static void TestIntersectionWithCommonElements()
    {
        var set1 = new HashSet<int> { 1, 2, 3 };
        var set2 = new HashSet<int> { 2, 3, 4 };

        var result = SetFunctions.FindIntersection(set1, set2);
        var expected = new HashSet<int> { 2, 3 };

        Console.WriteLine(result.SetEquals(expected)
            ? "PASS: Intersection with common elements"
            : "FAIL: Intersection with common elements");
    }

    private static void TestIntersectionWithNoCommonElements()
    {
        var set1 = new HashSet<int> { 1, 2 };
        var set2 = new HashSet<int> { 3, 4 };

        var result = SetFunctions.FindIntersection(set1, set2);
        var expected = new HashSet<int>();

        Console.WriteLine(result.SetEquals(expected)
            ? "PASS: Intersection with no common elements"
            : "FAIL: Intersection with no common elements");
    }

    private static void TestIntersectionWithIdenticalSets()
    {
        var set1 = new HashSet<int> { 1, 2, 3 };
        var set2 = new HashSet<int> { 1, 2, 3 };

        var result = SetFunctions.FindIntersection(set1, set2);
        var expected = new HashSet<int> { 1, 2, 3 };

        Console.WriteLine(result.SetEquals(expected)
            ? "PASS: Intersection with identical sets"
            : "FAIL: Intersection with identical sets");
    }
}
