
/// <summary>
/// A class for a single prediction result.
/// </summary>
public class SinglePredictionResult
{
    /// <summary>
    /// Gets/sets the string input value.
    /// </summary>
    public string Input { get; set; }

    /// <summary>
    /// Gets/sets the string prediction result.
    /// </summary>
    public string Prediction { get; set; }

    /// <summary>
    /// Gets/sets the raw prediction score. 
    /// </summary>
    public double[] Score { get; set; }

    /// <summary>
    /// Constructor.
    /// </summary>
    public SinglePredictionResult(string input, string prediction, double[] score)
    {
        Input = input;
        Prediction = prediction;
        Score = score;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override string ToString()
    {
        string formattedScore = string.Join(", ", Score.Select(s => s.ToString("F3")));
        return $"{fRST}Input: {fBLU}{Input}{fRST} -> Prediction: {fGRN}{Prediction}{fRST} - Score: {fGRY}[{formattedScore}]{fRST}";
    }
}
