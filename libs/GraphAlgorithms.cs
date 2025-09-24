//==============//
// GRAPH BASICS //
//==============//

namespace Lectures.Graph;
using Lectures.DataStructures;


//-----------------//
// MAIN ALGORITHMS //
//-----------------//

public static class Algorithms { 

	// Depth-First Search (+)
	public static void DFS(Graph G) {
		int n = G.n;
		//bool[] used = new bool[n]; // used_v
		int[] prev = new int[n]; // prev[i] -> i (dfs-tree!)
		int[] color = new int[n]; // color_v
		long[] t_in = new long[n]; // time in_v (in recursion)
		long[] t_out = new long[n]; // time out_v (in recursion)
		List<int> travers = new(); // traversal
		long time; // overall time

		int v0 = -1; // starting v


		init();
		if (v0 < 0)
			for (int v = 0; v < n; v++)
				if (color[v] == 0)
					dfs(v);
		else dfs(v0);
		return;


		//--------------| METHODS |----------------//

		// initialize
		void init() {
			time = 0;
			travers = new();
			for (int v = 0; v < n; v++) {
				//used[v] = false;
				color[v] = 0;
				prev[v] = -1;	
				t_in[v] = 0;
				t_out[v] = 0;
			}
		}
		// dfs recursion
		void dfs(int v) {
			travers.Add(v);
			color[v] = 1;
			t_in[v] = ++time;
			foreach (var e in G[v])
				if (color[e.u] == 0) {
					prev[e.u] = v; 
					dfs(e.u);
				}
			color[v] = 2;
			t_out[v] = ++time;
		}
	}

	// Topological sort (using inbound pow)
	public static List<int>? TopSort1(Graph G) {
		/* 
			ЛОГИКА АЛГОРИТМА:
			----------------
			
			1) Найдем кол-во входящих ребер для каждой из вершин (pow[])
			2) Далее находим все v: pow[v] == 0, удаляем их из графа 
				(записывая в конечный список) и пересчитываем значения pow[]
			3) Повторяем (2) пока не останется вершин или таких v: pow[v] == 0
	 	*/

		int n = G.n;
		int[] pow = new int[n];
		bool[] used = new bool[n];
		List<int> tsort = new();


		for (int v = 0; v < n; v++) // init pow
			foreach (var e in G[v])
				pow[e.u]++;

		Queue<int> queue = new(); // enqueue all pow == 0
		for (int v = 0; v < n; v++)
			if (pow[v] == 0)
				queue.Enqueue(v);
		
		while (!queue.empty) { // while any pow == 0
			while (!queue.empty) { 
				int v = queue.Peek();
				queue.Dequeue();
				tsort.Add(v);
				used[v] = true;
				foreach (var e in G[v])
					pow[e.u]--;
			}
			for (int v = 0; v < n; v++)
				if (!used[v] && pow[v] == 0)
					queue.Enqueue(v);
		}

		if (tsort.Count == n) return tsort; // if exists
		else return null;
	}

	// Topological sort (using DFS)
	public static List<int>? TopSort2(Graph G) {
		/* 
			ЛОГИКА АЛГОРИТМА:
			----------------
			
			1) Граф с циклом топологически отсортировать не получится
			2) Если из вершины не выходят ребра - ее можно поместить в конец списка
			3) В dfs вершина, из которой мы выйдем первой — та, у которой нет исходящих ребер

			Следовательно, достаточно просто выписать вершины в порядке выхода из dfs, 
			а затем полученный список развернуть, и мы получим какую-то из 
			корректных топологических сортировок.
	 	*/

		int n = G.n;
		int[] color = new int[n];
		List<int> tsort = new();
		bool flag = false;


		for (int v = 0; v < n; v++) // dfs(v) for all v
			if (color[v] == 0)
				dfs(v);

		if (flag) return null; // tsort !exist
		else { 
			tsort.Reverse();
			return tsort;
		}


		//--------------| METHODS |----------------//

		// dfs recursion 
		void dfs(int v) {
			color[v] = 1;
			foreach (var e in G[v])
				if (color[e.u] == 0) // "white" u -> dfs(u)
					dfs(e.u);
				else if (color[e.u] == 1) // "grey" u -> cycle detected
					flag = true;
			color[v] = 2;
			tsort.Add(v); // "black" v -> no more outbound edges
		}
	}

	// Bridges & Cut vertices (using height)
	public static void Find_Bridges_CutV(Graph G) {
		/* 
			ЛОГИКА АЛГОРИТМА:
			----------------
		* прямые ребра - ребра дерева dfs
		* обратные ребра - остальные ребра

		ПОИСК МОСТОВ:
		
		1) Мостами могут быть только прямые ребра
		2) Обратные ребра ведут только вверх (к предкам вершин)
		3) Мост <=> глубина вершины < min достижимая высота через ее потомка
						(h[v] - высота текущей вершины   
			 d[v] = min (h[u] - высота конца обратного ребра  (если есть: used[u] == true)
						(d[u] - метрика следующего потомка    (если есть: used[u] == false)
			данная метрика отображает, на какую min высоту мы можем подняться из вершины v

			Если (h[v] < d[u]), то высота вершины v меньше, чем min достижимая высота
			Значит, из (u -> v) иначе чем через (v, u) не попасть: (v, u) - мост

		ПОИСК ШАНИРОВ:

		1) Поиск шарниров не сильно отличается от поиска мостов
		2) Шарнир <=> глубина вершины <= min достижимая высота через ее потомка
			(Единственный крайний случай - корень: если имеет > 1 потомка - шарнир)
		
			Если (h[v] <= d[u]), то высота вершины v не больше, чем min достижимая высота
			Значит, из (потомка v [u] -> предка v [p]) иначе чем через [v] не попасть: [v] - шарнир

	 	*/

		int n = G.n;
		bool[] used = new bool[n];
		int[] h = new int[n]; // height_v
		int[] d = new int[n]; // metrics_v

		List<(int v, int u)> bridges = new(); // bridges
		List<int> cutv = new(); // cutv


		for (int v = 0; v < n; v++) // dfs(v) for all v
			if (!used[v])
				dfs(v);
		return;

		
		//--------------| METHODS |----------------//

		// dfs recursion 
		void dfs(int v, int p = -1) { // p - previous in dfs tree (parent)
			used[v] = true;

			// ! common for bridges & cutv !
			d[v] = h[v] = (p == -1 ? 0 : h[p] + 1); // if (v - first): d[v] = h[p] = 0
													// else: d[v] = h[v] = h[p] + 1
			int children = 0;
			bool is_cutv = false;

			foreach (var e in G[v])
				if (e.u != p) // next_v != prev_v
					if (used[e.u]) 
						d[v] = Math.Min(d[v], h[e.u]); // back edge -> d[v] ? h[u] (try rise)
					else {
						dfs(e.u, v);
						d[v] = Math.Min(d[v], d[e.u]); // tree edge -> d[v] ? d[u] (try rise)
						children++;

						if (h[v] <= d[e.u]) { // tree edge &&
							if (p != -1) is_cutv = true; // cutv condition (!root)
							if (h[v] != d[e.u]) bridges.Add((v, e.u)); // bridge condition
						}
					}
			if (is_cutv || (p == -1 && children > 1)) // cutv or root 
				cutv.Add(v);
		}
	}

	// Breadth-First Search
	public static void BFS(Graph G) {
		int n = G.n;
		bool[] used = new bool[n]; // used_v
		int[] prev = new int[n]; // prev[i] -> i (bfs-tree!)
		long[] dist = new long[n]; // dist_v from v0
		List<int> travers = new(); // traversal
		long steps = 0; // overall steps (max dist)

		int[] v0 = [27]; // starting v's


		init();
		Queue<int> queue = new();
		foreach (int v in v0) // enqueue starting v's
			enqueue_v(v);

		while (!queue.empty) {
			int v = queue.Peek();
			queue.Dequeue();
			travers.Add(v);
			foreach (var e in G[v])
				if (!used[e.u]) enqueue_v(e.u, v);
		}
		steps = dist[travers[^1]];
		return;


		//--------------| METHODS |----------------//

		// initialize
		void init() {
			steps = 0;
			travers = new();
			for (int v = 0; v < n; v++) {
				used[v] = false;
				prev[v] = -1;
				dist[v] = -1;
			}
		}
		// add v to queue
		void enqueue_v(int v, int p = -1) {
			used[v] = true;
			prev[v] = p;
			dist[v] = (p == -1) ? 0 : (dist[p] + 1);
			queue.Enqueue(v);
		}
	}

	// Dijkstra's algorithm
	public static void Dijkstra(Graph G) {
		/*
			Сложность алгоритма за счет использования p_queue - 
				[O(M log N) где M = E, N = V]

			По сути, Дейкстра и BFS имеют одинаковый принцип работы -
			v0 вносятся в очередь и новые смежные вершины добавляются в очередь, откуда 
			потом извлекаются для обработки:
			1) BFS - 		в порядке записи в очередь
			2) Dijkstra - 	в порядке возрастания приоритета

		*/ 

		int n = G.n;
		long[] dist = new long[n]; // dist_v from v0 (closest)
		int[] prev = new int[n]; // prev[i] -> i (bfs-tree!)

		int[] v0 = [0]; // starting v's


		init();
		Heap<(int v, long dist)> pq = // p_queue (v, dist)
			new(Comparer<(int v, long dist)>.Create((a,b) => (int)(b.dist - a.dist)));
		foreach (var v in v0) {
			dist[v] = 0;
			pq.Add((v, 0));
		}


		while (pq.size != 0) {
			var curr = pq.Top();
			pq.Pop();

			if (dist[curr.v] < curr.dist) // out-of-date info (handled last)
				continue;

			foreach (var e in G[curr.v]) { // relaxation
				long _dist = curr.dist + e.w;
				if (_dist < dist[e.u]) {
					dist[e.u] = _dist;
					prev[e.u] = curr.v;
					pq.Add((e.u, _dist));
				}
			}
		}

		//--------------| METHODS |----------------//
		
		// initialize
		void init() {
			for (int i = 0; i < n; i++) {
				dist[i] = long.MaxValue;
				prev[i] = -1;
			}
		}
	}
}
	

//-----------------------------------------------------------//

// Graph representation (Adj. list)
public class Graph {
	public int n { get => V.Count; } // v_num
	private List<List<(int u, long w)>> V { get; set; } // vertices
	public Graph() => V = new();
	public Graph(int n) : this() {
		for (int v = 0; v < n; v++) 
			V.Add(new());
	}

	public List<(int u, long w)> this[int v] {
		get => V[v];
		set => V[v] = value;
	}
	public void Set(long[,] matrix) { // via adj. matrix
		int n = matrix.GetLength(0);
		for (int i = 0; i < n; i++)
			for (int j = 0; j < n; j++)
				if (matrix[i, j] != 0)
					this[i].Add((j, matrix[i, j]));
	}
	public long[,] Get() { // as adj. matrix
		long[,] matrix = new long[n, n];
		for (int v = 0; v < n; v++)
			foreach (var e in this[v])
				matrix[v, e.u] = e.w;
		return matrix;
	}
}