using System.Text.Json;

namespace ClassLibrary1;

/// <summary>
/// Provides extension methods for working with <see cref="JsonElement"/>.
/// </summary>
public static class JsonElementExtensions
{
    extension(JsonElement element)
    {
        /// <summary>
        /// Gets a JSON property by its name.
        /// </summary>
        /// <param name="propertyName">The JSON property name.</param>
        /// <returns>The requested JSON element.</returns>
        public JsonElement this[string propertyName]
            => element.GetProperty(propertyName);
    }
}