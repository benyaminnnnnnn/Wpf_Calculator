using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    class Core
    {
        public float? Calculate(List<float> numbers, List<string> operators)
        {
            float FirstNumber;
            float SecondNumber;
            float result;
            while (operators.Contains("×") || operators.Contains("÷"))
            {
                int IndexOfFirstOp = operators.FindIndex(op => op == "×" || op == "÷");
                FirstNumber = numbers[IndexOfFirstOp];
                SecondNumber = numbers[IndexOfFirstOp + 1];
                switch (operators[IndexOfFirstOp])
                {
                    case "×":
                        result = FirstNumber * SecondNumber;
                        numbers.RemoveAt(IndexOfFirstOp + 1);
                        numbers[IndexOfFirstOp] = result;
                        operators.RemoveAt(IndexOfFirstOp);
                        break;
                    case "÷":
                        if (SecondNumber == 0)
                        {
                            return null;
                        }
                        result = FirstNumber / SecondNumber;
                        numbers.RemoveAt(IndexOfFirstOp + 1);
                        numbers[IndexOfFirstOp] = result;
                        operators.RemoveAt(IndexOfFirstOp);
                        break;
                    default:
                        return null;
                }
            }
            while(operators.Contains("+")||operators.Contains("-"))
            {
                int firstop = operators.FindIndex(op => op == "+" || op == "-");
                FirstNumber = numbers[firstop];
                SecondNumber = numbers[firstop + 1];
                switch(operators[firstop])
                {
                    case "+":
                        result = FirstNumber + SecondNumber;
                        numbers.RemoveAt(firstop + 1);
                        numbers[firstop] = result;
                        operators.RemoveAt(firstop);
                        break;
                    case "-":
                        result = FirstNumber - SecondNumber;
                        numbers.RemoveAt(firstop + 1);
                        numbers[firstop] = result;
                        operators.RemoveAt(firstop);
                        break;
                }
            }
            if (numbers.Count() > 0)
                return numbers[0];
            else
                return null;
        }
    }
}
