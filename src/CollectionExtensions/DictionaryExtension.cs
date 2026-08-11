// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DictionaryExtension.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   An extension for the <see cref="Dictionary{TKey,TValue}" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace CollectionExtensions;

/// <summary>
/// An extension for the <see cref="Dictionary{TKey,TValue}"/> class.
/// </summary>
public static class DictionaryExtension
{
    /// <summary>
    /// Clones the dictionary.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="dictionary">The dictionary.</param>
    /// <returns>A new <see cref="Dictionary{TKey,TValue}"/>.</returns>
    public static Dictionary<TKey, TValue> Clone<TKey, TValue>(this Dictionary<TKey, TValue> dictionary) where TKey : notnull
    {
        return dictionary.ToDictionary(val => val.Key, val => val.Value);
    }

    /// <summary>
    /// Adds a value if it doesn't exist yet.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="dictionary">The dictionary.</param>
    /// <param name="key">The key.</param>
    /// <param name="value">The value.</param>
    public static void AddIfNotExists<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key, TValue value) where TKey : notnull
    {
        CheckDictionaryIsNull(dictionary);

        if (!dictionary.ContainsKey(key))
        {
            dictionary.Add(key, value);
        }
    }

    /// <summary>
    /// Updates a value.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="dictionary">The dictionary.</param>
    /// <param name="key">The key.</param>
    /// <param name="value">The value.</param>
    public static void Update<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key, TValue value) where TKey : notnull
    {
        CheckDictionaryIsNull(dictionary);
        CheckKeyValuePairIsNull(key, value);
        dictionary[key] = value;
    }

    /// <summary>
    /// Updates a key value pair.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="dictionary">The dictionary.</param>
    /// <param name="pair">The key value pair.</param>
    public static void Update<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, KeyValuePair<TKey, TValue> pair) where TKey : notnull
    {
        CheckDictionaryIsNull(dictionary);
        CheckKeyValuePairIsNull(pair);
        dictionary[pair.Key] = pair.Value;
    }

    /// <summary>
    /// Deletes the key if it exists.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="dictionary">The dictionary.</param>
    /// <param name="key">The key.</param>
    public static void DeleteIfExistsKey<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key) where TKey : notnull
    {
        CheckDictionaryIsNull(dictionary);

        if (dictionary.ContainsKey(key))
        {
            dictionary.Remove(key);
        }
    }

    /// <summary>
    /// Deletes a value if it exists. If the value is stored under more than one key, every one of
    /// those entries is removed. If it isn't stored at all, the dictionary is left unchanged.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="dictionary">The dictionary.</param>
    /// <param name="value">The value.</param>
    public static void DeleteIfExistsValue<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TValue value) where TKey : notnull
    {
        CheckDictionaryIsNull(dictionary);

        foreach (var key in dictionary.GetKeysFromValue(value))
        {
            dictionary.Remove(key);
        }
    }

    /// <summary>
    /// Checks whether all values are <c>null</c> or not.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="dictionary">The dictionary.</param>
    /// <returns><c>true</c> if all values are <c>null</c>.</returns>
    public static bool AreValuesNull<TKey, TValue>(this Dictionary<TKey, TValue> dictionary) where TKey : notnull
    {
        CheckDictionaryIsNull(dictionary);
        return dictionary.All(x => x.Value is null);
    }

    /// <summary>
    /// Checks whether all keys are <c>null</c> or not.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="dictionary">The dictionary.</param>
    /// <returns><c>true</c> if all keys are <c>null</c>.</returns>
    public static bool AreKeysNull<TKey, TValue>(this Dictionary<TKey, TValue> dictionary) where TKey : notnull
    {
        CheckDictionaryIsNull(dictionary);
        return dictionary.All(x => x.Key is null);
    }

    /// <summary>
    /// Gets all keys that carry the given value. The comparison is the one
    /// <see cref="Dictionary{TKey,TValue}.ContainsValue"/> uses, so a <c>null</c> value is matched too.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="dictionary">The dictionary.</param>
    /// <param name="value">The value.</param>
    /// <returns>A <see cref="List{T}"/> of the found keys, empty if the value isn't stored at all.</returns>
    private static List<TKey> GetKeysFromValue<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TValue value) where TKey : notnull
    {
        return dictionary.Where(pair => EqualityComparer<TValue>.Default.Equals(pair.Value, value)).Select(pair => pair.Key).ToList();
    }

    /// <summary>
    /// Checks whether the dictionary is <c>null</c>.
    /// </summary>
    /// <typeparam name="TKey">The key value type.</typeparam>
    /// <typeparam name="TValue">The value value type.</typeparam>
    /// <param name="dictionary">The dictionary.</param>
    private static void CheckDictionaryIsNull<TKey, TValue>(this Dictionary<TKey, TValue> dictionary) where TKey : notnull
    {
        if (dictionary is null)
        {
            throw new ArgumentNullException(nameof(dictionary));
        }
    }

    /// <summary>
    /// Checks whether the value pair is <c>null</c>.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="pair">The key value pair.</param>
    private static void CheckKeyValuePairIsNull<TKey, TValue>(KeyValuePair<TKey, TValue> pair)
    {
        if (pair.Key is null || pair.Value is null)
        {
            throw new ArgumentNullException(nameof(pair));
        }
    }

    /// <summary>
    /// Checks whether the value pair is <c>null</c>.
    /// </summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="key">The key.</param>
    /// <param name="value">The value.</param>
    private static void CheckKeyValuePairIsNull<TKey, TValue>(TKey key, TValue value)
    {
        if (key is null)
        {
            throw new ArgumentNullException(nameof(key));
        }

        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }
    }
}
