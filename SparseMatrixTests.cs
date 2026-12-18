using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab10_SparseMatrix.Models;

namespace Lab10_SparseMatrix.Tests
{
    [TestClass]
    public class SparseMatrixTests
    {
        [TestMethod]
        public void Constructor_InvalidDimensions_ThrowsException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => new SparseMatrix(0, 5)
            );

            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => new SparseMatrix(5, -1)
            );
        }

        [TestMethod]
        public void Indexer_SetAndGet_ReturnsCorrectValue()
        {
            SparseMatrix matrix = new SparseMatrix(3, 3);

            matrix[1, 2] = 15;

            Assert.AreEqual(15.0, matrix[1, 2]);
        }

        [TestMethod]
        public void Indexer_EmptyElement_ReturnsZero()
        {
            SparseMatrix matrix = new SparseMatrix(3, 3);

            Assert.AreEqual(0.0, matrix[1, 1]);
        }

        [TestMethod]
        public void Indexer_SetZero_RemovesElement()
        {
            SparseMatrix matrix = new SparseMatrix(3, 3);

            matrix[0, 0] = 10;

            Assert.AreEqual(1, matrix.NonZeroCount);

            matrix[0, 0] = 0;

            Assert.AreEqual(0, matrix.NonZeroCount);
        }

        [TestMethod]
        public void Indexer_InvalidIndex_ThrowsException()
        {
            SparseMatrix matrix = new SparseMatrix(3, 3);

            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => matrix[3, 0] = 5
            );

            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => _ = matrix[-1, 0]
            );
        }

        [TestMethod]
        public void Addition_CorrectlyAddsMatrices()
        {
            SparseMatrix first = new SparseMatrix(2, 2);
            SparseMatrix second = new SparseMatrix(2, 2);

            first[0, 0] = 5;
            second[0, 0] = 3;
            second[1, 1] = 7;

            SparseMatrix result = first + second;

            Assert.AreEqual(8.0, result[0, 0]);
            Assert.AreEqual(7.0, result[1, 1]);
        }

        [TestMethod]
        public void Addition_DifferentDimensions_ThrowsException()
        {
            SparseMatrix first = new SparseMatrix(2, 2);
            SparseMatrix second = new SparseMatrix(3, 3);

            Assert.ThrowsException<ArgumentException>(
                () => _ = first + second
            );
        }

        [TestMethod]
        public void Multiplication_ByScalar_ReturnsCorrectResult()
        {
            SparseMatrix matrix = new SparseMatrix(2, 2);

            matrix[0, 0] = 4;
            matrix[1, 1] = 3;

            SparseMatrix result = matrix * 2;

            Assert.AreEqual(8.0, result[0, 0]);
            Assert.AreEqual(6.0, result[1, 1]);
        }

        [TestMethod]
        public void Transpose_SwapsRowsAndColumns()
        {
            SparseMatrix matrix = new SparseMatrix(2, 3);

            matrix[0, 2] = 5;

            SparseMatrix result = matrix.Transpose();

            Assert.AreEqual(3, result.Rows);
            Assert.AreEqual(2, result.Columns);
            Assert.AreEqual(5.0, result[2, 0]);
        }

        [TestMethod]
        public void Multiply_Vector_ReturnsCorrectResult()
        {
            SparseMatrix matrix = new SparseMatrix(2, 3);

            matrix[0, 0] = 2;
            matrix[0, 2] = 3;
            matrix[1, 1] = 4;

            double[] vector = { 1, 2, 3 };

            double[] result = matrix.Multiply(vector);

            Assert.AreEqual(11.0, result[0]);
            Assert.AreEqual(8.0, result[1]);
        }

        [TestMethod]
        public void Multiply_Matrices_ReturnsCorrectResult()
        {
            SparseMatrix first = new SparseMatrix(2, 2);
            SparseMatrix second = new SparseMatrix(2, 2);

            first[0, 0] = 1;
            first[0, 1] = 2;
            first[1, 0] = 3;
            first[1, 1] = 4;

            second[0, 0] = 5;
            second[0, 1] = 6;
            second[1, 0] = 7;
            second[1, 1] = 8;

            SparseMatrix result = first.Multiply(second);

            Assert.AreEqual(19.0, result[0, 0]);
            Assert.AreEqual(22.0, result[0, 1]);
            Assert.AreEqual(43.0, result[1, 0]);
            Assert.AreEqual(50.0, result[1, 1]);
        }

        [TestMethod]
        public void Equality_EqualMatrices_ReturnsTrue()
        {
            SparseMatrix first = new SparseMatrix(2, 2);
            SparseMatrix second = new SparseMatrix(2, 2);

            first[0, 0] = 5;
            second[0, 0] = 5;

            Assert.IsTrue(first == second);
            Assert.IsTrue(first.Equals(second));
            Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
        }
    }
}