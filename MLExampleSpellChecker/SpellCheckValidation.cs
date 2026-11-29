
/// <summary>
/// A class for handling the spell checker's printing, threshold and validation.
/// </summary>
public class SpellCheckValidation
{
    /// <summary>
    /// Gets/sets the codec.
    /// </summary>
    public Codec Codec { get; set; }

    /// <summary>
    /// Gets/sets the training model.
    /// </summary>
    public TrainingModel Model { get; set; }

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="codec">The codec.</param>
    /// <param name="model">The training model.</param>
    public SpellCheckValidation(Codec codec, TrainingModel model)
    {
        Codec = codec;
        Model = model;
    }

    /// <summary>
    /// Gets a normalized one-hot encoding from a raw score.
    /// </summary>
    /// <param name="charScore">The array of char scores.</param>
    /// <returns>A one-hot encoding array.</returns>
    public double[] GetOneHotFromCharScore(double[] charScore)
    {
        int bestIndex = Array.IndexOf(charScore, charScore.Max());
        double[] result = Codec.CreateOneHotEncoding(bestIndex, charScore.Length);

        return result;
    }

    /// <summary>
    /// Gets a normalized one-hot encoded value from predicted score.
    /// </summary>
    /// <param name="wordScore">The prediction probability vector.</param>
    /// <returns>A one-hot encoded value.</returns>
    public double[] GetOneHotFromWordScore(double[] wordScore)
    {
        double[] result = [.. wordScore
            .Chunk(Codec.Slots)
            .SelectMany(GetOneHotFromCharScore)];

        return result;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public SinglePredictionResult Test(string input)
    {
        return Test(input, Model.Weights, Model.Biases);
    }

    /// <summary>
    /// Tests a single string to predict the value for the highest results.
    /// </summary>
    /// <param name="input">The string word to test.</param>
    /// <param name="weights">The trained weights to use for prediction.</param>
    /// <param name="biases">The trained biases to use for prediction.</param>
    /// <returns>A string predicted value and it's prediction score.</returns>
    public SinglePredictionResult Test(string input, double[][] weights, double[] biases)
    {
        double[] encoded = Codec.EncodeInput(input);
        double[] scores = SigmoidEngine.Predict(encoded, weights, biases);
        double[] bestOneHot = GetOneHotFromWordScore(scores);
        string result = Codec.DecodeInput(bestOneHot);

        return new SinglePredictionResult(input, result, scores);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public MultiplePredictionResults TestMultiple(string input, double threshold = 0.30)
    {
        return TestMultiple(input, Model.Weights, Model.Biases, threshold);
    }

    /// <summary>
    /// Tests a single string to predict multiple values that are above the threshold.
    /// </summary>
    /// <param name="input">The string word to test.</param>
    /// <param name="weights">The trained weights to use for prediction.</param>
    /// <param name="biases">The trained biases to use for prediction.</param>
    /// <param name="threshold">The threshold to check for multiple probabilities that exceed this value.</param>
    /// <returns>A string list of predicted values and it's prediction score.</returns>
    public MultiplePredictionResults TestMultiple(string input, double[][] weights, double[] biases, double threshold = 0.30)
    {
        double[] encoded = Codec.EncodeInput(input);
        double[] score = SigmoidEngine.Predict(encoded, weights, biases);
        char[][] charsPerSlot = GetValidCharsForWord(score, threshold);
        List<string> results = BuildWordsFromCharacterMap(charsPerSlot);

        return new MultiplePredictionResults(input, results, score, threshold);
    }

    /// <summary>
    /// Gets all the valid chars for a given slot.
    /// </summary>
    /// <param name="charScores">The char slot scores.</param>
    /// <param name="threshold">The threshold to be a valid char.</param>
    /// <param name="includeBest">A boolean to include the highest char regardless.</param>
    /// <returns>A list of all the valid chars.</returns>
    public char[] GetValidChars(double[] charScores, double threshold, bool includeBest = true)
    {
        bool[] mask = GetValidCharMask(charScores, threshold, includeBest);
        char[] result = [.. Codec.Letters.Keys.Where((_, i) => mask[i])];

        return result;
    }

    /// <summary>
    /// Gets a boolean mask for all valid chars.
    /// </summary>
    /// <param name="charScores">The char slot scores.</param>
    /// <param name="threshold">The threshold to be a valid char.</param>
    /// <param name="includeBest">A boolean to include the highest char regardless.</param>
    /// <returns>A list of boolean values for all the valid chars.</returns>
    public bool[] GetValidCharMask(double[] charScores, double threshold, bool includeBest = true)
    {
        bool[] mask = new bool[charScores.Length];
        int bestIndex = includeBest ? Array.IndexOf(charScores, charScores.Max()) : -999;

        for (int i = 0; i < charScores.Length; i++)
        {
            mask[i] = charScores[i] >= threshold || i == bestIndex;
        }

        return mask;
    }

    /// <summary>
    /// Gets a character list for each slot to be used to build multiple words from.
    /// </summary>
    /// <param name="wordScore">The word's prediction score.</param>
    /// <param name="threshold">The threshold used to check for passing char scores.</param>
    /// <returns>A 2D array of characters. Each row represents the letter slot for each word.</returns>
    public char[][] GetValidCharsForWord(double[] wordScore, double threshold)
    {
        double[][] charScores = [.. wordScore.Chunk(Codec.Slots)];
        char[][] result = new char[charScores.Length][];

        for (int slot = 0; slot < charScores.Length; slot++)
        {
            result[slot] = GetValidChars(charScores[slot], threshold);
        }

        return result;
    }

    /// <summary>
    /// Creates a word list of results based on the 2D character map array from predicted scores.
    /// </summary>
    /// <param name="lettersPerSlot">A 2D array of characters per slot.</param>
    /// <returns>A list of word results.</returns>
    public List<string> BuildWordsFromCharacterMap(char[][] lettersPerSlot)
    {
        List<string> words = [string.Empty];

        foreach (char[] slotLetters in lettersPerSlot)
        {
            words = [.. words.SelectMany(word => slotLetters.Select(letter => word + letter))];
        }

        return words;
    }

}
