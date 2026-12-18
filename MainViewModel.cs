using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Lab10_SparseMatrix.Commands;
using Lab10_SparseMatrix.Models;

namespace Lab10_SparseMatrix.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private SparseMatrix _matrix;

        private string _rowsInput = "5";
        private string _columnsInput = "5";
        private string _rowInput = "0";
        private string _columnInput = "0";
        private string _valueInput = "10";
        private string _scalarInput = "2";
        private string _status = "Матрицю створено.";

        private MatrixElement? _selectedElement;

        public ObservableCollection<MatrixElement> Elements { get; }
            = new ObservableCollection<MatrixElement>();

        public string RowsInput
        {
            get => _rowsInput;
            set => SetField(ref _rowsInput, value);
        }

        public string ColumnsInput
        {
            get => _columnsInput;
            set => SetField(ref _columnsInput, value);
        }

        public string RowInput
        {
            get => _rowInput;
            set => SetField(ref _rowInput, value);
        }

        public string ColumnInput
        {
            get => _columnInput;
            set => SetField(ref _columnInput, value);
        }

        public string ValueInput
        {
            get => _valueInput;
            set => SetField(ref _valueInput, value);
        }

        public string ScalarInput
        {
            get => _scalarInput;
            set => SetField(ref _scalarInput, value);
        }

        public string Status
        {
            get => _status;
            set => SetField(ref _status, value);
        }

        public MatrixElement? SelectedElement
        {
            get => _selectedElement;
            set
            {
                if (SetField(ref _selectedElement, value))
                {
                    RemoveCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public int Rows => _matrix.Rows;

        public int Columns => _matrix.Columns;

        public int NonZeroCount => _matrix.NonZeroCount;

        public ICommand CreateMatrixCommand { get; }

        public ICommand AddElementCommand { get; }

        public RelayCommand RemoveCommand { get; }

        public ICommand TransposeCommand { get; }

        public ICommand MultiplyCommand { get; }

        public MainViewModel()
        {
            _matrix = new SparseMatrix(5, 5);

            _matrix[0, 0] = 10;
            _matrix[1, 2] = 5;
            _matrix[3, 1] = -7;

            CreateMatrixCommand = new RelayCommand(_ => CreateMatrix());

            AddElementCommand = new RelayCommand(_ => AddElement());

            RemoveCommand = new RelayCommand(
                _ => RemoveElement(),
                _ => SelectedElement.HasValue
            );

            TransposeCommand = new RelayCommand(_ => TransposeMatrix());

            MultiplyCommand = new RelayCommand(_ => MultiplyMatrix());

            RefreshElements();
        }

        private void CreateMatrix()
        {
            if (!int.TryParse(RowsInput, out int rows) ||
                !int.TryParse(ColumnsInput, out int columns))
            {
                Status = "Введіть коректні цілі розміри матриці.";
                return;
            }

            try
            {
                _matrix = new SparseMatrix(rows, columns);

                OnPropertyChanged(nameof(Rows));
                OnPropertyChanged(nameof(Columns));

                RefreshElements();

                Status = $"Створено матрицю {rows}x{columns}.";
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Status = ex.Message;
            }
        }

        private void AddElement()
        {
            if (!int.TryParse(RowInput, out int row) ||
                !int.TryParse(ColumnInput, out int column))
            {
                Status = "Координати повинні бути цілими числами.";
                return;
            }

            if (!double.TryParse(
                ValueInput,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out double value))
            {
                Status = "Введіть коректне числове значення.";
                return;
            }

            try
            {
                _matrix[row, column] = value;

                RefreshElements();

                Status = value == 0
                    ? "Елемент видалено, оскільки його значення дорівнює нулю."
                    : "Елемент успішно додано.";

            }
            catch (ArgumentOutOfRangeException)
            {
                Status = "Вказані координати виходять за межі матриці.";
            }
        }

        private void RemoveElement()
        {
            if (SelectedElement is not MatrixElement element)
                return;

            _matrix[element.Row, element.Column] = 0;

            SelectedElement = null;

            RefreshElements();

            Status = "Елемент видалено.";
        }

        private void TransposeMatrix()
        {
            _matrix = _matrix.Transpose();

            OnPropertyChanged(nameof(Rows));
            OnPropertyChanged(nameof(Columns));

            RowsInput = _matrix.Rows.ToString();
            ColumnsInput = _matrix.Columns.ToString();

            RefreshElements();

            Status = "Матрицю транспоновано.";
        }

        private void MultiplyMatrix()
        {
            if (!double.TryParse(
                ScalarInput,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out double scalar))
            {
                Status = "Введіть коректне число для множення.";
                return;
            }

            _matrix = _matrix * scalar;

            RefreshElements();

            Status = $"Матрицю помножено на {scalar}.";
        }

        private void RefreshElements()
        {
            Elements.Clear();

            foreach (var element in _matrix.GetNonZeroElements()
                         .OrderBy(x => x.Row)
                         .ThenBy(x => x.Column))
            {
                Elements.Add(element);
            }

            OnPropertyChanged(nameof(NonZeroCount));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName)
            );
        }

        protected bool SetField<T>(
            ref T field,
            T value,
            [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value))
                return false;

            field = value;

            OnPropertyChanged(propertyName);

            return true;
        }
    }
}