//==========//
// SORTINGS //
//==========//

using Lectures.DataStructures;
namespace Lectures.Sortings;


//---------------------//
// SIMPLE SORTS O(n^2) //
//---------------------//

public static class Simple {

	// Bubble sort (bubble)
	public static void BubbleSort(int[] a) { // [O(n^2)]
	/*
		ЛОГИКА АЛГОРИТМА:
		----------------

		1) Пройдёмся по массиву слева направо, меняя a[i] и a[i+1], если 1-й больше 2-го
		2) Каждую итерацию максимальный элемент «всплывает» как пузырек к концу массива
			=> за n итераций массив будет отсортирован
	*/

		int n = a.Length;
		for (int k = n; k > 0; k--) // n iterations
			for (int i = 0; i+1 < k; i++) // a[i]: i >= k are already positioned
				if (a[i] > a[i+1]) 
					(a[i], a[i+1]) = (a[i+1], a[i]); // swap if greater
	}

	// Shaker sort (bubble <->)
	public static void ShakerSort(int[] a) { // [O(n^2)]
	/*
		ЛОГИКА АЛГОРИТМА:
		----------------
		
		1) Алгоритм является модификацией сортировки пузырьком. Она заключается в проходе по 
			массиву	в обоих направлениях, при этом сужая границы каждую итерацию.
		2) При проходе -> "всплывает" [max], при проходе <- "опускается" [min]
		3) Выполняется до тех пор, пока отрезок [l, r] не будет содержать ни одного эл.
	*/

		int n = a.Length;
		int l = 0, r = n - 1;
		while (l < r) { // n iterations (overall)
			for (int i = l; i < r; i++) // l -> r 
				if (a[i] > a[i+1])
					(a[i], a[i+1]) = (a[i+1], a[i]);
			r--; // shift right <-
			for (int i = r; i-1 >= l; i--) // l <- r
				if (a[i] < a[i-1])
					(a[i], a[i-1]) = (a[i-1], a[i]);
			l++; // shift left ->
		}
	}

	// Selection sort (select min & place)
	public static void SelectionSort(int[] a) { // [O(n^2)]
	/*
		ЛОГИКА АЛГОРИТМА:
		----------------
		
		1) Найдем [min] среди еще неотсортированных чисел и поставим его на свое место,
			- на k-тую позицию (на k-той итерации)
		2) Каждую итерацию минимальный элемент помещается в начало 
			=> за n итераций массив будет отсортирован 
	*/

		int n = a.Length;
		for (int k = 0; k < n; k++) // n iterations
			for (int i = k; i < n; i++) // find min ([0..k] already sorted)
				if (a[k] > a[i]) // if closer to abs_min
					(a[k], a[i]) = (a[i], a[k]); // a[k] := a[i]
	}

	// Incertion sort (incert into sorted prefix)
	public static void IncertionSort(int[] a) { // [O(n^2)]
	/*
		ЛОГИКА АЛГОРИТМА:
		----------------
		
		1) Пусть на k-том шаге уже отсортиован префикс длиной k [0..k]. Чтобы увеличить этот 
			префикс	можно взять	следующий эл. и менять его с левым соседом пока он меньше его  
		2) По окончании всталенный эл. будет > левых и < правых эл. префикса
		3) Далее возвращаемся к (1) и повторяем алгоритм. За n-1 шаг массив будет отсортирован
		4) !!! В некоторых хороших случаях время работы может быть меньше !!!
			т.к. мы добавили условие ранней остановки во внутреннем цикле (while a[i] < a[i-1])
	*/

		int n = a.Length;
		for (int k = 1; k < n; k++) // n-1 iteration
			for (int i = k; i > 0 && a[i] < a[i-1]; i--) // while prefix !sorted -> swap
				(a[i], a[i-1]) = (a[i-1], a[i]);
	}

	// Heap sort (select_sort using heap)
	public static void HeapSort(int[] a) {  // [O(n*log2n)]
		/*
			ЛОГИКА АЛГОРИТМА:
			----------------
			
			1) SelectionSort работает за O(n^2), т.к. мы ищем эл. на каждом шаге за O(n).
			2) Ускорить ее можно, используя кучу для поиска min
			3) Массив предобразуется в кучу [O(n)], после чего мы n раз извлекаем min [O(log2n)]
				и записываем обратно в массив - итоговая сложность составляет O(n*log2n)
		*/

		int n = a.Length;
		Heap<int> heap = new(Comparer<int>.Create((a, b) => a - b));
		heap.Build(a);
		for (int i = 0; i < n; i++) {
			a[i] = heap.Top();
			heap.Pop();
		}
	}

	// Counting sort (count el. and recombine)
	public static void CountingSort(int[] a, int m) { // [O(m + n)]
		/*
			ЛОГИКА АЛГОРИТМА:
			----------------

			1) Метод применим, если объекты принадлежат какому-то ограниченному множеству (напр [0..m])
			2) Тогда подсчитав кол-во соотв. элементов и выведя их по порядку в этом кол-ве,
				получим отсортированный исходный массив
			3) !!! Если кол-во различных элементов невелико, то является оптимальным решением !!!
		*/

		int n = a.Length;
		int[] c = new int[m]; // el_cnt
		for (int i = 0; i < n; i++) // count every a[i]
			c[a[i]]++;

		int k = 0;
		for (int i = 0; i < m; i++) // recombine (<=> sort) a[]
			for (int j = 0; j < c[i]; j++)
				a[k++] = i;
	}

	// Radix sort (counting sort by mask)
	public static void RadixSort(int[] a) { // [O(m + n)]
		/*
			ЛОГИКА АЛГОРИТМА:
			----------------

			1) Цифровая сортировка - способ применить идею сортировки подсчетом на большие ключи
			2) Пусть нам нужно отсортировать большой массив <int> (32_bit = 4_byte):
				мы можем сначала отсортировать его по первым двум байтам сортировкой подсчетом,
				а затем результат отсортировать по вторым двум байтам
			3) Подход можно обобщить на любой тип и размер ключа
				(мы разбиваем ключ на секции и последовательно применяем к ним сортировку подсчетом)

			1 0 0 1 | 1 0 1 0 | 1 1 1 0 | 0 1 0 0 <- a[i] (1 byte = 4 bit (kinda))
			-------------------------------------
			0 0 0 0 | 0 0 0 0 | 1 1 1 1 | 1 1 1 1 <- mask

			Работает только с unsigned int (старший бит != 1)
		*/

		int n = a.Length;
		const int c = (1 << 16); // bit_mask
		List<int>[] b = new List<int>[c]; // temp for [2 bytes]
		for (int i = 0; i < c; i++)
			b[i] = new();

		// sort by mask (first 2): 
		for (int i = 0; i < n; i++) 
			b[a[i] % c].Add(a[i]); // count by last 2 bytes
		int k = 0;
		for (int i = 0; i < c; i++) { // recombine (<=> sort)
			for (int j = 0; j < b[i].Count; j++)
				a[k++] = b[i][j];
			b[i].Clear();
		}

		// sort by ~mask (last 2): 
		for (int i = 0; i < n; i++)
			b[a[i] / c].Add(a[i]); // count by first 2 bytes
		k = 0;
		for (int i = 0; i < c; i++) { // recombine (<=> sort)
			for (int j = 0; j < b[i].Count; j++)
				a[k++] = b[i][j];
		}
	}
}

//-----------------------------------------------------------//