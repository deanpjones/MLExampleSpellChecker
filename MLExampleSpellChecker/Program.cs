#pragma warning disable IDE0090

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, Spell Checker!");
        Codec codec = new Codec();

        // setup data
        double[][] inputs = {
            codec.EncodeInput("c_t"),
            codec.EncodeInput("b_t"),
            codec.EncodeInput("a_t"),
            codec.EncodeInput("t_t"),
            codec.EncodeInput("_at"),
            codec.EncodeInput("_at")
        };

        // setup target results
        double[][] targets = {
            codec.EncodeInput("cat"),
            codec.EncodeInput("bat"),
            codec.EncodeInput("act"),
            codec.EncodeInput("tat"),
            codec.EncodeInput("bat"),
            codec.EncodeInput("cat")
        };

        // training        
        TrainingModel model = new TrainingModel(inputs, targets);
        model.Train(epochs: 200, learningRate: 0.2);

        // testing... (FUTURE: move this to unit tests)
        SpellCheckValidation validation = new SpellCheckValidation(codec, model);
        var t1 = validation.Test("c_t");
        var t2 = validation.Test("b_t");
        var t3 = validation.Test("a_t");
        var t4 = validation.Test("t_t");
        var t5 = validation.Test("_at");
        var t6 = validation.Test("ba_");
        var t7 = validation.Test("ca_");

        Console.WriteLine("-------------------");
        Console.WriteLine("Single Predictions");
        Console.WriteLine(t1);
        Console.WriteLine(t2);
        Console.WriteLine(t3);
        Console.WriteLine(t4);
        Console.WriteLine(t5);
        Console.WriteLine(t6);
        Console.WriteLine(t7);

        Console.WriteLine(string.Empty);

        // testing for multiple results (and threshold)
        Console.WriteLine("-------------------");
        Console.WriteLine("Multiple Predictions");
        var t8a = validation.TestMultiple("_at");
        var t8b = validation.TestMultiple("_at", 0.1);
        var t8c = validation.TestMultiple("_at", 0.3);
        var t8d = validation.TestMultiple("_at", 0.4);
        var t8e = validation.TestMultiple("_at", 0.5);

        Console.WriteLine(t8a);
        Console.WriteLine(t8b);
        Console.WriteLine(t8c);
        Console.WriteLine(t8d);
        Console.WriteLine(t8e);

        Console.Read();
    }

}
