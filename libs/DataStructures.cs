//=================//
// DATA STRUCTURES //
//=================//

namespace Lectures.DataStructures;



//---------------//
// DYNAMIC ARRAY //	 -  self-resizing array
//---------------//

public class DynamicArray<T> {
/* 
	ДИНАМИЧЕСКИЙ или РАСШИРЯЮЩИЙСЯ МАССИВ:
	=====================================

	Массив, который может изменять свой размер в зависимости от кол-ва эл.
	Динамические массивы обычно используют, когда заранее предсказать размер
	массива сложно или невозможно. 

	У динамических массивов помимо операций доступа и изменения эл. есть ещё min три:
		* Добавить в конец массива элемент x
		* Удалить последний элемент массива
		* Узнать размер массива

	При этом все операции должны выполняться за O(1) — 
	необязательно в худшем случае, но амортизировано! (в среднем)

	Если обычные массивы — это просто последовательные области в памяти, 
	то динамический массив обычно реализуют как структуру, которая содержит:
		* указатель на массив arr
		* размер этого массива
		* текущее число элементов

	При этом внутренний массив расширяют (деаллоцируют и заново аллоцируют с [>] размером), 
	когда он становится полностью заполненным, и требуется добавить ещё один элемент. 
	Также опционально можно сжимать массив, когда доля заполненных элементов станет малой —
	это позволит вернуть не использующуюся память.
*/

	// FIELDS
	public const int def_capacity = (1 << 3);
	private T[] t { get; set; } 				// base array
	public int capacity { get => t.Length; }	// capacity (max items)
	public int size { get; private set; }		// size (curr items)

	// CONSTRUCTORS
	public DynamicArray() : this(def_capacity) {}
	public DynamicArray(int capacity) => Resize(capacity);  // init with given capacity
	public DynamicArray(T[] arr) : this() { Add(arr); }

	// item accessor
	private bool IsIndex(int i) => (0 <= i && i < size);
	public T this[int i] {  
		get => IsIndex(i) ? t[i] : throw new Exception();
		set => t[i] = IsIndex(i) ? value : throw new Exception();
	}


	// METHODS (MAIN):
	public void Add(T item) {  // add last (? resize(x2))	[~O(1)]
		if (size == capacity)
			Resize(capacity * 2);
		this[size++] = item;
	}
	public void Add(T[] arr) {
		for (int i = 0; i < arr.Length; i++)
			Add(arr[i]);
	}
	public void RemoveLast() {  // delete last (? resize(x0.5))	[~O(1)]
		size--;
		if (4*size <= capacity && capacity / 2 >= def_capacity)
			Resize(capacity / 2);
	}

	// METHODS (!):
	public void Resize() => Resize(def_capacity);
	public void Resize(int _capacity) {	 // resize with given capacity 	[O(n)]
		T[] _t = new T[_capacity];
		for (int i = 0; i < size && i < _capacity; i++)
			_t[i] = t[i];
		t = _t;
	}

	// METHODS (+):
	public void Clear() {  // clear  [O(n)]
		t = new T[capacity];
		size = 0;
	}
	public void Reset() {  // reset to init  [O(n)]
		Resize();
		Clear();
	}
	public T[] ToArray() {  // to array  [O(n)]
		T[] _t = new T[size];
		for (int i = 0; i < size; i++)
			_t[i] = t[i];
		return _t; 
	}
}


//--------------//
// LINKED LISTS //	-  basic data structure
//--------------//

public class LinkedList<T> { // Linked List (-> next)

	// FIELDS:
	public LL_Node<T>? head { get; private set; } // first el.
	public LL_Node<T>? tail { get; private set; } // last el.
	public int size { get; private set; } // list size

	public bool empty { get => size == 0; }

	// CONSTRUCTORS: 
	public LinkedList() : this(null) {}
	public LinkedList(LL_Node<T>? head) {
		this.head = head;
		this.tail = head;
	}


	// METHODS:
	// add item as last  [O(1)]
	public void AddLast(T item) {
		LL_Node<T> x = new(item);
		if (empty) head = x;
		else tail.next = x;
		tail = x;
		size++;
	}
	// add item as first  [O(1)]
	public void AddFirst(T item) {
		LL_Node<T> x = new(item);
		if (empty) tail = x;
		else x.next = head;
		head = x;
		size++;
	}
	// remove item  [O(n)]
	public bool Remove(T item) {
		if (empty) return false; // empty list
		if (head.item.Equals(item)) { // remove head
			if (size == 1)
				tail = null;
			head = head.next;
			size--;
			return true;
		}

		for (var x = head; x != tail; x = x.next) { // find el. to remove (y) - (head, tail]
			var y = x.next;
			if (y.item.Equals(item)) { // el. found
				x.next = y.next;
				if (y == tail) 
					tail = x;
				size--;
				return true;
			}
		}
		return false;
	}
	// remove first el.  [O(1)]
	public bool RemoveFirst() {
		if (empty) return false; // empty list
		else {
			head = head.next;
			size--;
			return true;
		}
	}


	// contains el. by item  [O(n)]
	public bool Contains(T item) {
		foreach (var x in this.Traverse())
			if (x.item.Equals(item))
				return true;
		return false;
	}
	// find el. by item  [O(n)]
	public LL_Node<T> Find(T item) {
		foreach (var x in this.Traverse())
			if (x.item.Equals(item))
				return x;
		return null;
	}
	// clear list
	public void Clear() {
		head = null;
		tail = null;
		size = 0;
	}
	

	// OTHER METHODS:
	public IEnumerable<LL_Node<T>> Traverse() {	// traverse head -> tail
		for (var x = head; x != null; x = x.next)
			yield return x;
	}
}

public class CircularList<T> { // Circular Linked List (tail -> head)

	// FIELDS:
	public LL_Node<T>? head { get; private set; } // first el.
	public LL_Node<T>? tail { get; private set; } // last el.
	public int size { get; private set; } // list size

	public bool empty { get => size == 0; }

	// CONSTRUCTORS: 
	public CircularList(): this(null) {}
	public CircularList(LL_Node<T>? head) {
		this.head = head;
		this.tail = head;
	}


	// METHODS:
	// add item  [O(1)]
	public void Add(T item) {
		LL_Node<T> x = new(item);
		if (empty) head = x;
		else tail.next = x;
		tail = x;
		tail.next = head;
		size++;
	}
	// remove item  [O(n)]
	public bool Remove(T item) {
		if (empty) return false; // empty list
		if (head.item.Equals(item)) { // remove head
			if (size == 1) { // last el.
				head = null;
				tail = null;
			}
			else { // isn't last el.
				head = head.next;
				tail.next = head;
			}
			size--;
			return true;
		}

		for (var x = head; x != tail; x = x.next) { // find el. to remove - (head, tail]
			var y = x.next;
			if (y.item.Equals(item)) { // el. found
				x.next = y.next;
				if (y == tail) { 
					tail = x;
					tail.next = head;
				}
				size--;
				return true;
			}
		}
		return false;
	}
	// find el. by item  [O(n)]
	public bool Contains(T item) {
		foreach (var x in this.Traverse())
			if (x.item.Equals(item))
				return true;
		return false;
	}
	public LL_Node<T>? Find(T item) {
		foreach (var x in this.Traverse())
			if (x.item.Equals(item))
				return x;
		return null;
	}
	// clear list
	public void Clear() {
		head = null;
		tail = null;
		size = 0;
	}
	

	// OTHER METHODS:
	public IEnumerable<LL_Node<T>> Traverse() {	// traverse head -> tail
		var x = head;
		do {
			if (x == null) throw new Exception();
			yield return x;
			x = x.next;
		}
		while (x != head);
	}
}

public class DoublyList<T> { // Doubly Linked List ( prev <- / -> next)

	// FIELDS:
	public LL_Node<T>? head { get; private set; } // first el.
	public LL_Node<T>? tail { get; private set; } // last el.
	public int size { get; private set; } // list size

	public bool empty { get => size == 0; }

	// CONSTRUCTORS: 
	public DoublyList() : this(null) {}
	public DoublyList(LL_Node<T>? head) {
		this.head = head;
		this.tail = head;
	}


	// METHODS:
	// add item as last  [O(1)]
	public void AddLast(T item) {
		LL_Node<T> x = new(item);
		if (empty) head = x;
		else {
			tail.next = x;
			x.prev = tail;
		}
		tail = x;
		size++;
	}
	// add item as first  [O(1)]
	public void AddFirst(T item) {
		LL_Node<T> x = new(item);
		if (empty) tail = x;
		else {
			head.prev = x;
			x.next = head;
		}
		head = x;
		size++;
	}
	// remove item  [O(n)]
	public bool Remove(T item) {
		if (empty) return false; // empty list

		foreach (var x in this.Traverse()) { // find el. to remove - [head, tail]
			if (x.item.Equals(item)) { // el. found
				var y = x.prev; // prev el.
				var z = x.next; // next el.

				if (x != head) y.next = z;
				else head = z;
				if (x != tail) z.prev = y;
				else tail = y;

				size--;
				return true;
			}
		}
		return false;
	}
	// remove first el.  [O(1)]
	public bool RemoveFirst() {
		if (empty) return false; // empty list
		else {
			if (size == 1)
				tail = null;
			head = head.next;
			size--;
			return true;
		}
	}
	// remove last el.  [O(1)]
	public bool RemoveLast() {
		if (empty) return false; // empty list
		else {
			if (size == 1)
				head = null;
			tail = tail.prev;
			size--;
			return true;
		}
	}
	// contains el. by item  [O(n)]
	public bool Contains(T item) {
		foreach (var x in this.Traverse())
			if (x.item.Equals(item))
				return true;
		return false;
	}
	// find el. by item  [O(n)]
	public LL_Node<T> Find(T item) {
		foreach (var x in this.Traverse())
			if (x.item.Equals(item))
				return x;
		return null;
	}
	// clear list
	public void Clear() {
		head = null;
		tail = null;
		size = 0;
	}
	

	// OTHER METHODS:
	public IEnumerable<LL_Node<T>> Traverse() {	// traverse head -> tail
		for (var x = head; x != null; x = x.next)
			yield return x;
	}
	public IEnumerable<LL_Node<T>> TraverseBack() { // traverse tail -> head
		for (var x = tail; x != null; x = x.prev)
			yield return x;
	}
}

public class LL_Node<T> { // Linked List Node
	public T item { get; set; }
	public LL_Node<T>? next { get; set; }
	public LL_Node<T>? prev { get; set; }

	public LL_Node(T item) : this(item, null) {}
	public LL_Node(T item, LL_Node<T>? next) : this(item, next, null) {}
	public LL_Node(T item, LL_Node<T>? next, LL_Node<T>? prev) {
		this.item = item;
		this.next = next;
		this.prev = prev;
	}
}



//-----------------//
//  QUEUE & STACK  //  -  FIFO | LIFO  structures
//-----------------//

public class Queue<T> { // Queue (via Linked List)

	// FIELDS:
	private LinkedList<T> list { get; set; }	// linked list
	public int size { get => list.size; }		// list size

	public bool empty { get => list.empty; }


	// CONSTRUCTORS:
	public Queue(LinkedList<T>? list) => this.list = list;
	public Queue() : this(new()) {}


	// METHODS (MAIN):
	// enqueue el.  [O(1)]
	public void Enqueue(T item) => list.AddLast(item);
	// dequeue el.  [O(1)]
	public void Dequeue() => list.RemoveFirst();
	// peek first   [O(1)]
	public T? Peek() => (!empty) ? list.head.item : throw new Exception();

	public void Clear() => list.Clear();


	// OTHER METHODS:
	public IEnumerable<T> Traverse() {
		foreach (var x in list.Traverse())
			yield return x.item;
	}
}

public class Stack<T> { // Stack (via Linked List)
/*
	В отличие от реализации стека через массивы, здесь мы
	уже уходим от некоторых ограничений - нам не надо пересоздавать
	массив при добавление в него или удалении из него данных. Достаточно переустановить
	ссылку на эл. head (верхушка стека). При этом алгоритмическая сложность обоих методов
	Push и Pop составляет O(1)

	Таким образом, мы получили относительно простое и достаточно эффективное решение.
*/

	// FIELDS:
	private LinkedList<T> list { get; set; }	// linked list
	public int size { get => list.size; }		// list size

	public bool empty { get => size == 0; }


	// CONSTRUCTORS:
	public Stack(LinkedList<T>? list) => this.list = list;
	public Stack() : this(new()) {}


	// METHODS (MAIN):
	// push el. into stack  [O(1)]
	public void Push(T item) => list.AddFirst(item);

	// pop el. from stack  [O(1)]
	public void Pop() => list.RemoveFirst();

	// get top el.  [O(1)]
	public T? Top() => (!empty) ? list.head.item : throw new Exception();

	public void Clear() => list.Clear();


	// OTHER METHODS:
	public IEnumerable<T> Traverse() {
		foreach (var x in list.Traverse())
			yield return x.item;
	}
}

public class FixedStack<T> {  // Stack of fixed capacity
/*
	Фиксированная длина массива накладывает ограничение на работу со стеком.
	Чтобы решить эту проблему, нам надо динамически менять длину массива.

	Однако следует помнить:
	----------------------

	изначальное выделение больших объемов памяти увеличит совокупную память, 
	потребляемую программой. При этом не факт, что хотя бы 1/2 будет использоваться.
										Х
	если увеличивать/уменьшать понемногу размер массива, то это увеличит частоту
	перераспределения памяти, что в конечном счете ведет к уменьшению производительности.


	Таким образом, стек стал более гибким в отношении размеров массива, однако
	сохранил ряд недостатков, связанных с массивами - необходимости перераспределения
	памяти при добавлении или удалении данных, т.п.
*/

	// FIELDS:
	public readonly int capacity;

	private T[] t { get; set; }				// base array
	public int size { get; private set; }	// size (item count)

	public bool full { get => size == capacity; }
	public bool empty { get => size == 0; }


	// CONSTRUCTORS:
	public FixedStack(int capacity) {
		this.capacity = capacity;
		t = new T[capacity];
		size = 0;
	}


	// METHODS (MAIN):
	// push el. into stack  [O(1)]
	public void Push(T item) {
		if (full) throw new Exception();
		else t[size++] = item;
	}

	// pop el. from stack  [O(1)]
	public void Pop() {
		if (empty) throw new Exception();
		else size--; 
	}
	// get top el.  [O(1)]
	public T Top() {
		if (empty) throw new Exception();
		else return t[size - 1]; 
	}

	public void Clear() => size = 0;
}

public class DynArrStack<T> {  // Stack (via Dynamic Array)

	// FIELDS:
	private DynamicArray<T> t { get; set; }	// base dynamic array
	public int size { get => t.size; } 		// size (item count)

	public bool empty { get => size == 0; }


	// CONSTRUCTORS:
	public DynArrStack(T[] arr) => t = new(arr);
	public DynArrStack() => t = new();


	// METHODS (MAIN):

	// push el. into stack  [~O(1)]
	public void Push(T item) => t.Add(item);

	// pop el. from stack  [~O(1)]
	public void Pop() => t.RemoveLast();

	// get top el.  [O(1)]
	public T? Top() => (!empty) ? t[size - 1] : throw new Exception();

	public void Clear() => t.Clear();
}

public class Deque<T> {		// 2-directional queue (via Doubly List)
/*
	Дек (DEQUE) представляет двустороннюю очередь, в которой элементы можно добавлять как
	в начало, так и в конец. Удаление также может идти как с начала, так и с конца.

	Поскольку реализовать добавление и удаление нужно с двух сторон, то за основу 
	реализации можно взять организацию двусвязного списка (т.к. это он и есть)
*/

	// FIELDS:
	private DoublyList<T> list { get; set; }	// linked list
	public int size { get => list.size; }		// list size

	public bool empty { get => size == 0; }


	// CONSTRUCTORS:
	public Deque(DoublyList<T> list) => this.list = list;
	public Deque() : this(new()) {}


	// METHODS (MAIN):
	public void AddLast(T item) => list.AddLast(item);
	public void AddFirst(T item) => list.AddFirst(item);
	public void RemoveLast() => list.RemoveLast();
	public void RemoveFirst() => list.RemoveFirst();

	public T? PeekFirst() => (!empty) ? list.head.item : throw new Exception();
	public T? PeekLast() => (!empty) ? list.tail.item : throw new Exception();
}



//--------------------//
// HEAP (via P_QUEUE) //
//--------------------//

public class Heap<T> // Binary Heap
where T: notnull {
/*
	ДВОИЧНАЯ КУЧА (ОЧЕРЕДЬ С ПРИОРИТЕТОМ):
	=====================================

	КУЧА - абстрактная структура данных, поддерживающая следующие операции:
		* нахождение max
		* удаление max
		* добавление нового элемента в кучу
	Другое название, лучше отражающее функциональность — очередь с приоритетами.

	
	УСТРОЙСТВО ДВОИЧНОЙ КУЧИ:
	------------------------

	Двоичная куча (пирамида, сортирующее дерево) — реализация очереди с приоритетами, 
	использующая корневое дерево, для которого выполнены 3 условия:

	---------------------------------------------------------------------------------------
		(1) Значение в любой вершине не меньше, чем значения её потомков
		(2) У любой вершины не более двух сыновей
		(3) Слои заполняются последовательно сверху вниз и слева направо, без «дырок»
	---------------------------------------------------------------------------------------

	Двоичная куча строится неоднозначно. Фиксирована только сама структура и предикат 
	«родитель <= детей».

	Обозначим высоту дерева как h. Т.к. куча состоит из нескольких заполненных слоев
	и 1-го заполненного частично, и каждый следующий слой содержит в два раза больше вершин
	то высота дерева будет O(log2n)

	Как и любая очередь с приоритетами, двоичная куча должна уметь выполнять операции:
		1) Нахождение max   O(1)
		2) Удаление max     O(h = log2n)
		3) Добавление нового элемента   O(h = log2n)
	Помимо основных трёх, можно определить и другие


	РЕАЛИЗАЦИЯ:
	----------
	Хранить кучу будем в виде массива t, где у корня индекс равен 1, 
	а у вершины k индексы ее детей равны (2k) и (2k+1). t[0] при этом остается пустой.
		
        	Представление кучи в памяти
		p:	     1   2   3 
			  _ [ ] [ ] [ ] ... 
        v:	  1 2 3 4 5 6 7
        i:  0 1 2 3 4 5 6 7

    Дальше определим две вспомогательные функции, которые восстанавливают инварианты 
    кучи при изменении значения одного эл.

	SIFT_DOWN  -  Если значение эл. уменьшается, 
	чтобы исполнялось (1) условие, возможно, эл. нужно опустить. Это 
	можно сделать, несколько раз итеративно меняя эл. с его большим потомком, 
	если эл. меньше. Так как каждый раз мы опускаемся вниз по дереву, 
	то работать такая функция будет за его высоту h = log2n
	
	SIFT_UP  -  Если значение эл. увеличивается, 
	чтобы исполнялось (1) условие, возможно, эл. нужно поднять. Это 
	можно сделать, несколько раз итеративно меняя эл. с его непосредственным родителем, 
	если эл. больше. Так как каждый раз мы поднимаемся вверх по дереву, 
	то работать такая функция будет за его высоту h = log2n

	
	"ПОЛЕЗНЫЕ ОПЕРАЦИИ":
	-------------------
	1) Нахождение max					-> [O(1)]
			возвращаем корень t[1]

	2) Удаление max 					-> [O(log2n)]
			замещаем корень последним эл.
			удаляем последний эл. массива
			запускаем sift_down из корня (чтобы опустить его на нужное место)

	3) Добавление нового эл. 			-> [O(log2n)]
			добавляем новый эл. в конец массива
			запускаем sift_up из него (чтобы поднять его на нужное место)


	Примечание: Если рассматривать не двоичную, а d-кучу 
				(у вершины не более d потомков), то время работы для любых d = const

	
	ПОСТРОЕНИЕ ЗА O(n):
	------------------
	Кучу из n эл. можно построить добавляя их по одному за [O(nlog2n)]
	Это уже довольно быстро, но можно добиться [O(n)]:
		Нам всего-то нужно переупорядочить эл. массива так, чтобы:
		{ t[i] >= t[2i],
		{ t[i] >= t[2i+1],	для i = [1..n]		(родитель >= детей)

	Это свойство кучи можно восстанавливать с конца: будем постепенно увеличивать 
	суффикс, на котором оно выполняется, с помощью sift_down(i) для всех i = [n..1]

	Почему это работает за O(n)? Оценим сверху суммарное кол-во операций.
	У нас для каждой высоты i будет не больше 2^(h−i) вершин на ней:
		{n - кол-во вершин, 
		{n = 2^h - 1  =>  h = log2(n+1)
			h
			S [2^(h-i)*i]  =  2^(h+1)-h-2  <=  2^(log2(n+1) + 1)-h-2  =  2n-h  =  O(n)
		   i=1 			 по ММИ
*/

	// FIELDS:
	private DynamicArray<T> t { get; set; }	// base dynamic array
	public int size { get => t.size - 1; }	// size (curr items)
	public IComparer<T> comp { get; set; }	// T item comparer

	public bool empty { get => size == 0; }

	// CONSTRUCTORS:
	public Heap(T[] arr, IComparer<T> comp) : this(comp) { Build(arr); }	// [O(n)]
	public Heap(IComparer<T> comp) {  
		t = new(); 
		t.Add(default(T)); 
		this.comp = comp;
	}
	

	// METHODS (MAIN):
	public T? Top()				// return root  [O(1)]
		=> (!empty) ? t[root] : throw new Exception();
	public void Pop() {			// delete root  [O(log2n)]
		t[root] = t[size];
		t.RemoveLast();
		SiftDown(root);
	}
	public void Add(T item) {	// add item  [O(log2n)]
		t.Add(item);
		SiftUp(size);
	}
	public void Build(T[] arr) {	// build heap from array  [O(n)]
		t.Reset();
		t.Add(default(T));
		t.Add(arr);
		for (int i = size; i > 0; i--) // restore suff from <-
			SiftDown(i);
	}

	// METHODS (!):
	private const int root = 1;
	private int parent(int v) => v/2;  
	private int son_l(int v) => v*2;
	private int son_r(int v) => v*2 + 1;

	private void SiftUp(int v) { // [O(h) = O(log2n)]
		while (v > root && comp.Compare(t[v], t[parent(v)]) > 0) {
			(t[v], t[parent(v)]) = (t[parent(v)], t[v]);
			v = parent(v);
		}
	}
	private void SiftDown(int v) { // [O(h) = O(log2n)]
		while (son_l(v) <= size) {
			int l = son_l(v);
			int r = son_r(v);
			int u = (r <= size && comp.Compare(t[r], t[l]) > 0) ? r : l;

			if (comp.Compare(t[v], t[u]) >= 0)
				break;

			(t[v], t[u]) = (t[u], t[v]);
			v = u;
		}
	}
}



//-----------------//
// BIN SEARCH TREE //
//-----------------//

public class BST<T> // Binary Search Tree (BST)
where T: notnull {
/*
	ДЕРЕВЬЯ (СТРУКТУРА):
	===================

	ДЕРЕВО - одна из наиболее распространенных структур данных в программировании.
	Состоит из набора вершин (узлов, нод) и ориентированных рёбер (ссылок)
	между ними. Вершины связаны таким образом, что от какой-то одной вершины, называемой
	корневой, можно дойти до всех остальных единственным способом.

	Связанные определения:
		* Родитель [v] 	- вершина, из которой есть прямая ссылка в v
		* Дети [v]		- вершины, в которые из v есть прямая ссылка
		* Предки [v]	- родители, их родители, и т.д.
		* Потомки [v]	- дети, их дети, и т.д.
		* Лист			- вершина, не имеющая детей
		* Поддерево [v]	- вершина дерева v вместе со всеми её потомками
		* Степень [v] 	- количество детей v
		* Глубина [v] 	- расстояние от корня до v
		* Высота дерева - максимальная из глубин всех вершин

	Деревья чаще всего представляются в памяти:
	1) как динамически создаваемые структуры с явными указателями на своих детей
	2) как элементы массива, связанные отношениями, неявно определёнными их позициями

	Деревья также используются в контексте графов.


	БИНАРНЫЕ ДЕРЕВЬЯ ПОИСКА:
	-----------------------
	Бинарное дерево поиска (binary search tree, BST) -
	дерево, для которого выполняются следующие свойства:
		* max кол-во детей каждой вершины = 2
		* все вершины имеют сравнимаемый ключ
		* у всех вершин левого поддерева v ключ <= ключа v
		* у всех вершин правого поддерева v ключ > ключа v
		* оба поддерева - бинарные деревья поиска (и т.д. рекуррентно)

	Из названия следует, что основное преимущество бинарных деревьев поиска в том, 
	что в них можно легко производить поиск элементов.

	Чаще всего бинарные деревья поиска хранят в виде структур - по одной на каждую вершину.
	В них записаны ссылки (возможно, пустые) на правого и левого сына, ключ + т.п.

	! ВАЖНО !
	Predecessor  &  Successor 	- следующий эл. строго >/< заданного - по сути есть (строгий)
	lower_bound   	upper_bound
*/


	// FIELDS:
	public BST_Node<T>? root { get; private set; }	// root node
	public int size { get; private set; }			// tree size
	public IComparer<T> comp { get; set; }			// T item comparer


	// CONSTRUCTOR:
	public BST(IComparer<T> comp) {
		root = null;
		size = 0;
		this.comp = comp;
	}


	// METHODS (MAIN):
	public void Insert(T item) => Insert(item, root);  // add item to BST  [O(h)]
	public void Insert(T item, BST_Node<T> t) {
		if (root == null) {  // if empty
			root = new(item);
			return;
		}

		if (comp.Compare(item, t.item) < 0)
			if (t.l != null) Insert(item, t.l);		// item < t.item -> go left
			else t.l = new(item, t);
		else if (comp.Compare(item, t.item) > 0)
			if (t.r != null) Insert(item, t.r);		// item > t.item -> go right
			else t.r = new(item, t); 
		else t.cnt++; 								// item = t.item -> cnt++

		size++;
	}

	public int Count(T item) => Count(item, root);  // count item  [O(h)]
	public int Count(T item, BST_Node<T>? t) {
		if (t == null) return 0;
		if (comp.Compare(item, t.item) == 0) return t.cnt;
		return (comp.Compare(item, t.item) < 0) ? Count(item, t.l) : Count(item, t.r);
	}

	public BST_Node<T>? Find(T item) => Find(item, root);  // find item  [O(h)]
	public BST_Node<T>? Find(T item, BST_Node<T>? t) {
		if (t == null) return null;
		if (comp.Compare(item, t.item) == 0) return t;
		return (comp.Compare(item, t.item) < 0) ? Find(item, t.l) : Find(item, t.r);
	}

	public bool Remove(T item) {  // remove item from BST  [O(h)]
		BST_Node<T>? v = Find(item);
		if (v == null) return false; // no item

		if (v.cnt > 1) { // item cnt > 1
			v.cnt--;
			size--;
			return true;
		}

		if (v.son_cnt == 2) {	// 2 sons
			BST_Node<T> u = FindMax(v.l); // u - leaf!
			Unlink(u);

			// link v.p <-> u
			if (v != root)
				if (v.is_left) v.p.l = u;
				else v.p.r = u;
			else root = u;
			u.p = v.p;

			// link v.l&r <-> u
			if (u != v.l) { u.l = v.l;	v.l.p = u; } // u can't be v.r: u = predecessor (l_tree)
			if (u != v.r) { u.r = v.r;	v.r.p = u; }

		}
		else Unlink(v); // 0 or 1 son



		v.Clear();
		size--;
		return true;
	}
	private void Unlink(BST_Node<T> v) {
		BST_Node<T>? u;
		if (v.son_cnt == 0) u = null;
		else u = (v.l != null) ? v.l : v.r; // select son to replace v

		// link v.p <-> v.l/r	
		if (v != root)
			if (v.is_left) v.p.l = u;
			else v.p.r = u;
		else root = u; // set new root (son_l/r || null)
		if (u != null) u.p = v.p;
	}


	public BST_Node<T>? Successor(T item) => Successor(Find(item)); // next > v  [O(h)]
	public BST_Node<T>? Successor(BST_Node<T>? v) {
		if (v == null) // no item
			return null;

		if (v.r != null) // has son_r
			return FindMin(v.r); // find min in son_r
		else { 
			// find first p > v
			BST_Node<T> p = v.p;
			while (p != null && comp.Compare(p.item, v.item) < 0) {
				v = p;
				p = v.p;
			}
			return p;  // p > v || p = null
		}
	}
	public BST_Node<T>? Predecessor(T item) => Predecessor(Find(item)); // next < v  [O(h)]
	public BST_Node<T>? Predecessor(BST_Node<T>? v) {
		if (v == null) // no item
			return null;
		
		if (v.l != null) // has son_l
			return FindMax(v.l); // find max in son_l
		else {
			// find first p < v
			BST_Node<T> p = v.p;
			while (p != null && comp.Compare(p.item, v.item) > 0) {
				v = p;
				p = v.p;
			}
			return p;  // p < v || p = null
		} 
	}
	public BST_Node<T>? FindMin() => FindMin(root); // find min item  [O(h)]
	public BST_Node<T>? FindMin(BST_Node<T>? t) {
		if (t == null) return t.p;
		else return FindMin(t.l);  // left-most
	}
	public BST_Node<T>? FindMax() => FindMax(root); // find max item  [O(h)]
	public BST_Node<T>? FindMax(BST_Node<T>? t) {
		if (t == null) return t.p;
		else return FindMax(t.r);  // right-most
	}


	// OTHER METHODS:
	public DynamicArray<BST_Node<T>> Traverse() => Traverse(root); // traverse (min -> max)
	public DynamicArray<BST_Node<T>> Traverse(BST_Node<T>? start) {
		DynamicArray<BST_Node<T>> list = new();
		traverse(start);
		return list;

		// recursion
		void traverse(BST_Node<T>? t) {
			if (t != null) {
				traverse(t.l);
				list.Add(t);
				traverse(t.r);
			}
		}
	}
}


public class BST_Node<T> // BST Node
where T: notnull {

	public T item { get; set; }
	public BST_Node<T>? p { get; set; } // parent
	public BST_Node<T>? l { get; set; } // son_l
	public BST_Node<T>? r { get; set; } // son_r
	public int cnt { get; set; }		// cnt (doublets of item)

	public bool is_left { get => p.l == this; }
	public int son_cnt {
		get {
			int cnt = 0;
			if (l != null) cnt++;
			if (r != null) cnt++;
			return cnt;
		}
	}

	public BST_Node(T item) : this(item, null) {}
	public BST_Node(T item, BST_Node<T>? p) {
		this.item = item;
		this.p = p;
		cnt = 1;
	}
	public void Clear() { p = null; l = null; r = null; }
}


//----------------------------------------------------------//



//----------------------//
// BITSET & compression //
//----------------------//


public class Bitset {
/*
	Нумерованные множества можно представлять в виде булевых массивов: если элемент x 
	присутствует в множестве, то x-й элемент массива будет 1, в противном случае 0

	Разные теоретико-множественные операции можно свести к поэлементным операциям булевыми массивами. 
	Например: 
		Объединение множеств — побитовое OR.
		Пересечение множеств — побитовое AND.
		Симметрическая разность — побитовый XOR.

	Процессор устроен так, что работает не с отдельными битами, а сразу с блоками по 32 или 64 бита
	 — эта величина называется машинным словом — и поэтому операции, затрагивающие лишь один бит, 
	на самом деле «стоят» столько же, сколько и операции над всеми битами int или long.

	Здесь появляется следующая идея оптимизации: сгруппировать элементы булева массива в блоки
	размера 64 и каждый такой блок представить 64-битным двоичным числом. Тогда можно применять 
	соответствующие побитовые операцию сразу к 	64 элементам и тратить на это один процессорный такт 
	вместо 64-х.


	BITSET  -  битовое множество (досл.)
	====== 

	БИТСЕТ - структура, ведущая себя как большое число со всеми стандартными битовыми операциями:
	
		"Все, где есть массив 0-1, можно ускорить битсетом и побитовой арифметикой (с)"
*/

	// FIELDS:
	public const int word = 64;							// register capacity
	public const ulong mask_full = ulong.MaxValue;		// 111..11
	public const ulong mask_empty = 0;					// 000..00

	public int size { get; }			// number of bits needed
	public int length { get; }			// number of registers
	public ulong[] t { get; set; }		// register array (mask) - bitset itself

	public Bitset() : this(word) {}
	public Bitset(int size) {
		this.size = size;
		this.length = (size / word) + ((size % word != 0) ? 1 : 0);
		t = new ulong[length];
	}
	public Bitset(ulong[] t) : this(t.Length * word) {
		for (int reg = 0; reg < length; reg++)
			this.t[reg] = t[reg];
	}
	public Bitset(int[] set) : this(set.Length) {
		for (int k = 0; k < size; k++)
			this[k] = set[k];
	}


	// METHODS (!):
	public int reg(int k) => k / word;	// register of k-th el.
	public int ind(int k) => k % word;	// index of k-th el.

	// get k-th el. state
	public int this[int k] {
		get => (int)((t[reg(k)] >> ind(k)) & 1);
		set {
			switch (value) {
				case 0: Remove(k); 
					break;
				case 1: Add(k); 
					break;
				default: throw new Exception();
			}
		}
	}
	// set all to '1'		O(n / w)
	public void Set() {
		for (int reg = 0; reg < length; reg++) {
			ulong temp = 1;
			t[reg] = mask_full; 
		}
	}
	// reset all to '0'		O(n / w)
	public void Reset() {
		for (int reg = 0; reg < length; reg++)
			t[reg] = mask_empty;
	}
	// flip '0' <-> '1'		O(n / w)
	public void Flip() {
		for (int reg = 0; reg < length; reg++)
			t[reg] = ~t[reg];
	}
	// count included el.	O(n / w)
	public int Count() {
		int cnt = 0;
		for (int k = 0; k < size; k++) 
			cnt += this[k];
		return cnt;
	}
	// contains any el.		O(n / w)
	public bool Any() {
		for (int k = 0; k < size; k++)
			if (this[k] == 1)
				return true;
		return false;
	}

	// add k-th el. to set 			O(1)
	public void Add(int k) => t[reg(k)] |= (1ul << ind(k));

	// remove k-th el. from set 	O(1)
	public void Remove(int k) => t[reg(k)] &= (~(1ul << ind(k)));

	// invert k-th el. state		O(1)
	public void Invert(int k) => t[reg(k)] ^= (1ul << ind(k));


	// OPERATORS & ETC.
	public static Bitset operator &(in Bitset a, in Bitset b) {
		Bitset c = new(a.size);
		for (int reg = 0; reg < c.length; reg++)
			c.t[reg] = a.t[reg] & b.t[reg];
		return c;
	}
	public static Bitset operator |(in Bitset a, in Bitset b) {
		Bitset c = new(a.size);
		for (int reg = 0; reg < c.length; reg++)
			c.t[reg] = a.t[reg] | b.t[reg];
		return c;
	}
	public static Bitset operator ^(in Bitset a, in Bitset b) {
		Bitset c = new(a.size);
		for (int reg = 0; reg < c.length; reg++)
			c.t[reg] = a.t[reg] ^ b.t[reg];
		return c;
	}
	public static Bitset operator ~(in Bitset b) {
		Bitset c = new(b.size);
		for (int reg = 0; reg < c.length; reg++)
			c.t[reg] = ~b.t[reg];
		return c;
	}
	public static Bitset operator <<(in Bitset b, int n) {
		if (n < 0) throw new Exception();

		Bitset c = new(b.size);
		int skip = n / word;
		int shift = n % word;

		ulong temp = 0;
		for (int reg = 0; reg + skip < c.length; reg++) {
			c.t[reg + skip] = (b.t[reg] << shift) + temp;
			temp = (shift != 0) ? b.t[reg] >> (word - shift) : 0;
		}
		return c;
	}
	public static Bitset operator >>(in Bitset b, int n) {
		if (n < 0) throw new Exception();

		Bitset c = new(b.size);
		int skip = n / word;
		int shift = n % word;

		ulong temp = 0;
		for (int reg = c.length - 1; reg - skip >= 0; reg--) {
			c.t[reg - skip] = (b.t[reg] >> shift) + temp;
			temp = (shift != 0) ? b.t[reg] << (word - shift) : 0;
		}
		return c;
	}

	public static implicit operator Bitset(ulong n) {
		Bitset b = new();
		b.t[0] = n;
		return b;
	}
	public static implicit operator Bitset(int[] a) {
		Bitset b = new(a.Length);
		for (int k = 0; k < b.size; k++)
			b[k] = a[k];
		return b;
	}
	public static explicit operator int[](Bitset b) {
		int[] x = new int[b.size];
		for (int k = 0; k < b.size; k++)
			x[k] = b[k];
		return x;	
	}

	public override string ToString() {
		string s = string.Empty;
		for (int k = 0; k < size; k++) {
			if (k % 8 == 0)
				s += " ";
			if (k % word == 0)
				s += "\n";
			s += $"{this[k]}";
		}
		return s;
	}
}


//--------------------//
// DISJOINT SET UNION //
//--------------------//

public class DSU {
/*
	СИСТЕМА НЕПЕРЕСЕКАЮЩИХСЯ МНОЖЕСТВ
	=================================

	СНМ - Структура данных, позволяющая объединять непересекающиеся мн. и отвечать на разные
	запросы о них (напр.: находятся ли a и b в одном мн., сколько эл. в мн., т.п.)

	Изначально имеется n эл., каждый находится в своем изолированом мн. Структура поддерживает 
	2 базовые операции:
		1) Объединить 2 мн.
		2) Запросить мн. данного эл.

	Обе операции выполняются в среднем почти за O(1)

	СНМ часто используется в графовых алгоритмах для хранения информации о компонентах связности


	УСТРОЙСТВО:
	----------

	Мн. эл. хранятся в виде деревьев - одно дерево <=> одно мн.
	Корень дерева - представитель (лидер) данного мн. Родители корней - они сами.

	Объединение & подъем до корня в худшем сл. работают за O(n) - "бамбук"


	ОПТИМИЗАЦИИ:
	-----------

	Приведем идеи для оптимизации, после чего проанализируем их эффективность:

		# Эвристика сжатия пути

	Оптимизируем ф-цию Leader(v). Перед тем, как вернуть каждый ответ, присвоим p[v] := Leader(v), т.е. 
	переподвесим v за самую высокую вершину мн. Так все вершины будут подтянуты к корню

	int leader(int v) {
		if (p[v] == v) return v;
		else return p[v] = leader(p[v]);	// reassign p[v] to leader(v)
	}


		# Ранговая эвристика

	Для каждой v будем хранить ее ранг - высоту ее поддерева. При объединении деревьев будем делать
	корнем нового дерева вершину с > рангом, после чего пересчитывать ранги. Эта эвристика оптимизирует
	высоту дерева напрямую.

	int[] h = new int[n];
	void unite(int a, int b) {
		a = leader(a);
		b = leader(b);
		if (h[a] > h[b]) 		// choose max rang
			(a, b) = (b, a);

		p[a] = b; 
		h[b] = max(h[b], h[a] + 1);		// update b rang
	}


		# Весовая эвристика

	Вместо ранга вершины (высота поддерева) будем хранить ее вес (размер поддерева) для всех вершин.
	При объединении будем подвешивать за вершину с большим весом.

	int[] w = new int[n];
	void update(int a, int b) {
		a = leader(a);
		b = leader(b);
		if (w[a] > w[b])	// choose max weight
			(a, b) = (b, a);

		p[a] = b;
		w[b] += w[a];	// update b weight
	}

	Эвристики выбора приоритетной вершины при обьединении - взаимоисключающие, но их можно использовать
	вместе со сжатием путей.


	АСИМПТОТИКА:
	-----------

	Эвристика сжатия путей улучшает асимптотику до [~O(logn)] в среднем. В худшем случае придется
	сжимать весь бамбук за [O(n)].

	Весовая и ранговая эвристики ограничивают высоту дерева до [O(logn)], как и асимптотику
	нахождения корня. 

	При использовании комбинации этих эвристик, получается асимптотика O(a(n)), 
	где a(n) - обратная ф-ция Аккермана (очень медленно растущая ф-ция, для всех адекватных чисел <= 4)

*/

	// FIELDS:
	public int n { get; private set; }		// number of sets
	public int[] p { get; private set; }	// parent[v]
	public int[] w { get; private set; }	// weight[v]

	public DSU(int n) {
		this.n = n;
		p = new int[n];
		w = new int[n];
		Init();
	}


	// METHODS (*):
	// get set leader		[O(a(n))]
	public int Leader(int v) => (p[v] == v) ? v : p[v] = Leader(p[v]);	// + path-compression
	// unite sets 			[O(a(n))]
	public void Unite(int a, int b) {									// + weight heuristics
		a = Leader(a);
		b = Leader(b);
		if (w[a] > w[b])
			(a, b) = (b, a);
		p[a] = b;
		w[b] += w[a];
		n--;
	}
	// init DSU
	public void Init() {
		for (int v = 0; v < n; v++)	{
			p[v] = v;
			w[v] = 1;
		}
	}
}


//----------------------------------------------------------//