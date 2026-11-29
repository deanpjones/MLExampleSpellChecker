/// <summary>
/// A class for machine learning engine for sigmoid function.
/// </summary>
public static class SigmoidEngine
{
    /// <summary>
    /// A sigmoid function.
    /// </summary>
    /// <param name="z">The raw z-value input.</param>
    /// <returns>A probability.</returns>
    public static double Sigmoid(double z)
    {
        return 1.0 / (1.0 + Math.Exp(-z));
    }

    /// <summary>
    /// Predicts one row.
    /// </summary>
    /// <param name="inputs">The row's input values.</param>
    /// <param name="weights">The row's weights.</param>
    /// <param name="bias">The bias.</param>
    /// <returns>A prediction based on the inputs and weights.</returns>
    public static double Predict(double[] inputs, double[] weights, double bias)
    {
        double result;
        double z = 0.0;

        for (int column = 0; column < inputs.Length; column++)
        {
            z += weights[column] * inputs[column];
        }

        z += bias;
        result = Sigmoid(z);

        return result;
    }

    /// <summary>
    /// Predicts many rows.
    /// </summary>
    /// <param name="inputs">The row's input values.</param>
    /// <param name="weights">A 2D array of weights.</param>
    /// <param name="biases">A array of biases.</param>
    /// <returns></returns>
    public static double[] Predict(double[] inputs, double[][] weights, double[] biases)
    {
        double[] predictions = new double[biases.Length];

        for (int row = 0; row < biases.Length; row++)
        {
            predictions[row] = Predict(inputs, weights[row], biases[row]);
        }

        return predictions;
    }

    /// <summary>
    /// Trains one row of inputs and adjusts the weights and biases.
    /// </summary>
    /// <param name="inputs">The input values.</param>
    /// <param name="weights">The weights.</param>
    /// <param name="biases">The biases.</param>
    /// <param name="targets">The target values.</param>
    /// <param name="learningRate">The learning rate.</param>
    public static void TrainOneRow(double[] inputs, double[][] weights, double[] biases, double[] targets, double learningRate)
    {
        for (int row = 0; row < biases.Length; row++)
        {
            double prediction = Predict(inputs, weights[row], biases[row]);         // predict this row
            double error = prediction - targets[row];                               // check error (from target)
            double nudge = learningRate * error;                                    // calculate nudge 

            // update weights
            for (int column = 0; column < weights[row].Length; column++)
            {
                weights[row][column] -= nudge * inputs[column];
            }

            // update bias
            biases[row] -= nudge;
        }
    }

}
