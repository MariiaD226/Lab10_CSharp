using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace Lab10_SparseMatrix.Models
{
    public class SparseMatrix : IEnumerable<MatrixElement>,
                                IEquatable<SparseMatrix>
    {
        private readonly Dictionary<(int Row, int Column), double> _values;

        public int Rows { get; }

        public int Columns { get; }

        public int NonZeroCount => _values.Count;

        public SparseMatrix(int rows, int columns)
        {
            if (rows <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(rows),
                    "Кількість рядків повинна бути більшою за нуль."
                );

            if (columns <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(columns),
                    "Кількість стовпців повинна бути більшою за нуль."
                );

            Rows = rows;
            Columns = columns;

            _values = new Dictionary<(int Row, int Column), double>();
        }

        public double this[int row, int column]
        {
            get
            {
                CheckBounds(row, column);

                return _values.TryGetValue((row, column), out double value)
                    ? value
                    : 0;
            }

            set
            {
                CheckBounds(row, column);

                if (value == 0)
                {
                    _values.Remove((row, column));
                }
                else
                {
                    _values[(row, column)] = value;
                }
            }
        }

        private void CheckBounds(int row, int column)
        {
            if (row < 0 || row >= Rows)
                throw new ArgumentOutOfRangeException(nameof(row));

            if (column < 0 || column >= Columns)
                throw new ArgumentOutOfRangeException(nameof(column));
        }

        public IEnumerable<MatrixElement> GetNonZeroElements()
        {
            foreach (var item in _values)
            {
                yield return new MatrixElement(
                    item.Key.Row,
                    item.Key.Column,
                    item.Value
                );
            }
        }

        public static SparseMatrix operator +(
            SparseMatrix left,
            SparseMatrix right)
        {
            if (left is null || right is null)
                throw new ArgumentNullException();

            if (left.Rows != right.Rows ||
                left.Columns != right.Columns)
            {
                throw new ArgumentException(
                    "Розміри матриць повинні збігатися."
                );
            }

            SparseMatrix result = new SparseMatrix(
                left.Rows,
                left.Columns
            );

            foreach (var item in left._values)
            {
                result[item.Key.Row, item.Key.Column] = item.Value;
            }

            foreach (var item in right._values)
            {
                int row = item.Key.Row;
                int column = item.Key.Column;

                result[row, column] += item.Value;
            }

            return result;
        }

        public static SparseMatrix operator *(
            SparseMatrix matrix,
            double scalar)
        {
            if (matrix is null)
                throw new ArgumentNullException(nameof(matrix));

            SparseMatrix result = new SparseMatrix(
                matrix.Rows,
                matrix.Columns
            );

            foreach (var item in matrix._values)
            {
                result[item.Key.Row, item.Key.Column] =
                    item.Value * scalar;
            }

            return result;
        }

        public static SparseMatrix operator *(
            double scalar,
            SparseMatrix matrix)
        {
            return matrix * scalar;
        }

        public SparseMatrix Transpose()
        {
            SparseMatrix result = new SparseMatrix(
                Columns,
                Rows
            );

            foreach (var item in _values)
            {
                result[item.Key.Column, item.Key.Row] = item.Value;
            }

            return result;
        }

        public double[] Multiply(double[] vector)
        {
            if (vector is null)
                throw new ArgumentNullException(nameof(vector));

            if (vector.Length != Columns)
            {
                throw new ArgumentException(
                    "Кількість елементів вектора повинна дорівнювати кількості стовпців матриці."
                );
            }

            double[] result = new double[Rows];

            foreach (var item in _values)
            {
                result[item.Key.Row] +=
                    item.Value * vector[item.Key.Column];
            }

            return result;
        }

        public SparseMatrix Multiply(SparseMatrix other)
        {
            if (other is null)
                throw new ArgumentNullException(nameof(other));

            if (Columns != other.Rows)
            {
                throw new ArgumentException(
                    "Кількість стовпців першої матриці повинна дорівнювати кількості рядків другої."
                );
            }

            SparseMatrix result = new SparseMatrix(
                Rows,
                other.Columns
            );

            foreach (var left in _values)
            {
                int row = left.Key.Row;
                int commonIndex = left.Key.Column;

                for (int column = 0; column < other.Columns; column++)
                {
                    if (other._values.TryGetValue(
                        (commonIndex, column),
                        out double rightValue))
                    {
                        result[row, column] +=
                            left.Value * rightValue;
                    }
                }
            }

            return result;
        }

        public bool Equals(SparseMatrix? other)
        {
            if (ReferenceEquals(this, other))
                return true;

            if (other is null)
                return false;

            if (Rows != other.Rows ||
                Columns != other.Columns ||
                NonZeroCount != other.NonZeroCount)
            {
                return false;
            }

            foreach (var item in _values)
            {
                if (!other._values.TryGetValue(
                    item.Key,
                    out double otherValue))
                {
                    return false;
                }

                if (item.Value != otherValue)
                    return false;
            }

            return true;
        }

        public override bool Equals(object? obj)
        {
            return obj is SparseMatrix other && Equals(other);
        }

        public override int GetHashCode()
        {
            HashCode hash = new HashCode();

            hash.Add(Rows);
            hash.Add(Columns);

            foreach (var item in _values.OrderBy(
                x => x.Key.Row).ThenBy(x => x.Key.Column))
            {
                hash.Add(item.Key.Row);
                hash.Add(item.Key.Column);
                hash.Add(item.Value);
            }

            return hash.ToHashCode();
        }

        public static bool operator ==(
            SparseMatrix? left,
            SparseMatrix? right)
        {
            if (ReferenceEquals(left, right))
                return true;

            if (left is null || right is null)
                return false;

            return left.Equals(right);
        }

        public static bool operator !=(
            SparseMatrix? left,
            SparseMatrix? right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            const int maxElements = 100;

            var elements = GetNonZeroElements()
                .OrderBy(x => x.Row)
                .ThenBy(x => x.Column)
                .Take(maxElements + 1)
                .ToList();

            string result =
                $"Матриця {Rows}x{Columns}\n" +
                $"Ненульових елементів: {NonZeroCount}\n";

            int count = Math.Min(elements.Count, maxElements);

            for (int i = 0; i < count; i++)
            {
                var item = elements[i];

                result +=
                    $"[{item.Row}, {item.Column}] = {item.Value}\n";
            }

            if (elements.Count > maxElements)
                result += "... (показано лише перші 100 елементів)";

            return result;
        }

        public IEnumerator<MatrixElement> GetEnumerator()
        {
            return GetNonZeroElements().GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}