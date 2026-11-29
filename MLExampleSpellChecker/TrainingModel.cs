
#pragma warning disable IDE0090


/// <summary>
/// A class for a training model to hold the weights and biases.
/// </summary>
public class TrainingModel
{
    /// <summary>
    /// Gets/sets the input values.
    /// </summary>
    public double[][] Inputs { get; set; }

    /// <summary>
    /// Gets/sets the target values.
    /// </summary>
    public double[][] Targets { get; set; }

    /// <summary>
    /// Gets/sets the weight values.
    /// </summary>
    public double[][] Weights { get; set; } = [];

    /// <summary>
    /// Gets/sets the bias values.
    /// </summary>
    public double[] Biases { get; set; } = [];

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="inputs">The input data values.</param>
    /// <param name="targets">The target data values.</param>
    public TrainingModel(double[][] inputs, double[][] targets)
    {
        Inputs = inputs;
        Targets = targets;

        Setup();
    }

    /// <summary>
    /// Train the weights and biases.
    /// </summary>
    /// <param name="epochs">The number of epoch iterations for training.</param>
    /// <param name="learningRate">The learning rate value.</param>
    public void Train(int epochs = 100, double learningRate = 0.1)
    {
        for (int epoch = 1; epoch <= epochs; epoch++)
        {
            for (int i = 0; i < Inputs.Length; i++)
            {
                SigmoidEngine.TrainOneRow(Inputs[i], Weights, Biases, Targets[i], learningRate);
            }
        }
    }

    /// <summary>
    /// Setup the weights and biases.
    /// </summary>
    private void Setup()
    {
        int columns = Inputs[0].Length;
        int rows = Targets[0].Length;

        Weights = new double[rows][];
        Biases = new double[rows];

        Random rand = new Random(33);

        for (int row = 0; row < rows; row++)
        {
            Weights[row] = new double[columns];

            for (int column = 0; column < columns; column++)
            {
                double randomWeight = (rand.NextDouble() * 0.2) - 0.1;
                Weights[row][column] = randomWeight;
            }
        }
    }
}