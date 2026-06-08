public static class CharExtensions
{
    public static int GetIndexOffset(this char c)
    {
        if (char.IsLetter(c) == false)
            throw new System.ArgumentException("Only letters are allowed.");
        return char.IsUpper(c) ? 'A' : 'a';
    }

    public static int GetNormalizedIndex(this char c)
    {
        if (char.IsLetter(c) == false)
            throw new System.ArgumentException("Only letters are allowed.");
        return (c - c.GetIndexOffset());
    }

    public static char Shift(this char c, int amount)
    {
        if (char.IsLetter(c) == false)
            return c;

        int indexOffset = c.GetIndexOffset();
        int normalizedIndex = c.GetNormalizedIndex();
        int shiftedNormalizedIndex = (normalizedIndex + amount + 26) % 26;
        return (char)(shiftedNormalizedIndex + indexOffset);
    }
}
