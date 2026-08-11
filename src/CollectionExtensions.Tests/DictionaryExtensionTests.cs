// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DictionaryExtensionTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="DictionaryExtension" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace CollectionExtensions.Tests;

/// <summary>
/// A class to test the <see cref="DictionaryExtension"/> class.
/// </summary>
[TestClass]
public class DictionaryExtensionTests
{
    /// <summary>
    /// Checks whether the clone carries the same entries and can be changed without touching the original.
    /// </summary>
    [TestMethod]
    public void CloneReturnsACopyThatCanBeChangedIndependently()
    {
        var dictionary = new Dictionary<string, string>
        {
            { "a", "abc" },
            { "b", "def" }
        };

        var clone = dictionary.Clone();
        clone.Add("c", "ghi");
        clone["a"] = "changed";

        Assert.AreEqual(2, dictionary.Count);
        Assert.AreEqual("abc", dictionary["a"]);
        Assert.AreEqual(3, clone.Count);
        Assert.AreEqual("changed", clone["a"]);
    }

    /// <summary>
    /// Checks whether a key is added once and the second call keeps the value that is already stored.
    /// </summary>
    [TestMethod]
    public void AddIfNotExistsAddsTheKeyOnlyOnceAndKeepsTheFirstValue()
    {
        var dictionary = new Dictionary<string, string>();
        dictionary.AddIfNotExists("a", "abc");
        dictionary.AddIfNotExists("a", "second");

        Assert.AreEqual(1, dictionary.Count);
        Assert.AreEqual("abc", dictionary["a"]);
    }

    /// <summary>
    /// Checks whether the value of an existing key is replaced.
    /// </summary>
    [TestMethod]
    public void UpdateSetsTheValueOfAnExistingKey()
    {
        var dictionary = new Dictionary<string, string>
        {
            { "a", "abc" }
        };

        dictionary.Update("a", "def");

        Assert.AreEqual(1, dictionary.Count);
        Assert.AreEqual("def", dictionary["a"]);
    }

    /// <summary>
    /// Checks whether an unknown key is added instead of being rejected. The method writes through the indexer,
    /// which adds what it doesn't find, so "update" also covers the insert.
    /// </summary>
    [TestMethod]
    public void UpdateAddsAKeyThatIsNotStoredYet()
    {
        var dictionary = new Dictionary<string, string>();
        dictionary.Update("a", "abc");

        Assert.AreEqual(1, dictionary.Count);
        Assert.AreEqual("abc", dictionary["a"]);
    }

    /// <summary>
    /// Checks whether the overload taking a <see cref="KeyValuePair{TKey,TValue}"/> writes the same way.
    /// </summary>
    [TestMethod]
    public void UpdateWithAKeyValuePairSetsTheValue()
    {
        var dictionary = new Dictionary<string, string>
        {
            { "a", "abc" }
        };

        dictionary.Update(new KeyValuePair<string, string>("a", "def"));

        Assert.AreEqual("def", dictionary["a"]);
    }

    /// <summary>
    /// Checks whether a null value is refused instead of being written.
    /// </summary>
    [TestMethod]
    public void UpdateWithANullValueThrowsAnArgumentNullException()
    {
        var dictionary = new Dictionary<string, string>
        {
            { "a", "abc" }
        };

        Assert.ThrowsExactly<ArgumentNullException>(() => dictionary.Update("a", null!));
    }

    /// <summary>
    /// Checks whether an existing key is removed.
    /// </summary>
    [TestMethod]
    public void DeleteIfExistsKeyRemovesTheKey()
    {
        var dictionary = new Dictionary<string, string>
        {
            { "a", "abc" },
            { "b", "def" }
        };

        dictionary.DeleteIfExistsKey("a");

        Assert.AreEqual(1, dictionary.Count);
        Assert.IsFalse(dictionary.ContainsKey("a"));
    }

    /// <summary>
    /// Checks whether an unknown key leaves the dictionary alone.
    /// </summary>
    [TestMethod]
    public void DeleteIfExistsKeyWithAnUnknownKeyDoesNothing()
    {
        var dictionary = new Dictionary<string, string>
        {
            { "a", "abc" }
        };

        dictionary.DeleteIfExistsKey("z");

        Assert.AreEqual(1, dictionary.Count);
        Assert.AreEqual("abc", dictionary["a"]);
    }

    /// <summary>
    /// Checks whether the single entry carrying the value is removed.
    /// </summary>
    [TestMethod]
    public void DeleteIfExistsValueRemovesTheEntryCarryingTheValue()
    {
        var dictionary = new Dictionary<string, string>
        {
            { "a", "abc" },
            { "b", "def" }
        };

        dictionary.DeleteIfExistsValue("def");

        Assert.AreEqual(1, dictionary.Count);
        Assert.IsTrue(dictionary.ContainsKey("a"));
    }

    /// <summary>
    /// Checks whether a value stored under several keys removes all of those entries. Up to version 1.0.7.0 this
    /// threw an <see cref="ArgumentException"/> instead, because the lookup insisted on exactly one match.
    /// </summary>
    [TestMethod]
    public void DeleteIfExistsValueRemovesEveryEntryCarryingTheValue()
    {
        var dictionary = new Dictionary<string, string>
        {
            { "a", "same" },
            { "b", "other" },
            { "c", "same" }
        };

        dictionary.DeleteIfExistsValue("same");

        Assert.AreEqual(1, dictionary.Count);
        Assert.IsTrue(dictionary.ContainsKey("b"));
    }

    /// <summary>
    /// Checks whether a null value is removed. Up to version 1.0.7.0 this threw an
    /// <see cref="ArgumentOutOfRangeException"/>, because the containment check saw the null value while the
    /// following lookup skipped it and then found no key at all.
    /// </summary>
    [TestMethod]
    public void DeleteIfExistsValueRemovesTheEntryCarryingANullValue()
    {
        var dictionary = new Dictionary<string, string?>
        {
            { "a", null },
            { "b", "def" }
        };

        dictionary.DeleteIfExistsValue(null);

        Assert.AreEqual(1, dictionary.Count);
        Assert.IsTrue(dictionary.ContainsKey("b"));
    }

    /// <summary>
    /// Checks whether an unknown value leaves the dictionary alone.
    /// </summary>
    [TestMethod]
    public void DeleteIfExistsValueWithAnUnknownValueDoesNothing()
    {
        var dictionary = new Dictionary<string, string>
        {
            { "a", "abc" }
        };

        dictionary.DeleteIfExistsValue("zzz");

        Assert.AreEqual(1, dictionary.Count);
        Assert.AreEqual("abc", dictionary["a"]);
    }

    /// <summary>
    /// Checks whether a single non null value is enough to make the answer false.
    /// </summary>
    [TestMethod]
    public void AreValuesNullIsTrueOnlyIfEveryValueIsNull()
    {
        var allNull = new Dictionary<string, string?>
        {
            { "a", null },
            { "b", null }
        };

        var oneFilled = new Dictionary<string, string?>
        {
            { "a", null },
            { "b", "def" }
        };

        Assert.IsTrue(allNull.AreValuesNull());
        Assert.IsFalse(oneFilled.AreValuesNull());
    }

    /// <summary>
    /// Checks whether the answer is false as soon as the dictionary holds an entry. The key type is constrained to
    /// notnull, so a key can never be null and the method is in practice an "is empty" check.
    /// </summary>
    [TestMethod]
    public void AreKeysNullIsFalseAsSoonAsTheDictionaryHasAnEntry()
    {
        var dictionary = new Dictionary<string, string>
        {
            { "a", "abc" }
        };

        Assert.IsFalse(dictionary.AreKeysNull());
    }

    /// <summary>
    /// Checks whether both checks answer true on an empty dictionary. They are written with All, which is
    /// vacuously true on an empty sequence.
    /// </summary>
    [TestMethod]
    public void AreKeysNullAndAreValuesNullAreTrueForAnEmptyDictionary()
    {
        var dictionary = new Dictionary<string, string>();

        Assert.IsTrue(dictionary.AreKeysNull());
        Assert.IsTrue(dictionary.AreValuesNull());
    }
}
