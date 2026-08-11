// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ListExtensionTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="ListExtension" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace CollectionExtensions.Tests;

/// <summary>
/// A class to test the <see cref="ListExtension"/> class.
/// </summary>
[TestClass]
public class ListExtensionTests
{
    /// <summary>
    /// Checks whether the clone carries the same values and can be changed without touching the original.
    /// </summary>
    [TestMethod]
    public void CloneReturnsACopyThatCanBeChangedIndependently()
    {
        var list = new List<string> { "a", "b" };

        var clone = list.Clone();
        clone.Add("c");

        Assert.AreEqual(2, list.Count);
        CollectionAssert.AreEqual(new List<string> { "a", "b", "c" }, clone);
    }

    /// <summary>
    /// Checks whether cloning a null list is reported as an <see cref="ArgumentNullException"/> instead of a
    /// <see cref="NullReferenceException"/>. Of the three clone methods this is the only one with that guard.
    /// </summary>
    [TestMethod]
    public void CloneOfANullListThrowsAnArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => ((List<string>)null!).Clone());
    }

    /// <summary>
    /// Checks whether a value is added once and the second call is ignored.
    /// </summary>
    [TestMethod]
    public void AddIfNotExistsAddsTheValueOnlyOnce()
    {
        var list = new List<string>();
        list.AddIfNotExists("a");
        list.AddIfNotExists("a");
        list.AddIfNotExists("b");

        CollectionAssert.AreEqual(new List<string> { "a", "b" }, list);
    }

    /// <summary>
    /// Checks whether the new value takes the position of the old one instead of being appended.
    /// </summary>
    [TestMethod]
    public void UpdateValueReplacesTheValueAtItsIndex()
    {
        var list = new List<string> { "a", "b", "c" };

        list.UpdateValue("b", "x");

        CollectionAssert.AreEqual(new List<string> { "a", "x", "c" }, list);
    }

    /// <summary>
    /// Checks whether a value that isn't in the list leaves the list unchanged. Up to version 1.0.7.0 the index of
    /// minus one went straight into the indexer and produced an <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    [TestMethod]
    public void UpdateValueWithAnUnknownValueLeavesTheListUnchanged()
    {
        var list = new List<string> { "a", "b" };

        list.UpdateValue("zzz", "x");

        CollectionAssert.AreEqual(new List<string> { "a", "b" }, list);
    }

    /// <summary>
    /// Checks whether a null replacement is refused instead of being written.
    /// </summary>
    [TestMethod]
    public void UpdateValueWithANullNewValueThrowsAnArgumentNullException()
    {
        var list = new List<string> { "a" };

        Assert.ThrowsExactly<ArgumentNullException>(() => list.UpdateValue("a", null!));
    }

    /// <summary>
    /// Checks whether an existing value is removed.
    /// </summary>
    [TestMethod]
    public void DeleteIfExistsRemovesTheValue()
    {
        var list = new List<string> { "a", "b" };

        list.DeleteIfExists("a");

        CollectionAssert.AreEqual(new List<string> { "b" }, list);
    }

    /// <summary>
    /// Checks whether only the first of several equal values is removed. The method passes the work on to
    /// <see cref="List{T}.Remove"/>, which stops after the first hit.
    /// </summary>
    [TestMethod]
    public void DeleteIfExistsRemovesOnlyTheFirstOccurrence()
    {
        var list = new List<string> { "a", "b", "a" };

        list.DeleteIfExists("a");

        CollectionAssert.AreEqual(new List<string> { "b", "a" }, list);
    }

    /// <summary>
    /// Checks whether an unknown value leaves the list alone.
    /// </summary>
    [TestMethod]
    public void DeleteIfExistsWithAnUnknownValueDoesNothing()
    {
        var list = new List<string> { "a", "b" };

        list.DeleteIfExists("zzz");

        CollectionAssert.AreEqual(new List<string> { "a", "b" }, list);
    }

    /// <summary>
    /// Checks whether a single non null value is enough to make the answer false.
    /// </summary>
    [TestMethod]
    public void AreValuesNullIsTrueOnlyIfEveryValueIsNull()
    {
        var allNull = new List<string?> { null, null };
        var oneFilled = new List<string?> { null, "b" };

        Assert.IsTrue(allNull.AreValuesNull());
        Assert.IsFalse(oneFilled.AreValuesNull());
    }

    /// <summary>
    /// Checks whether the answer is true on an empty list. The method is written with All, which is vacuously true
    /// on an empty sequence.
    /// </summary>
    [TestMethod]
    public void AreValuesNullIsTrueForAnEmptyList()
    {
        var list = new List<string>();

        Assert.IsTrue(list.AreValuesNull());
    }
}
