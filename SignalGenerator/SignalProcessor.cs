using System.Linq;
// Класс обработчик сигнала 
public class SignalProcessor {
    public SignalProcessor(List<(double, double)> data) {
        signal_data_ = data;
    }

    public double GetMaxValue() {
        var max_value = signal_data_.Max(point => point.value);
        return max_value;
    }

    public double GetMinValue() {
        var min_value = signal_data_.Min(point => point.value);
        return min_value;
    }

    public double GetAverageValue() {
        var average_value = signal_data_.Average(point => point.value);
        return Math.Abs(Math.Round(average_value, 5));
    }

    public int GetZeroCrossCount() {
        int count = 0;

        for (int i = 1; i < signal_data_.Count; i++) {
            double a = signal_data_[i - 1].value; // Прошлое значение 
            double b = signal_data_[i].value; // Текущее значение 

            // Если прошлое положительное а текущее отрицательное, то увеличиваем счетчик
            // по аналогии наоборот - прошлое отрицательное а текущее положительное, то увеличиваем счетчик
            if (a > 0 && b < 0 || a < 0 && b > 0) {
                count = count + 1;
            }
        }

        return count;
    }

    private List<(double time, double value)> signal_data_;
}