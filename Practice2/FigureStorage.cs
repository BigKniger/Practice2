using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice2
{
    public class FigureStorage
    {
        private Figure[] _figures;

        public FigureStorage(int size = 10)
        {
            _figures = new Figure[size];
        }

        public void AddFigure(Figure f)
        {
            for (int i = 0; i < _figures.Length; i++)
            {
                if (_figures[i] == null)
                {
                    _figures[i] = f;
                    Console.WriteLine("Figure added.");
                    return;
                }
            }

            Console.WriteLine("Error: storage is full!");
        }

        public Figure[] GetAll()
        {
            int count = 0;

            for (int i = 0; i < _figures.Length; i++)
                if (_figures[i] != null) count++;

            Figure[] result = new Figure[count];

            int index = 0;
            for (int i = 0; i < _figures.Length; i++)
                if (_figures[i] != null)
                    result[index++] = _figures[i];

            return result;
        }

        public double GetTotalArea()
        {
            double sum = 0;

            for (int i = 0; i < _figures.Length; i++)
                if (_figures[i] != null)
                    sum += _figures[i].GetArea();

            return sum;
        }

        public Figure GetByIndex(int index)
        {
            if (index < 0 || index >= _figures.Length)
                return null;

            return _figures[index];
        }

        public void PrintAll()
        {
            for (int i = 0; i < _figures.Length; i++)
            {
                if (_figures[i] != null)
                    Console.WriteLine($"[{i}] {_figures[i].GetInfo()}");
            }
        }
    }
}
