using System;

namespace api.common.helpers;

public static class IsValidBase64
{
    public static bool Check(string base64String)
    {
        if (string.IsNullOrEmpty(base64String))
            return false;

        Span<byte> buffer = new Span<byte>(new byte[base64String.Length]);
        return Convert.TryFromBase64String(base64String, buffer, out _);
    }
}
