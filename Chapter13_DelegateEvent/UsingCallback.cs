using System;

namespace UsingCallback
{
    delegate int Compare(int a, int b);

    class MainApp
    {
        // 오름차순 정렬
        static int AscendCompare(int a, int b)
        {
            if (a > b)
                return 1;
            else if (a == b) 
                return 0;
            else
                return -1;
        }
        
        // 내림차순 정렬
        static int DescendCompare(int a, int b)
        {
            if(a < b) 
                return 1;
            else if (a == b) 
                return 0;
            else
                return -1;   
        }

        static void BubbleSort(int[] DataSet, Compare Comparer)
        {
            int i = 0; 
            int j = 0; 
            int temp = 0;

            for (i = 0; i < DataSet.Length-1; ++i)
            {
                for(j = 0; j < DataSet.Length-i-1; ++j)
                {
                    if(Comparer(DataSet[j], DataSet[j+1]) > 0)
                    {
                     temp = DataSet[j+1];
                     DataSet[j+1] = DataSet[j];
                     DataSet[j] = temp;   
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            int[] array = {3, 7, 4, 2, 10};
            BubbleSort(array, new Compare(AscendCompare));

            int[] array2 = {5, 7, 2, 3, 8};
            BubbleSort(array2, new Compare(DescendCompare));
            for(int i=0; i< array.Length; i++) 
            {
                Console.Write(array[i]);
            }
            
            foreach(int arrays in array2) 
            {
                Console.Write(arrays);    
            }
        }
    }
}