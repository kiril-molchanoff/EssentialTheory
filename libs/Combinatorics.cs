//===============//
// COMBINATORICS //
//===============//

namespace Lectures.Combinatorics;


//-------------------//
// OBJECT GENERATION //
//-------------------//

public static class Generate { 

	// Compare lexicographically
	public static int Compare<T>(T[] A, T[] B, Func<T, T, int> comp) {
		/*
			ЛОГИКА АЛГОРИТМА:
			----------------

			Пусть даны две последовательности A[n],  B[m]. Тогда последовательность A < B если

			[ 1) Первые k символов A совпадают с B, но k+1 символ меньше 
			[	(k <= min(n, m): A[i] = B[i], i ∈ [1, k] && A[k+1] < B[k+1])
			[ 2) A является началом B 
				(n < m && A[i] = B[i], i ∈ [1, n])
		*/

		int n = A.Length;
		int m = B.Length;
		for (int i = 0; i < Math.Min(n, m); i++) {
			int res = comp(A[i], B[i]);
			if (res != 0) return res;
		}
		if (n != m) return n - m;
		else return 0;
	}

	// BinVectors (recursive) -> BIN(3) = [0, 0, 1] etc.
	public static void GenBinVectors(int n) {
		gen(new int[n]);

		// recursion
		void gen(int[] v, int curr = 0) {
			if (curr == n) { // exit
				v.Print();
				return;
			}
			// branching
			v[curr] = 0;
			gen(v, curr + 1);
			v[curr] = 1;
			gen(v, curr + 1);
		}
	}

	// Permutations (recursive) -> P(n)
	public static void GenPermutations(int n) {
		gen(new int[n], new bool[n]);

		// recursion
		void gen(int[] a, bool[] used, int curr = 0) {
			if (curr == n) { // exit
				a.Print();
				return;
			}
			for (int i = 0; i < n; i++) // branching
				if (!used[i]) {
					a[curr] = i + 1;
					used[i] = true;
					gen(a, used, curr + 1);
					used[i] = false;
				}
		}
	}

	// Combinations (recursive) -> C(n, m)
	public static void GenCombinations(int n, int m) {
		gen(new int[m]);

		// recursion
		void gen(int[] a, int t = 0, int curr = 0) {
			if (curr == m) { // exit
				a.Print();
				return;
			}
			for (int i = t; i < n; i++) { // branching
				a[curr] = i + 1;
				gen(a, a[curr], curr + 1);
			}
		}
	}

	// Partitions (recursive) -> PART(10) = [5, 2, 2, 1] etc.
	public static void GenPartitions(int sum) {
		gen(sum, new(), sum);

		// recursion
		void gen(int curr_sum, List<int> a, int t) {
			if (curr_sum == 0) { // exit
				a.Print();
				return;
			}
			for (int i = 1; i <= t && i <= curr_sum; i++) {
				a.Add(i);
				gen(curr_sum - i, a, a[^1]);
				a.RemoveAt(a.Count - 1);
			}
		}
	}

	/*
		ГЕНЕРАЦИЯ СЛЕДУЮЩЕГО ОБЪЕКТА:
		----------------------------

		ОБЩИЙ ПРИНЦИП вне зависимости от типа объекта такой - 
		надо найти самый правый эл., который можно изменить
		(лексикографически!) на 1, не трогая при этом остальной префикс, а затем добавить суффикс

		Чтобы найти next/prev объект:
		1) находим правейший эл., который можно увеличить/уменьшить без изменения префикса
		2) изменяем его на 1 (вверх/вниз) лексикографически
		3) дописываем min/max возможный хвост
	*/

	// Next BinVector
	public static int[] NextBinVector(int[] v) {
		/*
			ЛОГИКА АЛГОРИТМА:
			----------------

			1) Двигаясь справа налево:
				если "0", то меняем на "1" и возвращаем вектор
				если "1", то меняем на "0" и повторяем двигаемся дальше
			2) Эквивалентно прибавлению единицы к битовому вектору
		*/

		int n = v.Length;
		v = v.Clone() as int[];

		for (int i = n - 1; i >= 0; i--) // from last bit (binary addition)
			if (v[i] == 1) v[i] = 0; 		// 1 -> 0
			else { v[i] = 1; return v; }	// 0 -> 1 & abort
		return v;
	}

	// Next Permutation
	public static int[] NextPermutation(int[] a) {
		/*
			ЛОГИКА АЛГОРИТМА:
			----------------

			1) Двигаясь справа налево, находим элемент, нарушающий убывающую последовательность - a[l]
  			2) Двигаясь справа налево, находим мін елемент, больший a[l] - a[r]
  			3) Меняем местами a[l] <-> a[r]
			4) Переворачиваем правую часть [l+1 .. n-1]
		*/

		int n = a.Length;
		a = a.Clone() as int[];
		int l = -1, r = n - 1; // init l, r

 		for (int i = n - 2; i >= 0; i--) // rightmost non-growing el in seq - a[l]
			if (a[i] < a[i + 1]) { l = i; break; }

		if (l == -1) { // if last_perm
			Array.Reverse(a);
			return a;
		}

		for (int i = n - 1; i > l; i--) // rightmost el > a[l] - a[r]
			if (a[i] > a[l]) { r = i; break; }

		(a[l], a[r]) = (a[r], a[l]); // swap a[l] <-> a[r]
		Array.Reverse(a, l + 1, n - (l + 1)); // reverse [l + 1 .. end]
		return a;
	}

	// Next Combination
	public static int[] NextCombination(int[] a, int n) {
		/*
			ЛОГИКА АЛГОРИТМА:
			----------------

			1) Двигаясь справа налево, находим элемент, который может быть увеличен
  			2) Увеличиваем его на 1
			3) Начиная со следующего, каждый a[i] = a[i - 1] + 1; 
		*/

		int m = a.Length;
		a = a.Clone() as int[];

		for (int i = m - 1; i >= 0; i--) { // from the right
			int prev = (i == m - 1 ? n + 1 : a[i + 1]);
			if (prev - a[i] > 1) { // if can be increased (not {1, 2, 3, 4, 5 ... n})
				a[i]++; // increase by 1
				for (int j = i + 1; j < m; j++) // add min suffix
					a[j] = a[j - 1] + 1;
				return a;
			}
		}
		for (int i = 0; i < m; i++) // if last_comb
			a[i] = i + 1;
		return a;
	}

	// Next Partition
	public static List<int> NextPartition(List<int> a) {
		/*
			ЛОГИКА АЛГОРИТМА:
			----------------

			Рассматриваемый алгоритм находит следующее разбиение на слагаемые, при этом 
			разбиение упорядоченно по возрастанию!

			1) Уменьшим a[^1] на 1, увеличим a[^2] на 1:
			a) Если a[^2] > a[^1], то a[^2] += a[^1]
			b) Если 2 * a[^2] < a[^1], то разбиваем a[^1] на два слагаемых (a = a[^2]; b = a[^1] - a)
				Повторяем этот процесс, пока разбиение остается корректным, то есть 
				предпоследнее слагаемое хотя бы в два раза меньше последнего.
		*/

		a = new List<int>(a);
		a[^1]--; // reduce last by 1
		a[^2]++; // increase pre-last by 1

		if (a[^2] > a[^1]) {
			a[^2] += a[^1];
			a.RemoveAt(a.Count - 1);
		} 
		else
			while (2 * a[^2] <= a[^1]) { // split last in two
				a.Add(a[^1] - a[^2]); // a = a[^1] - a[^2]
				a[^2] = a[^3]; // b = a[^2] (now a[^3])
			}
		return a;
	}
}

	
//-----------------------------------------------------------//
