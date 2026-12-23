namespace MUD.Modules.Pointer
{
    /// <summary>Supplies pointer state each frame (mouse, touch, pen, or any custom source).</summary>
    public interface IPointerSource
    {
        bool TryGetPointer(out PointerSnapshot pointer);
    }
}
