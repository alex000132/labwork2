using System.Diagnostics; 

void IsSorted(int[] array)                             
{
    for (int i = 0; i < array.Length - 1; i++) 
        Debug.Assert(array[i] <= array[i + 1], "Ошибка, массив не отсортирован\t"); 
    }
    Console.WriteLine("Сортировка завершена\t"); 
}

void SelectionSort(int[] array)
{
    for (int i = 0; i < array.Length - 1; i++)  
    {
        int nMin = i;  
        for (int j = i + 1; j < array.Length; j++) 
        {
            if (array[j] < array[nMin]) 
            {
                nMin = j; 
            }
        }
        if (nMin != i) 
        {
            (array[i], array[nMin]) = (array[nMin], array[i]); 
        }
        Debug.WriteLine($"Шаг {i + 1 }: {string.Join("\t", array)}"); 
    }
}


    int[] arrayPicture = { 7, 0, -4, 3, 1, -2, 5 };
    int[] arrayIncreasing = { 1, 2, 3, 4, 5, 6 };
    int[] arrayDecreasing = { 6, 5, 4, 3, 2, 1 };
    int[] arrayFirstElem = { 2, 3, 4, 5, 6, 1 };
    int[] arrayLastElem = { 6, 1, 2, 3, 4, 5 };

//SelectionSort 
//IsSorted

//Вызов методов
SelectionSort(arrayPicture);
IsSorted(arrayPicture);
SelectionSort(arrayIncreasing);
IsSorted(arrayIncreasing);
SelectionSort(arrayDecreasing);
IsSorted(arrayDecreasing);
SelectionSort(arrayFirstElem);
IsSorted(arrayFirstElem);
SelectionSort(arrayLastElem);
IsSorted(arrayLastElem);





