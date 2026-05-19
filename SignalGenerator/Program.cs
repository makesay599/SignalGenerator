
double ReadNumber(string message) {
    Console.Write(message);
    string? input = Console.ReadLine();
    double result = Convert.ToDouble(input);
        
    return result;
}

SignalType ReadSignalType(string message) {
    Console.Write(message);
    string? input = Console.ReadLine();
    if(input == "Sin") {
        return SignalType.Sin;
    }
    else if(input == "Meandr") {
        return SignalType.Meandr;
    }
    else {
        return SignalType.Unknown;
    }
}

InputOutput in_out = new InputOutput();

bool do_programm = true;
while(do_programm) {
    double amplitude = ReadNumber("Введите амплитуду сигнала: ");
    int frequency = (int)ReadNumber("Введите частоту сигнала: ");
    int sample_count = (int)ReadNumber("Введите количество точек(минимум - 100, максимум - 10000): ");
    SignalType signal_type = ReadSignalType("Введи тип генерируемого сигнала(Sin - синусоида, Meandr - меандр) : ");

    in_out.Read(amplitude, frequency, sample_count, signal_type);
    in_out.Write();
    Console.WriteLine("Сгенерировать новый сигнал [Yes/No]: ");
    string? answer = Console.ReadLine();
    
    if(answer == "Yes") continue;
    else if(answer == "No") do_programm = false;

}

