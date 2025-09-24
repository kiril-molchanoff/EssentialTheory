//=============//
// MATHEMATICS //
//=============//

namespace Lectures.Mathematics;


//---------------//
// PRIME NUMBERS //
//---------------//

public static class PrimeAlgorithms { 

	// Check if prime 
	public static bool IsPrime(long n) {
		if (n < 2)
			return false;
		for (long d = 2; d <= n / d; d++) // !opt (N?p -> d*d <= N, d - min div)
			if (n % d == 0)
				return false;
		return true;
	}

	// Factorise a number
	public static List<(long p, int pow)> Factorise(long n) {
		List<(long p, int pow)> factors = new List<(long, int)>();
		for (long d = 2; n != 1; d++) {
			if (d > n / d) { // !opt (N?p -> d*d <= N, d - min div)
				factors.Add((n, 1));
				break;
			} 
			else if (n % d == 0) {
				(long p, int pow) f = (d, 0);
				while (n % d == 0) {
					f.pow++;
					n /= d;
				}
				factors.Add(f);
			}
		}
		return factors;
	}

	// Sieve of Eratosthenes
	public static long[] Sieve(long n) {
		bool[] sieve = new bool[n + 1];
		Array.Fill(sieve, true);
		sieve[0] = false;
		sieve[1] = false;
		for (long d = 2; d <= n / d; d++) // !opt (d*d > N - only prime left)
			if (sieve[d])
				for (long k = d; k <= n / d; k++) // !opt (start d*d inst_of 2d)
					sieve[k * d] = false;

		List<long> p_list = new List<long>();
		for (long i = 0; i <= n; i++)
			if (sieve[i])
				p_list.Add(i);
		return p_list.ToArray();
	}
}


//--------------------//
// MODULAR ARITHMETIC //
//--------------------//

public static class ModularArithmetic {

	// Algorithm of Euclidus (GCD)
	public static long GCD(long a, long b) {
		if (a < 0) a = -a;
		if (b < 0) b = -b;
		while (b != 0)
			(a, b) = (b, a % b); // !opt (gcd(a,b) = gcd(a-b,b) = ... = gcd(a%b,b))
		return a;
	}

	// LCM using GCD
	public static long LCM(long a, long b) => a / GCD(a, b) * b;
}


//------------------//
// ENHANCED ALGEBRA //
//------------------//

public static class EnhancedAlgebra {

	// Binary multiplication
	public static long BinMult(long mod, long a, long b) { // O(log2n) inst_of O(n)
		long res = 0;
		while (b != 0) {
			if ((b & 1) == 0) { // b % 2 == 0
				a = (a << 1) % mod; // a = (a * 2) % mod 
				b >>= 1; // b /= 2
			} else {
				res = (res + a) % mod;
				b--;
			}
		}
		return res;
	}

	// Binary exponentiation
	public static long BinPow(long mod, long a, long b) { // O(log2n) inst_of O(n)
		long res = 1;
		while (b != 0) {
			if ((b & 1) == 0) { // b % 2 == 0
				a = BinMult(mod, a, a); // a = (a^2) % mod
				b >>= 1; // b /= 2 
			} else {
				res = BinMult(mod, res, a); // res = (res * a) % mod
				b--;
			}
		}
		return res;
	}

	// Matrix multiplication
	public static long[,] MultMatrix(long mod, long[,] A, long[,] B) {
		if (A.GetLength(1) != B.GetLength(0))
			return new long[0, 0];
		long n = A.GetLength(0);
		long m = B.GetLength(1);
		long k = A.GetLength(1);
		long[,] C = new long[n, m];
		for (int i = 0; i < n; i++)
			for (int j = 0; j < m; j++) {
				C[i, j] = 0;
				for (int t = 0; t < k; t++)
					C[i, j] = (C[i, j] + BinMult(mod, A[i, t], B[t, j])) % mod;
			}
		return C;
	}

	// Binary matrix exponentiation
	public static long[,]? BinPowMatrix(long mod, long[,] A, long b) { // O(log2n) inst_of O(n)
		if (A.GetLength(0) != A.GetLength(1))
			return null;
		long[,] res = IdentityMatrix(A.GetLength(0)); // "eqv" to 1
		while (b != 0) {
			if ((b & 1) == 0) { // b % 2 == 0
				A = MultMatrix(mod, A, A); // A = (A^2) % mod
				b >>= 1; // b /= 2
			} else {
				res = MultMatrix(mod, res, A); // res = (res * A) % mod
				b--;
			}
		}
		return res;
	}

	// Creating identity matrix E (A * E = A)
	public static long[,] IdentityMatrix(int n) {
		long[,] E = new long[n, n];
		for (int i = 0; i < n; i++)
			for (int j = 0; j < n; j++)
				if (i != j) E[i, j] = 0;
				else E[i, j] = 1;
		return E;
	}
}


//--------------------//
// VARIOUS ALGORITHMS //
//--------------------//

public static class VariousAlgorithms {

	// n-th Fibonacci number
	public static long Fibonacci(long mod, long n) {
		if (n == 0) 
			return 0;
		long[,] F = new long[,]{{1, 1},
								{1, 0}};
		F = EnhancedAlgebra.BinPowMatrix(mod, F, n - 1);
		return F[0, 0];
	}
}


//-----------------------------------------------------------//
