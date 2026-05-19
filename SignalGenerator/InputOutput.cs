using System.Data;
using System.Formats.Asn1;
using System.IO;

// Класс ввода/вывода
public class InputOutput {
    
    public InputOutput() {
        signal_data_ = new List<(double, double)>();
    }
    
    public void Read(double amplitude, int frequency, int sample_count, SignalType signal_type)  {
        
        this.amplitude_ = amplitude;
        this.frequency_ = frequency;
        this.sample_count_ = sample_count;
        this.signal_type_ = signal_type;
        double max_frequency = sample_count_ / 2.0;
        
        if(amplitude_ <= 0 || amplitude_ > 10000 ) {
            throw new ArgumentOutOfRangeException("Ошибка: Вы ввели значение амплитуды a, выходящее за пределы 0 < a < 10000");
        }
        else if(frequency_ < 1 || frequency_ > max_frequency ) {
            throw new ArgumentOutOfRangeException($"Ошибка: Вы ввели значение частоты сигнала f, выходящее за пределы 1 < f < {max_frequency}");
        }
        else if(sample_count_ < 100 || sample_count_ > 10000) {
            throw new ArgumentOutOfRangeException("Ошибка: Вы ввели значения количества точек n, выходящее за пределы 100 < n < 10000\n");
        }
        else if(signal_type_ == SignalType.Unknown) {
            throw new ArgumentException("Ошибка: Вы ввели некорректный тип сигнала (доступные - Sin, Meandr)\n");
        }
        SignalGenerator generator = new SignalGenerator(amplitude_, frequency_, sample_count_, signal_type_);
        signal_data_ = generator.GenerateSignal();
    }
    public void Write() {
        string file_name = GenerateFileName();
        string full_path = Directory.GetCurrentDirectory();
        using (StreamWriter writer = new StreamWriter(file_name))   {
            writer.WriteLine("________________________");
            writer.WriteLine("Параметры генерации: ");
            writer.WriteLine($"Амплитуда сигнала: {amplitude_}");
            writer.WriteLine($"Частота сигнала: {frequency_}");
            writer.WriteLine($"Количество точек: {sample_count_}");
            writer.WriteLine("________________________");

            foreach((double time, double value) in signal_data_) {
                writer.WriteLine($"{time}, {value}");
            }
        }
        Console.WriteLine($"Координаты сигнала записаны в файл {file_name}");
        Console.WriteLine($"Путь к файлу {full_path}");

    }
    public List<(double, double)> GetSignalData() {
        return signal_data_;
    }
    // Генерирует название файла исходя из полей класса, который содержат амлитуду, частота, количество точек, тип сигнала 
    public string GenerateFileName() {
        string file_prefix = "";
        string file_suffix = ".txt";
        if(signal_type_ == SignalType.Sin) {
            file_prefix += "sine_";
        }
        else if(signal_type_ == SignalType.Meandr) {
            file_prefix += "meandr_";
        }
        file_prefix += $"A{amplitude_}_";
        file_prefix += $"F{frequency_}_";
        DateTime today = DateTime.Today;
        file_prefix += $"{today.Year}{today.Month}{today.Day}";
        string result = file_prefix + file_suffix;

        return result;
    }
    private List<(double, double)> signal_data_;
    private double amplitude_;
    private int frequency_;
    private int sample_count_;
    private SignalType signal_type_;
}
