using System.Text.RegularExpressions;
using IoTDeviceMonitor.Exceptions;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Validation;

/// <summary>
/// Central validation rules. Validate* methods return an error message (or null when valid);
/// Normalize* methods throw InvalidDeviceDataException so invalid objects can never exist.
/// </summary>
public static class DeviceValidator
{
    private static readonly Regex IdPattern = new(@"^[A-Za-z0-9_-]{2,20}$", RegexOptions.Compiled);

    public const int MaxNameLength = 50;
    public const int MaxDetailLength = 30;

    public static string? ValidateId(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return "ID cannot be empty.";
        return IdPattern.IsMatch(id.Trim())
            ? null
            : "ID must be 2-20 characters: letters, digits, '-' or '_' only.";
    }

    public static string? ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "Name cannot be empty.";
        var trimmed = name.Trim();
        if (trimmed.Length < 2) return "Name must be at least 2 characters.";
        if (trimmed.Length > MaxNameLength) return $"Name cannot exceed {MaxNameLength} characters.";
        return null;
    }

    /// <summary>Accepts strictly formatted IPv4 dotted-quads (four decimal parts, each 0-255).</summary>
    public static string? ValidateIpAddress(string? ip)
    {
        if (string.IsNullOrWhiteSpace(ip)) return "IP address cannot be empty.";
        return TryParseIpv4(ip.Trim(), out _)
            ? null
            : "IP address must be a valid IPv4 address such as 192.168.1.10.";
    }

    public static string? ValidateDetail(string? detail, string label)
    {
        if (string.IsNullOrWhiteSpace(detail)) return $"{label} cannot be empty.";
        return detail.Trim().Length > MaxDetailLength ? $"{label} cannot exceed {MaxDetailLength} characters." : null;
    }

    public static string NormalizeId(string? id)
    {
        var error = ValidateId(id);
        if (error != null) throw new InvalidDeviceDataException(error);
        return id!.Trim().ToUpperInvariant();
    }

    public static string NormalizeName(string? name)
    {
        var error = ValidateName(name);
        if (error != null) throw new InvalidDeviceDataException(error);
        return name!.Trim();
    }

    public static string NormalizeIpAddress(string? ip)
    {
        var error = ValidateIpAddress(ip);
        if (error != null) throw new InvalidDeviceDataException(error);
        TryParseIpv4(ip!.Trim(), out var octets);
        return string.Join('.', octets);
    }

    public static string NormalizeDetail(string? detail, string label)
    {
        var error = ValidateDetail(detail, label);
        if (error != null) throw new InvalidDeviceDataException(error);
        return detail!.Trim();
    }

    public static DeviceStatus EnsureStatus(DeviceStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new InvalidDeviceDataException($"'{status}' is not a valid device status.");
        return status;
    }

    /// <summary>Converts a canonical dotted-quad into a 32-bit number (for numeric IP sorting).</summary>
    public static uint IpToUInt(string canonicalIp)
    {
        if (!TryParseIpv4(canonicalIp, out var octets))
            throw new InvalidDeviceDataException("Invalid IP address.");
        uint value = 0;
        foreach (var octet in octets) value = (value << 8) | octet;
        return value;
    }

    private static bool TryParseIpv4(string text, out byte[] octets)
    {
        octets = Array.Empty<byte>();
        var parts = text.Split('.');
        if (parts.Length != 4) return false;

        var result = new byte[4];
        for (int i = 0; i < 4; i++)
        {
            var part = parts[i];
            if (part.Length is < 1 or > 3 || !part.All(char.IsAsciiDigit)) return false;
            if (!int.TryParse(part, out var number) || number > 255) return false;
            result[i] = (byte)number;
        }

        // Reserved addresses that can never identify a real device.
        if (result.All(b => b == 0) || result.All(b => b == 255)) return false;

        octets = result;
        return true;
    }
}