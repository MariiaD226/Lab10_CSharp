using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10_SparseMatrix.Models
{
    public readonly record struct MatrixElement(
        int Row,
        int Column,
        double Value
    );
}