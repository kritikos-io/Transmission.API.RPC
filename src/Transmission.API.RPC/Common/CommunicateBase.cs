using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Kritikos.Transmission.API.RPC.Entity;

namespace Kritikos.Transmission.API.RPC.Common
{
    /// <summary>
    /// Base class for request/response
    /// </summary>
    public abstract class CommunicateBase
    {
        private static readonly JsonSerializerOptions _indentedOptions = new()
        {
            WriteIndented = true
        };

        /// <summary>
        /// Options used to deserialize entities out of <see cref="Arguments"/>.
        /// Transmission encodes some boolean fields as 0/1 numbers instead of
        /// true/false, so <see cref="LenientBoolConverter"/> is required here.
        /// </summary>
        public static readonly JsonSerializerOptions EntityOptions = new()
        {
            Converters = { new LenientBoolConverter() }
        };

        /// <summary>
        /// Data
        /// </summary>
        [JsonPropertyName("arguments")]
        public Dictionary<string, object>? Arguments { get; set; }

        /// <summary>
        /// Number (id)
        /// </summary>
        [JsonPropertyName("tag")]
        public long Tag { get; set; }

        /// <summary>
        /// Convert to JSON string
        /// </summary>
        /// <returns></returns>
        public virtual string ToJson()
        {
            return JsonSerializer.Serialize(this, GetType(), _indentedOptions);
        }

        /// <summary>
        /// Deserialize <see cref="Arguments"/> to a class
        /// </summary>
        /// <returns></returns>
        public T? Deserialize<T>()
        {
            var argumentsString = JsonSerializer.Serialize(Arguments);
            return JsonSerializer.Deserialize<T>(argumentsString, EntityOptions);
        }
    }
}
