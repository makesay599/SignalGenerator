namespace SignalTests;
using Xunit;

public class SignalGeneratorTests {
    [Fact]
    public void TestCorrectNumberOfPointsSin() { // Проверяем корректность количества точек
        var generator = new SignalGenerator(
        amplitude: 10, 
        frequency: 50, 
        sample_count: 1029, // Количество точек 1029
        SignalType.Sin);
        
        List<(double, double)> signal_data = generator.GenerateSignal();

        Assert.Equal(1029, signal_data.Count); // Длительность всегда фиксированная - 1 секунда, количество 1029

    }
    [Fact]
    public void TestCorrectFirstAndLastPointSin() {
        var generator = new SignalGenerator(
        amplitude: 10, 
        frequency: 50, 
        sample_count: 1000, // Количество точек 1000
        SignalType.Sin);

        List<(double time, double value)> signal_data = generator.GenerateSignal();

        Assert.Equal(0.0, signal_data[0].time);
        Assert.Equal(0.0, signal_data[0].value);
        Assert.Equal(0.999, signal_data[999].time);
        Assert.Equal(-3.09017, signal_data[999].value);
    }
    [Fact]
    public void TestCorrectNumberOfPointsMeandr() {
        var generator = new SignalGenerator(amplitude: 10, 
        frequency: 50, 
        sample_count: 573, // Количество точек 1000
        SignalType.Meandr);
        
        List<(double, double)> signal_data = generator.GenerateSignal();

        Assert.Equal(573, signal_data.Count);
    }
    [Fact]
    public void TestCorrectFirstAndLastPointMeandr() {
        var generator = new SignalGenerator(
        amplitude: 50, 
        frequency: 120, 
        sample_count: 1000, // Количество точек 1000
        SignalType.Meandr);

        List<(double time, double value)> signal_data = generator.GenerateSignal();

        Assert.Equal(0.0, signal_data[0].time);
        Assert.Equal(50.0, signal_data[0].value);
        Assert.Equal(0.999, signal_data[999].time);
        Assert.Equal(-50.0, signal_data[999].value);
    }
}
