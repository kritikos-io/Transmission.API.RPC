namespace Kritikos.Transmission.API.RPC.Arguments;

using Kritikos.Transmission.API.RPC.Common;

/// <summary>
/// Bandwidth group settings for editing bandwidth groups.
/// </summary>
public class BandwidthGroupSettings : ArgumentsBase
{
  /// <summary>
  /// Gets or sets a value indicating whether session limits are honored.
  /// </summary>
  public bool HonorsSessionLimits
  {
    get { return GetValue<bool>("honorsSessionLimits"); }
    set { this["honorsSessionLimits"] = value; }
  }

  /// <summary>
  /// Gets or sets name of the bandwidth group.
  /// </summary>
  public string Name
  {
    get { return GetValue<string>("name"); }
    set { this["name"] = value; }
  }

  /// <summary>
  /// Gets or sets max global download speed of this bandwidth group (KBps).
  /// </summary>
  public long SpeedLimitDown
  {
    get { return GetValue<long>("speed-limit-down"); }
    set { this["speed-limit-down"] = value; }
  }

  /// <summary>
  /// Gets or sets a value indicating whether true means enabled.
  /// </summary>
  public bool SpeedLimitDownEnabled
  {
    get { return GetValue<bool>("speed-limit-down-enabled"); }
    set { this["speed-limit-down-enabled"] = value; }
  }

  /// <summary>
  /// Gets or sets max global upload speed of this bandwidth group (KBps).
  /// </summary>
  public long SpeedLimitUp
  {
    get { return GetValue<long>("speed-limit-up"); }
    set { this["speed-limit-up"] = value; }
  }

  /// <summary>
  /// Gets or sets a value indicating whether true means enabled.
  /// </summary>
  public bool SpeedLimitUpEnabled
  {
    get { return GetValue<bool>("speed-limit-up-enabled"); }
    set { this["speed-limit-up-enabled"] = value; }
  }
}
