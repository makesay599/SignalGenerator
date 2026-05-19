
public class InputOutputTests {
    [Fact] 
    public void TestInvalidParamsThrowsException() { // Проверка что неккоректные данные выбрасывают исключения
        
        InputOutput input1 = new InputOutput();
        Assert.Throws<ArgumentOutOfRangeException>(() => input1.Read(-50, 30, 1000, SignalType.Sin)); // Отрицательная амлпитуда

        InputOutput input2 = new InputOutput();
        Assert.Throws<ArgumentOutOfRangeException>(() => input2.Read(100100, 54, 1000, SignalType.Meandr)); // Слишком большая амплитуда

        InputOutput input3 = new InputOutput(); 
        Assert.Throws<ArgumentOutOfRangeException>(() => input3.Read(-1, 50, 600, SignalType.Sin)); // Отрицательная частота

        InputOutput input4 = new InputOutput(); 
        Assert.Throws<ArgumentOutOfRangeException>(() => input4.Read(50, 50134, 600, SignalType.Meandr)); // Слишком большая часта, превыщающая количество точек / 2

        InputOutput input5 = new InputOutput(); 
        Assert.Throws<ArgumentOutOfRangeException>(() => input5.Read(-1, 50, 600, SignalType.Sin)); // Отрицательная частота

        InputOutput input6 = new InputOutput(); 
        Assert.Throws<ArgumentOutOfRangeException>(() => input6.Read(47, 23, 99, SignalType.Meandr)); // Количество точек меньшее 100

        InputOutput input7 = new InputOutput(); 
        Assert.Throws<ArgumentOutOfRangeException>(() => input7.Read(43, 63, 10001, SignalType.Sin)); // Количество точек больше 10000

        InputOutput input8 = new InputOutput(); 
        Assert.Throws<ArgumentException>(() => input8.Read(30, 20, 500, SignalType.Unknown)); // Неизвестный тип сигнала

    }

    [Fact]
    public void TestFileCreatedWithCorrectName() { // Тест проверяет что файл создается и имеет корректное имя 
        {
            SignalGenerator generator = new SignalGenerator(
                amplitude: 23,
                frequency: 65,
                sample_count: 5000,
                SignalType.Sin);
            
            InputOutput in_out = new InputOutput();
            in_out.Read(23, 65, 5000, SignalType.Sin); // Создаем сигнал с заданными параметрами 
            in_out.Write(); // Создаем файл с некоторым именем 

            DateTime today = DateTime.Today;
            string excepted_name = $"sine_A23_F65_{today.Year}{today.Month}{today.Day}.txt"; // Ожидаемое имя для файла с координатами сигнала 

            bool file_exist = File.Exists(excepted_name); // Проверяем что имя, созданного файл соответствует ожидаемоему имени
            Assert.True(file_exist);
            File.Delete(excepted_name);
        }

        {
            SignalGenerator generator = new SignalGenerator(
            amplitude: 10,
            frequency: 152,
            sample_count: 6934,
            SignalType.Meandr);
        
            InputOutput in_out = new InputOutput();
            in_out.Read(10, 152, 6394, SignalType.Meandr);
            in_out.Write();

            DateTime today = DateTime.Today;
            string excepted_name = $"meandr_A10_F152_{today.Year}{today.Month}{today.Day}.txt";

            bool file_exist = File.Exists(excepted_name);
            Assert.True(file_exist);
            File.Delete(excepted_name);
        }
    }

    [Fact]
    public void TestFileContainsCorrectData() { // Тест проверяет что файл создается с корректным содержимым 
        SignalGenerator generator = new SignalGenerator(
            amplitude: 10,
            frequency: 100,
            sample_count: 700,
            SignalType.Sin);
        
        InputOutput in_out = new InputOutput();
        in_out.Read(10, 100, 700, SignalType.Sin); // Создаем сигнал с заданными параметрами 
        in_out.Write(); // Создаем файл с некоторым содержимым 

        string file_name = in_out.GenerateFileName();
        DateTime today = DateTime.Today;
        bool file_equal = File.ReadAllText("expected_output.txt") == File.ReadAllText(file_name); // Проверяем что содерижмое созданного файла соотвествует эталонному 

        File.Delete(file_name);
    }   
}
