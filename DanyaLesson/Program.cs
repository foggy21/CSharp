// 1)Произвести сложение двух чисел 5 разными способами.

int exampleNumber_1 = 5;
int exampleNumber_2 = 10;

// Способ 1
int result = exampleNumber_1 + exampleNumber_2;

// Способ 2
int result_1 = 0;
result_1 += exampleNumber_1;
result_1 += exampleNumber_2;

// Способ 3
int result_2 = exampleNumber_1;
result_2 += exampleNumber_2;

// Способ 4
int result_3 = exampleNumber_1++;

// Способ 5
int result_4 = ++exampleNumber_1;

// 2) Произвести замену значениями у двух переменных, без swap
int temporaryNumber = exampleNumber_1;
exampleNumber_1 = exampleNumber_2;
exampleNumber_2 = exampleNumber_1;

// Вывести 1000-7, до нуля.

for (int i = 1000; i >= 0; i -= 7)
{
    Console.WriteLine($"{i} - 7 = {i - 7}");
}

 