using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace mm_test
{
    [TestClass]
    public class ParallelQuickSortTests
    {
        [TestMethod]
        public void TestSortIntList()
        {
            var list = new List<int> { 5, 3, 8, 1, 2, 9, 4, 7, 6 };
            var comparer = Comparer<int>.Default;

            list.ParallelQuickSort(comparer);

            CollectionAssert.AreEqual(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, list);
        }

        [TestMethod]
        public void TestSortStringList()
        {
            var list = new List<string> { "banana", "apple", "pear", "orange", "kiwi" };
            var comparer = StringComparer.OrdinalIgnoreCase;

            list.ParallelQuickSort(comparer);

            CollectionAssert.AreEqual(new List<string> { "apple", "banana", "kiwi", "orange", "pear" }, list);
        }

        [TestMethod]
        public void TestSortEmptyList()
        {
            var list = new List<int>();
            var comparer = Comparer<int>.Default;

            list.ParallelQuickSort(comparer);

            Assert.AreEqual(0, list.Count);
        }

        [TestMethod]
        public void TestSortAlreadySortedList()
        {
            var list = new List<int> { 1, 2, 3, 4, 5 };
            var comparer = Comparer<int>.Default;

            list.ParallelQuickSort(comparer);

            CollectionAssert.AreEqual(new List<int> { 1, 2, 3, 4, 5 }, list);
        }

        [TestMethod]
        public void TestSortReverseSortedList()
        {
            var list = new List<int> { 5, 4, 3, 2, 1 };
            var comparer = Comparer<int>.Default;

            list.ParallelQuickSort(comparer);

            CollectionAssert.AreEqual(new List<int> { 1, 2, 3, 4, 5 }, list);
        }

        [TestMethod]
        public void TestSortWithCustomComparer()
        {
            var list = new List<int> { 5, 3, 8, 1, 2, 9, 4, 7, 6 };
            // Сортируем в обратном порядке
            var comparer = Comparer<int>.Create((x, y) => y.CompareTo(x));

            list.ParallelQuickSort(comparer);

            CollectionAssert.AreEqual(new List<int> { 9, 8, 7, 6, 5, 4, 3, 2, 1 }, list);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestNullListThrowsException()
        {
            List<int> list = null;
            var comparer = Comparer<int>.Default;

            list.ParallelQuickSort(comparer);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestNullComparerThrowsException()
        {
            var list = new List<int> { 1, 2, 3 };
            IComparer<int> comparer = null;

            list.ParallelQuickSort(comparer);
        }
    }
}