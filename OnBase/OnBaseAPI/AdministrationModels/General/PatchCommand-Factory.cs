namespace HyRest.API.Models;

public partial class PatchCommand
{
    /// <summary>Sets the property at <paramref name="path"/> to <paramref name="value"/>.</summary>
    /// <param name="path">A JSON Pointer such as <c>/name</c> or <c>/display/autoDisplay</c>. A missing leading <c>/</c> is added.</param>
    /// <param name="value">The new value.</param>
    public static PatchCommand Replace(string path, object? value)
        => new() { Op = PatchCommandOp.Replace, Path = Pointer(path), Value = value };

    /// <summary>Adds <paramref name="value"/> at <paramref name="path"/>.</summary>
    /// <inheritdoc cref="Replace" path="/param"/>
    public static PatchCommand Add(string path, object? value)
        => new() { Op = PatchCommandOp.Add, Path = Pointer(path), Value = value };

    /// <summary>Removes the property at <paramref name="path"/>.</summary>
    /// <param name="path">A JSON Pointer such as <c>/name</c>. A missing leading <c>/</c> is added.</param>
    public static PatchCommand Remove(string path)
        => new() { Op = PatchCommandOp.Remove, Path = Pointer(path) };

    /// <summary>Fails the whole patch unless the property at <paramref name="path"/> equals <paramref name="value"/>.</summary>
    /// <inheritdoc cref="Replace" path="/param"/>
    public static PatchCommand Test(string path, object? value)
        => new() { Op = PatchCommandOp.Test, Path = Pointer(path), Value = value };

    /// <summary>Copies the property at <paramref name="from"/> to <paramref name="path"/>.</summary>
    /// <param name="from">The JSON Pointer to copy from.</param>
    /// <param name="path">The JSON Pointer to copy to.</param>
    public static PatchCommand Copy(string from, string path)
        => new() { Op = PatchCommandOp.Copy, From = Pointer(from), Path = Pointer(path) };

    /// <summary>Moves the property at <paramref name="from"/> to <paramref name="path"/>.</summary>
    /// <param name="from">The JSON Pointer to move from.</param>
    /// <param name="path">The JSON Pointer to move to.</param>
    public static PatchCommand Move(string from, string path)
        => new() { Op = PatchCommandOp.Move, From = Pointer(from), Path = Pointer(path) };

    private static string Pointer(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        return path.StartsWith('/') ? path : "/" + path;
    }
}
