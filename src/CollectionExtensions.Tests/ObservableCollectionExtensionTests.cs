// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ObservableCollectionExtensionTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="ObservableCollectionExtension" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace CollectionExtensions.Tests;

/// <summary>
/// A class to test the <see cref="ObservableCollectionExtension"/> class.
/// </summary>
[TestClass]
public class ObservableCollectionExtensionTests
{
    /// <summary>
    /// Checks whether the clone carries the same values and can be changed without touching the original.
    /// </summary>
    [TestMethod]
    public void CloneReturnsACopyThatCanBeChangedIndependently()
    {
        var collection = new ObservableCollection<string> { "a", "b" };

        var clone = collection.Clone();
        clone.Add("c");

        Assert.AreEqual(2, collection.Count);
        CollectionAssert.AreEqual(new List<string> { "a", "b", "c" }, clone);
    }

    /// <summary>
    /// Checks whether a value is added once and the second call is ignored.
    /// </summary>
    [TestMethod]
    public void AddIfNotExistsAddsTheValueOnlyOnce()
    {
        var collection = new ObservableCollection<string>();
        collection.AddIfNotExists("a");
        collection.AddIfNotExists("a");
        collection.AddIfNotExists("b");

        CollectionAssert.AreEqual(new List<string> { "a", "b" }, collection);
    }

    /// <summary>
    /// Checks whether the new value takes the position of the old one instead of being appended.
    /// </summary>
    [TestMethod]
    public void UpdateValueReplacesTheValueAtItsIndex()
    {
        var collection = new ObservableCollection<string> { "a", "b", "c" };

        collection.UpdateValue("b", "x");

        CollectionAssert.AreEqual(new List<string> { "a", "x", "c" }, collection);
    }

    /// <summary>
    /// Checks whether the replacement is announced as such, which is what separates this collection from a list.
    /// </summary>
    [TestMethod]
    public void UpdateValueRaisesAReplaceNotification()
    {
        var collection = new ObservableCollection<string> { "a", "b" };
        var actions = new List<NotifyCollectionChangedAction>();
        collection.CollectionChanged += (_, e) => actions.Add(e.Action);

        collection.UpdateValue("b", "x");

        Assert.AreEqual(1, actions.Count);
        Assert.AreEqual(NotifyCollectionChangedAction.Replace, actions[0]);
    }

    /// <summary>
    /// Checks whether a value that isn't in the collection leaves it unchanged and silent. Up to version 1.0.7.0
    /// the index of minus one went straight into the indexer and produced an
    /// <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    [TestMethod]
    public void UpdateValueWithAnUnknownValueLeavesTheCollectionUnchangedAndRaisesNoNotification()
    {
        var collection = new ObservableCollection<string> { "a", "b" };
        var notificationCount = 0;
        collection.CollectionChanged += (_, _) => notificationCount++;

        collection.UpdateValue("zzz", "x");

        Assert.AreEqual(0, notificationCount);
        CollectionAssert.AreEqual(new List<string> { "a", "b" }, collection);
    }

    /// <summary>
    /// Checks whether a null replacement is refused instead of being written.
    /// </summary>
    [TestMethod]
    public void UpdateValueWithANullNewValueThrowsAnArgumentNullException()
    {
        var collection = new ObservableCollection<string> { "a" };

        Assert.ThrowsExactly<ArgumentNullException>(() => collection.UpdateValue("a", null!));
    }

    /// <summary>
    /// Checks whether an existing value is removed.
    /// </summary>
    [TestMethod]
    public void DeleteIfExistsRemovesTheValue()
    {
        var collection = new ObservableCollection<string> { "a", "b" };

        collection.DeleteIfExists("a");

        CollectionAssert.AreEqual(new List<string> { "b" }, collection);
    }

    /// <summary>
    /// Checks whether an unknown value leaves the collection alone.
    /// </summary>
    [TestMethod]
    public void DeleteIfExistsWithAnUnknownValueDoesNothing()
    {
        var collection = new ObservableCollection<string> { "a", "b" };

        collection.DeleteIfExists("zzz");

        CollectionAssert.AreEqual(new List<string> { "a", "b" }, collection);
    }

    /// <summary>
    /// Checks whether a single non null value is enough to make the answer false, and whether an empty collection
    /// answers true because the method is written with All.
    /// </summary>
    [TestMethod]
    public void AreValuesNullIsTrueOnlyIfEveryValueIsNull()
    {
        var allNull = new ObservableCollection<string?> { null, null };
        var oneFilled = new ObservableCollection<string?> { null, "b" };
        var empty = new ObservableCollection<string?>();

        Assert.IsTrue(allNull.AreValuesNull());
        Assert.IsFalse(oneFilled.AreValuesNull());
        Assert.IsTrue(empty.AreValuesNull());
    }
}
