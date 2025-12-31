public class Matrix
{
	public int rows;

	public int cols;

	public double[,] mat;

	public Matrix L;

	public Matrix U;

	private int[] pi;

	private double detOfP;

	public double this[int iRow, int iCol]
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public Matrix(int iRows, int iCols)
	{
	}

	public bool IsSquare()
	{
		return false;
	}

	public Matrix GetCol(int k)
	{
		return null;
	}

	public void SetCol(Matrix v, int k)
	{
	}

	public void MakeLU()
	{
	}

	public Matrix SolveWith(Matrix v)
	{
		return null;
	}

	public Matrix Invert()
	{
		return null;
	}

	public double Det()
	{
		return 0.0;
	}

	public Matrix GetP()
	{
		return null;
	}

	public Matrix Duplicate()
	{
		return null;
	}

	public static Matrix SubsForth(Matrix A, Matrix b)
	{
		return null;
	}

	public static Matrix SubsBack(Matrix A, Matrix b)
	{
		return null;
	}

	public static Matrix ZeroMatrix(int iRows, int iCols)
	{
		return null;
	}

	public static Matrix IdentityMatrix(int iRows, int iCols)
	{
		return null;
	}

	public static Matrix RandomMatrix(int iRows, int iCols, int dispersion)
	{
		return null;
	}

	public static Matrix Parse(string ps)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public static Matrix Transpose(Matrix m)
	{
		return null;
	}

	public static Matrix Power(Matrix m, int pow)
	{
		return null;
	}

	private static void SafeAplusBintoC(Matrix A, int xa, int ya, Matrix B, int xb, int yb, Matrix C, int size)
	{
	}

	private static void SafeAminusBintoC(Matrix A, int xa, int ya, Matrix B, int xb, int yb, Matrix C, int size)
	{
	}

	private static void SafeACopytoC(Matrix A, int xa, int ya, Matrix C, int size)
	{
	}

	private static void AplusBintoC(Matrix A, int xa, int ya, Matrix B, int xb, int yb, Matrix C, int size)
	{
	}

	private static void AminusBintoC(Matrix A, int xa, int ya, Matrix B, int xb, int yb, Matrix C, int size)
	{
	}

	private static void ACopytoC(Matrix A, int xa, int ya, Matrix C, int size)
	{
	}

	private static Matrix StrassenMultiply(Matrix A, Matrix B)
	{
		return null;
	}

	private static void StrassenMultiplyRun(Matrix A, Matrix B, Matrix C, int l, Matrix[,] f)
	{
	}

	public static Matrix StupidMultiply(Matrix m1, Matrix m2)
	{
		return null;
	}

	private static Matrix Multiply(double n, Matrix m)
	{
		return null;
	}

	private static Matrix Add(Matrix m1, Matrix m2)
	{
		return null;
	}

	public static string NormalizeMatrixString(string matStr)
	{
		return null;
	}

	public static Matrix operator -(Matrix m)
	{
		return null;
	}

	public static Matrix operator +(Matrix m1, Matrix m2)
	{
		return null;
	}

	public static Matrix operator -(Matrix m1, Matrix m2)
	{
		return null;
	}

	public static Matrix operator *(Matrix m1, Matrix m2)
	{
		return null;
	}

	public static Matrix operator *(double n, Matrix m)
	{
		return null;
	}
}
