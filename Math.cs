// Функція, що обчислює факторіал числа n рекурсивно
// Якщо n < 0 — повертає -1
// Якщо n == 0 або n == 1 — повертає 1
int Factorial(int n){
    if (n < 0) return -1;
    if (n == 0 || n == 1) return 1;
    return n * Factorial(n - 1);    
}
Console.WriteLine("Факторіал 5 = " + Factorial(5));