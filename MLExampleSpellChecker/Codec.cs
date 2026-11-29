
#pragma warning disable IDE0090


/// <summary>
/// A class for the vocabulary and dictionary references.
/// </summary>
public class Codec
{
    private string _vocab = string.Empty;

    /// <summary>
    /// Gets/sets the slot count value.
    /// </summary>
    public int Slots { get; set; }

    /// <summary>
    /// Gets/sets the letters dictionary.
    /// </summary>
    public Dictionary<char, double[]> Letters { get; set; } = [];

    /// <summary>
    /// Constructor.
    /// </summary>
    public Codec()
    {
        Setup();
    }

    /// <summary>
    /// Setup for the codec, vocabulary and dictionary.
    /// </summary>
    private void Setup()
    {
        _vocab = "abct_";
        Slots = _vocab.Length;
        Letters = new Dictionary<char, double[]>(Slots);

        for (int i = 0; i < Slots; i++)
        {
            double[] row = CreateOneHotEncoding(i, Slots);
            Letters.Add(_vocab[i], row);
        }
    }

    /// <summary>
    /// Converts a string to one-hot encoding.
    /// </summary>
    /// <param name="word">A word.</param>
    /// <returns>An array as one-hot representing the word.</returns>
    public double[] EncodeInput(string word)
    {
        return [.. word.SelectMany(ch => Letters[ch])];
    }

    /// <summary>
    /// Converts a one-hot encoding to a string.
    /// </summary>
    /// <param name="encodedSlots">A one-hot encoded word.</param>
    /// <returns>A word.</returns>
    public string DecodeInput(double[] encodedSlots)
    {
        var chars = encodedSlots
            .Chunk(Slots)
            .Select(chunk => Letters.First(kvp => kvp.Value.SequenceEqual(chunk)).Key);

        return new string([.. chars]);
    }

    /// <summary>
    /// Creates a one-hot encoding value.
    /// </summary>
    /// <param name="index">The index for the active value (1).</param>
    /// <param name="length">The length of the array for one-hot encoding to initialize.</param>
    /// <returns>The one-hot encoding value.</returns>
    public double[] CreateOneHotEncoding(int index, int length)
    {
        double[] oneHot = new double[length];
        oneHot[index] = 1.0;

        return oneHot;
    }
}

