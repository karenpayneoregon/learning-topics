using System.Text.Json;

namespace ClassLibrary1;

/// <summary>
/// Thread safe singleton responsible for creating
/// unique sequence for email subject.
/// </summary>
public sealed class ReferenceIncrementer
{
    private static readonly Lazy<ReferenceIncrementer> Lazy =
        new(() => new ReferenceIncrementer());

    public static ReferenceIncrementer Instance => Lazy.Value;

    private List<int> _baseList = [];
    public int Count { get; set; }

    public static int GetReferenceCount()
    {
        using var document = JsonDocument.Parse(File.ReadAllText("appsettings.json"));

        return document.RootElement[nameof(ReferenceIncrementer)][nameof(Count)].GetInt32();
    }

    /// <summary>
    /// Initializes the internal list with a sequence of integers starting from 1 up to the reference count.
    /// </summary>
    /// <remarks>
    /// This method retrieves the reference count from the application settings and populates the internal list.
    /// It is used internally to reset or initialize the list.
    /// </remarks>
    private void CreateList()
    {
        _baseList = [];

        var count = GetReferenceCount();

        for (var index = 1; index < count; index++)
        {
            _baseList.Add(index);
        }
    }


    /// <summary>
    /// Return a left padded number prefix with REF: 0001
    /// .Any ask if there are any values when called.
    /// </summary>
    /// <returns></returns>
    public string GetReferenceValue()
    {
        if (_baseList.Count == 0)
        {
            CreateList();
        }

        var number = _baseList.FirstOrDefault();
        _baseList.Remove(number);

        return $" REF: {number:D4}";

    }

    /// <summary>
    /// Instantiate List
    /// </summary>
    private ReferenceIncrementer()
    {
        CreateList();
    }
    /// <summary>
    /// Used to reset at a given time e.g. right before midnight,
    /// perhaps by a scheduled job.
    /// </summary>
    public void Reset()
    {
        CreateList();
    }
}