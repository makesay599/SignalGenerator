public enum SignalType {
    Sin,
    Meandr,
    Unknown
}

// Класс генератор сигнала 
public class SignalGenerator {
    
    public SignalGenerator(double amplitude, int frequency, int sample_count, SignalType signal_type) {
        this.amplitude_ = amplitude;
        this.frequency_ = frequency;
        this.sample_count_ = sample_count;
        this.signal_type_ = signal_type;
    }

    // Метод класса для получения сигнала с заданой амплитудой, частотой и количеством точек
    public List<(double, double)> GenerateSignal() {
        var result = new List<(double time, double value)>(sample_count_); // Результирующий контейнер 
        
        if(signal_type_ == SignalType.Sin) {
            GenerateSin(ref result, amplitude_, frequency_, sample_count_);
        }
        else if(signal_type_ == SignalType.Meandr) {
            GenerateMeandr(ref result, amplitude_, frequency_, sample_count_);
        }

        return result;
    }


    private void GenerateSin(ref List<(double, double)> data, double amplitude, int frequency, int sample_count) {
        double duration = 1.0; // Фиксированная длительность 1 секунда
        double dt = duration / sample_count; // Расстояние между точками

        for(int i = 0; i < sample_count; i++) {
            double time = i * dt; // Текущий момент времени
            double value = 0.0; 
            
            double arg = 2 * Math.PI * frequency * time; // Определяем угол сигнала в данный момент времени
            value = amplitude * Math.Sin(arg); // Определяем значение сигнала в данный момент времени

            data.Add((Math.Round(time, 5), Math.Round(value, 5))); // Округеляем до 5 значащих знаков после запятой 
        }   
    }

    private void GenerateMeandr(ref List<(double, double)> data, double amplitude, int frequency, int sample_count) {
        double duration = 1.0; // Фиксированная длительность 1 секунда
        double dt = duration / sample_count; // Расстояние между точками

        double period = duration / frequency; // Период равен длительность сигнала деленной на частоту 
        double half_period = period / 2.0; // Полупериод

        for(int i = 0; i < sample_count; i++) {
            double time = i * dt; // Текущий момент времени
            double value = 0.0; 
        
            double time_in_period = time % period; // Рассчитываем сколько моментов времени помещается в периоде 
            value = time_in_period < half_period ? amplitude : -amplitude;

            data.Add((Math.Round(time, 5), Math.Round(value, 5)));
        }   
    }
    private double amplitude_;
    private int frequency_;
    private int sample_count_;
    private SignalType signal_type_;
}