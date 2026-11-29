
/// <summary>
/// A class for a multiple prediction results.
/// </summary>
public class MultiplePredictionResults
{
    /// <summary>
    /// Gets/sets the string input value.
    /// </summary>
    public string Input { get; set; }

    /// <summary>
    /// Gets/sets the string prediction result.
    /// </summary>
    public List<string> Predictions { get; set; }

    /// <summary>
    /// Gets/sets the raw prediction score. 
    /// </summary>
    public double[] Score { get; set; }

    /// <summary>
    /// Gets/sets the threshold.
    /// </summary>
    public double Threshold { get; set; }

    /// <summary>
    /// Constructor.
    /// </summary>
    public MultiplePredictionResults(string input, List<string> predictions, double[] score, double threshold)
    {
        Input = input;
        Predictions = predictions;
        Score = score;
        Threshold = threshold;
    }

    protected const string fBlue = "\x1b[36m";
    protected const string fGreen = "\x1b[32m";
    protected const string Yellow = "\x1b[33m";
    protected const string fGray = "\x1b[90m";
    protected const string reset = "\x1b[0m";

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override string ToString()
    {
        string formattedScore = string.Join(", ", Score.Select(s => s.ToString("F3")));

        return $"{fRST}Input: {fBLU}{Input}{fRST} -> Predictions({Threshold:F2}): {fGRN}[{string.Join(", ", Predictions)}]{fRST} - Score: {fGRY}[{formattedScore}]{fRST}";
    }
}

