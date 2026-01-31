using System.IO;

namespace HexEdit.Models;

/// <summary>
/// Manages binary file data for hex display.
/// </summary>
public class FileBuffer
{
    private byte[] _data = [];

    public byte[] Data => _data;
    public long Length => _data.Length;

    public void Load(string filePath)
    {
        _data = File.ReadAllBytes(filePath);
    }

    public void Clear()
    {
        _data = [];
    }

    /// <summary>
    /// Gets bytes for a specific offset range.
    /// </summary>
    public byte[] GetBytes(long offset, int count)
    {
        if (offset < 0 || offset >= _data.Length)
            return [];

        int actualCount = (int)Math.Min(count, _data.Length - offset);
        byte[] result = new byte[actualCount];
        Array.Copy(_data, offset, result, 0, actualCount);
        return result;
    }
}
