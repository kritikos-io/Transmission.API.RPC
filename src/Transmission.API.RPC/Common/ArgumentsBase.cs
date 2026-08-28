namespace Kritikos.Transmission.API.RPC.Common;

/// <summary>
/// Absract class for arguments.
/// </summary>
public abstract class ArgumentsBase
{
  /// <summary>
  /// Gets the raw argument values keyed by their RPC name.
  /// </summary>
  internal Dictionary<string, object> Data { get; } = [];

  /// <summary>
  /// Sets the value of the argument with the given RPC name.
  /// </summary>
  /// <param name="name">The RPC name of the argument.</param>
  internal object this[string name]
  {
    set => this.SetValue(name, value);
  }

  /// <summary>
  /// Gets the value of the argument with the given RPC name.
  /// </summary>
  /// <typeparam name="T">The type the stored value is cast to.</typeparam>
  /// <param name="name">The RPC name of the argument.</param>
  /// <returns>The stored value, or the default of <typeparamref name="T"/> when the argument is unset.</returns>
  internal T GetValue<T>(string name)
    => this.Data.TryGetValue(name, out var value) ? (T)value : default!;

  private void SetValue(string name, object value)
    => this.Data[name] = value;
}
