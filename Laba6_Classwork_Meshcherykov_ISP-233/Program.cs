//try {
//    Console.WriteLine("Введите первое число");
//    int x = Convert.ToInt32
//        (Console.Readline());
//    Console.WriteLine("Введите второе число");
//    int y = int.Parse(Console.ReadLine());
//    Console.WriteLine(x / y);


//    Console.WriteLine("Ошибка деления на ноль");
//}catch (DivideByZeroException ex) {
//    Console.WriteLine($"Ошибка: {ex}");

//}catch (FormatException ex) { 
//    Console.WriteLine("Continue");
//}


//Console.WriteLine("Введите первое число: ");
//double number1 = Convert.ToDouble
//    (Console.ReadLine());
//Console.WriteLine("Введите второе  число: ");
//double number2 = Convert.ToDouble
//    (Console.ReadLine());
//Console.WriteLine("Введите знак операции(+,-,*,/:");
//string? operation = Console.ReadLine();
//double result = 0;
//try {
//    switch (operation) {
//        case "+": result = number1 + number2; break;
//        case "-": result = number1 - number2; break;
//        case "*": result = number1 * number2; break;
//        case "/":
//            if (number2 == 0) {
//                throw new DivideByZeroException("Нельзя делить на 0!");
//                result = number1 / number2;
//            }
//            break;
//        default: Console.WriteLine("Неизвестная операция"); break;
//    }
//}
//catch (FormatException ex) {
//    Console.WriteLine($"Ошибка ввода: {ex.Message}");
//}
//catch (DivideByZeroException ex) {
//    Console.WriteLine($"Ошибка ввода: {ex.Message}");
//}
//catch (Exception ex) {
//    Console.WriteLine($"Ошибка ввода: {ex.Message}");
//}


//double Add(double a, double b) {
//    return a * b;
//}
//double a = 4.5;
//double b = 2.5;
//double answer = Add(a, b);
//Console.WriteLine($"{a} + {b} = {answer}");


//int number = 12;
//Console.WriteLine(number.ToString());
//bool boolean = true;
//Console.WriteLine(boolean.ToString());
//DateTime now = DateTime.Now;
//Console.WriteLine(now.ToString());
//object me = new();
//Console.WriteLine(me.ToString());

//int age = int.Parse("27");
//DateTime birthday = DateTime.Parse("4 July 1980");
//Console.WriteLine($"I was born {age} years ago.");
//Console.WriteLine($"My birthday is {birthday}.");
//Console.WriteLine($"My birthday is {birthday:D}");


//Console.Write("Какой максимальный балл по дисциплине? ");
//string? input = Console.ReadLine();
//if (int.TryParse(input, out int count)) {
//    Console.WriteLine($"Это {count} баллов.");
//} else {
//    Console.WriteLine("Неккорективный ввод. ");
//}


//Console.WriteLine("Введите сумму: ");
//string? amount = Console.ReadLine();
//try {
//    decimal amountValue = decimal.Parse(amount);
//}
//catch (FormatException) when (amount.Contains("$")) {
//    Console.WriteLine("В суммах нельзя использовать знак доллара!");
//}
//catch (FormatException) {
//    Console.WriteLine("Суммы должны содержать только цифры");
//}


//using System.Diagnostics.Metrics;
//try {
//    checked {
//        int x = int.MaxValue - 1;
//        Console.WriteLine($"Initial value: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//    }
//} catch (OverflowException) {
//    Console.WriteLine("The code overflowed but I caught the exception. ");

//}


//checked {
//    int x = int.MaxValue - 1;
//    Console.WriteLine($"Initial value: {x}");
//    x++;
//    Console.WriteLine($"After incrementing: {x}");
//    x++;
//    Console.WriteLine($"After incrementing: {x}");
//    x++;
//    Console.WriteLine($"After incrementing: {x}");
//}