
using System;
using System.Collections.Generic;

public class SetsUnion_Tests
{
    public static void Run()
    {
        TestUnionWithOverlappingElements();
        TestUnionWithNoOverlappingElements();
        TestUnionWithEmptySet();
    }

    private static void TestUnionWithOverlappingElements()
    {
        var set1 = new HashSet<int> { 1, 2, 3 };
        var set2 = new HashSet<int> { 2, 3, 4 };

        var result = SetFunctions.FindUnion(set1, set2);
        var expected = new HashSet<int> { 1, 2, 3, 4 };

        Console.WriteLine(result.SetEquals(expected)
            ? "PASS: Union with overlapping elements"
            : "FAIL: Union with overlapping elements");
    }

    private static void TestUnionWithNoOverlappingElements()
    {
        var set1 = new HashSet<int> { 1, 2 };
        var set2 = new HashSet<int> { 3, 4 };

        var result = SetFunctions.FindUnion(set1, set2);
        var expected = new HashSet<int> { 1, 2, 3, 4 };

        Console.WriteLine(result.SetEquals(expected)
            ? "PASS: Union with no overlapping elements"
            : "FAIL: Union with no overlapping elements");
    }

    private static void TestUnionWithEmptySet()
    {
        var set1 = new HashSet<int>();
        var set2 = new HashSet<int> { 5, 6 };

        var result = SetFunctions.FindUnion(set1, set2);
        var expected = new HashSet<int> { 5, 6 };

        Console.WriteLine(result.SetEquals(expected)
            ? "PASS: Union with an empty set"
            : "FAIL: Union with an empty set");
    }
}
