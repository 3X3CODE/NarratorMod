namespace NarratorMod.API;

public class NarrationEntryDatabase
{
    private Dictionary<string, NarrationEntryNormal> _entriesByExactKey = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, List<NarrationEntryNormal>> _groupedEntries = new(StringComparer.OrdinalIgnoreCase);

    public int EntryCount => _entriesByExactKey.Count;
    
    private Random _random = new();

    /// <summary>
    /// Adds a populated entry to the database and builds prefix index.
    /// </summary>
    public void AddEntry(NarrationEntryNormal entry)
    {
        if (entry == null || string.IsNullOrWhiteSpace(entry.Key)) return;
        
        string cleanKey = entry.Key;
        _entriesByExactKey[cleanKey] = entry;
        
        //Info(cleanKey);
        
        string groupKey = cleanKey;
        int lastUnderscore = cleanKey.LastIndexOf('.');
        if (lastUnderscore > 0)
        {
            groupKey = cleanKey.Substring(0, lastUnderscore);
        }

        if (!_groupedEntries.ContainsKey(groupKey))
        {
            _groupedEntries[groupKey] = new List<NarrationEntryNormal>();
        }
        _groupedEntries[groupKey].Add(entry);
        //Info(groupKey);
    }

    public NarrationEntryNormal GetEntry(string key)
    {
        //Info(key);
        if (string.IsNullOrWhiteSpace(key)) return null;
        string clean = $"{NarratorRegistry.ActiveLanguage}.{key.ToLower()}";

        //Info(clean);
        
        // Direct match check
        if (_entriesByExactKey.TryGetValue(clean, out var exactMatch))
        {
            if (IsAllowed(exactMatch)) return exactMatch;
        }

        // Fall back to prefix group match
        if (_groupedEntries.TryGetValue(clean, out var group) && group.Count > 0)
        {
            var filtered =
                group.Where(IsAllowed).ToList();

            if (filtered.Count == 0) return null;
            return filtered[_random.Next(filtered.Count)];
        }

        return null;
    }
    
    private static bool IsAllowed(NarrationEntryNormal entry)
        => NarratorRegistry.AllowSwear || !entry.ContainsSwearWords;

    public IReadOnlyCollection<NarrationEntryNormal> GetAllEntries() => _entriesByExactKey.Values;

    public void Dispose()
    {
        _entriesByExactKey.Clear();
        _groupedEntries.Clear();
    }
}