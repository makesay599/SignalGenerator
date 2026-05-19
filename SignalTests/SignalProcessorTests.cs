public class SignalProcessorTests {
    
    [Fact]
    public void TestMinimumValue() {
        SignalGenerator generator = new SignalGenerator(
            amplitude: 50,
            frequency: 70,
            sample_count: 5000,
            SignalType.Sin);

        SignalProcessor processor = new SignalProcessor(generator.GenerateSignal());

        Assert.Equal(-50.0, processor.GetMinValue()); // Для сигнала с заданной амплитудой минимум всегда равен отрицательной амплитуде (-50)
    }
    [Fact]
    public void TestMaximumValue() {
        SignalGenerator generator = new SignalGenerator(
            amplitude: 63,
            frequency: 54,
            sample_count: 200,
            SignalType.Meandr);

        SignalProcessor processor = new SignalProcessor(generator.GenerateSignal());

        Assert.Equal(63.0, processor.GetMaxValue()); // Для сигнала с заданной амплитудой максимум всегда равен амплитуде (63)
    }
    [Fact]
    public void TestAverageValue() {
        SignalGenerator generator = new SignalGenerator(
            amplitude: 50,
            frequency: 150,
            sample_count: 3000,
            SignalType.Sin);

        SignalProcessor processor = new SignalProcessor(generator.GenerateSignal());

        Assert.Equal(0.00, processor.GetAverageValue()); // Для сигнала с заданной частотой среднее значение всегда будет равно 0.0
    }
}