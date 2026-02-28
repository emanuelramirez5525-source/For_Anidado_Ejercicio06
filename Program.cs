//Mostrar una matriz 3x3 con números consecutivos del 1 al 9.

int contador = 1;

for (int fila = 1; fila <= 3; fila++)
{
    for (int columna = 1; columna <= 3; columna++)
    {
        Console.WriteLine(contador + " ");
        contador++;
    }
    Console.WriteLine();
}    
