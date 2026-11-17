void SayHello(){
    Console.WriteLine("Привет, мир!");
}
SayHello();
SayHello();
SayHello();

void Greet(string name){
    Console.WriteLine("Привет, " + name + "!");
}
Greet("Саша");
Greet("Ярослав");
Greet("Анна");

void PrintPerson(string name, int age, string city){
    Console.WriteLine("Имя: " + name + " Возраст: " + age + "  Город: " + city);
}
PrintPerson("Егор", 15, "Москва");
PrintPerson("Оля", 16, "Казань");

void PrintPerson2(string name, int age = 18, string hobby = "Не указано"){
    Console.WriteLine("Имя: " + name + " Возраст: " + age + " Хобби: " + hobby);
}
PrintPerson2("Максим", 20, "Футбол");
PrintPerson2("Дима");

int Square(int x){
    return x * x;
}
int res = Square(5);
Console.WriteLine(res);

int Add(int a, int b){
    return a + b;
}
int Subtract(int a, int b){
    return a - b;
}
int Multiply(int a, int b){
    return a * b;
}
double Divide(int a, int b){
    if(b == 0){
        Console.WriteLine("На ноль делить нельзя");
        return 0;
    }
    return (double)a / b;
}

Console.Write("Введите первое число: ");
int x = int.Parse(Console.ReadLine());
Console.Write("Введите второе число: ");
int y = int.Parse(Console.ReadLine());
Console.Write("Введите операцию (+, -, *, /): ");
string op = Console.ReadLine();

if(op == "+"){
    Console.WriteLine(Add(x, y));
}
else if(op == "-"){
    Console.WriteLine(Subtract(x, y));
}
else if(op == "*"){
    Console.WriteLine(Multiply(x, y));
}
else if(op == "/"){
    Console.WriteLine(Divide(x, y));
}
else{
    Console.WriteLine("Неизвестная операция");
}

int counter = 0;
void Increment(){
    counter++;
}
Increment();
Console.WriteLine(counter);
Increment();
Console.WriteLine(counter);
Increment();
Console.WriteLine(counter);

int Multiply3(int a, int b, int c){
    return a * b * c;
}
double MultiplyDouble(double a, double b){
    return a * b;
}
Console.WriteLine(Multiply(2, 3));
Console.WriteLine(Multiply3(2, 3, 4));
Console.WriteLine(MultiplyDouble(2.5, 4.0));
