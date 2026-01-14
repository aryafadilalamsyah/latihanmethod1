// See https://aka.ms/new-console-template for more information
 c = 0;

void tambah (int a, int b)
{
    c = a + b;
    Console.WriteLine($"{a} + {b} = {c}")
}

void kurang (int a, int b)
{
    c = a - b;
    Console.WriteLine($"{a} - {b} = {c}")
}

void kali (int a, int b)
{
    c = a * b;
    Console.WriteLine($"{a} * {b} = {c}")
}

void bagib (int a, int b)
{
    c = a / b;
    Console.WriteLine($"{a} / {b} = {c}")
}

tambah(8, 2);
kurang(5, 2);
kali(3, 10);
tambah(9, 6);
bagi(8, 4);
