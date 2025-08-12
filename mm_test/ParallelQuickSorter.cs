using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace mm_test
{

    /// <summary>
    /// Класс, предоставляющий методы для параллельной быстрой сортировки
    /// </summary>
    public static class ParallelQuickSorter
    {
        /// <summary>
        /// Параллельная быстрая сортировка для коллекции List
        /// </summary>
        /// <typeparam name="T">Тип элементов коллекции</typeparam>
        /// <param name="list">Сортируемая коллекция</param>
        /// <param name="comparer">Компаратор для сравнения элементов</param>
        /// <param name="threshold">Порог для переключения на последовательную сортировку</param>
        public static void ParallelQuickSort<T>(this List<T> list, IComparer<T> comparer, int threshold = 10000)
        {
            if (list == null)
                throw new ArgumentNullException(nameof(list));
            if (comparer == null)
                throw new ArgumentNullException(nameof(comparer));
            if (threshold <= 0)
                throw new ArgumentOutOfRangeException(nameof(threshold), "Threshold must be positive");

            ParallelQuickSortInternal(list, 0, list.Count - 1, comparer, threshold);
        }

        /// <summary>
        /// Внутренний метод для рекурсивной параллельной сортировки
        /// </summary>
        private static void ParallelQuickSortInternal<T>(List<T> list, int left, int right, IComparer<T> comparer, int threshold)
        {
            if (left >= right)
                return;

            // Для небольших подмассивов переключаемся на последовательную сортировку
            if (right - left < threshold)
            {
                SequentialQuickSort(list, left, right, comparer);
                return;
            }

            int pivotIndex = Partition(list, left, right, comparer);

            // Параллельно сортируем левую и правую части
            Parallel.Invoke(
                () => ParallelQuickSortInternal(list, left, pivotIndex - 1, comparer, threshold),
                () => ParallelQuickSortInternal(list, pivotIndex + 1, right, comparer, threshold)
            );
        }

        /// <summary>
        /// Последовательная быстрая сортировка (используется для небольших подмассивов)
        /// </summary>
        private static void SequentialQuickSort<T>(List<T> list, int left, int right, IComparer<T> comparer)
        {
            if (left >= right)
                return;

            int pivotIndex = Partition(list, left, right, comparer);
            SequentialQuickSort(list, left, pivotIndex - 1, comparer);
            SequentialQuickSort(list, pivotIndex + 1, right, comparer);
        }

        /// <summary>
        /// Разделение массива относительно опорного элемента
        /// </summary>
        private static int Partition<T>(List<T> list, int left, int right, IComparer<T> comparer)
        {
            T pivot = list[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                if (comparer.Compare(list[j], pivot) <= 0)
                {
                    i++;
                    Swap(list, i, j);
                }
            }

            Swap(list, i + 1, right);
            return i + 1;
        }

        /// <summary>
        /// Обмен элементов местами
        /// </summary>
        private static void Swap<T>(List<T> list, int i, int j)
        {
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }
}