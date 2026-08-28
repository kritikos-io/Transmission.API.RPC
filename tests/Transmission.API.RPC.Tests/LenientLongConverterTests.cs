namespace Kritikos.Transmission.API.RPC.Tests;

using System.Text.Json;

using Kritikos.Transmission.API.RPC.Common;
using Kritikos.Transmission.API.RPC.Entity;

/// <summary>
/// Unit tests for the tolerant number decoding applied to the speed-limit fields.
/// Transmission 4.1.0 returned these as fractional numbers before 4.1.1 reverted
/// them to integers. These need no daemon.
/// </summary>
public class LenientLongConverterTests
{
  private static readonly JsonSerializerOptions Options =
    CommunicateBase.OptionsFor(TransmissionProtocol.Bespoke);

  [Test]
  public async Task Read_SessionSpeedLimitAsInteger_IsUnchanged()
  {
    var info = JsonSerializer.Deserialize<SessionInfo>(
      """{"speed-limit-up":100,"speed-limit-down":250}""",
      Options);

    await Assert.That(info!.SpeedLimitUp).IsEqualTo(100L);
    await Assert.That(info.SpeedLimitDown).IsEqualTo(250L);
  }

  [Test]
  public async Task Read_SessionSpeedLimitAsFractionalNumber_TruncatesTowardsZero()
  {
    var info = JsonSerializer.Deserialize<SessionInfo>(
      """{"speed-limit-up":100.0,"speed-limit-down":250.75}""",
      Options);

    await Assert.That(info!.SpeedLimitUp).IsEqualTo(100L);
    await Assert.That(info.SpeedLimitDown).IsEqualTo(250L);
  }

  [Test]
  public async Task Read_SessionSpeedLimitAsNull_StaysNull()
  {
    var info = JsonSerializer.Deserialize<SessionInfo>(
      """{"speed-limit-up":null}""",
      Options);

    await Assert.That(info!.SpeedLimitUp).IsNull();
  }

  [Test]
  public async Task Read_GroupSpeedLimitAsFractionalNumber_TruncatesTowardsZero()
  {
    var group = JsonSerializer.Deserialize<BandwidthGroup>(
      """{"speed-limit-up":50.5,"speed-limit-down":75.5}""",
      Options);

    await Assert.That(group!.SpeedLimitUp).IsEqualTo(50L);
    await Assert.That(group.SpeedLimitDown).IsEqualTo(75L);
  }
}
