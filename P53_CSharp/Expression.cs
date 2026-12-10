using System;
using System.Collections.Generic;
using System.Text;

namespace P53_CSharp
{
    public class Expression
    {
        private string Exp;
        private string[] Oper = {"<=", ">=", "==", "!=", "<", ">"};

        public Expression(string Exp) 
        {
            if(string.IsNullOrWhiteSpace(Exp))
            {
                throw new FormatException("Вираз не може бути порожнім");
            }

            this.Exp = Exp;
        }

        public bool Eval()
        {
            string Opera = null;
            int operindex = -1;

            foreach(string op in Oper)
            {
                int index = Exp.IndexOf(op);
                if(index != -1)
                {
                    Opera = op;
                    operindex = index;
                    break;
                }
            }

            if( Opera == null )
            {
                throw new FormatException("Не знайдено оператора");
            }

            string left = Exp.Substring(0, operindex).Trim();
            string right = Exp.Substring(operindex + Opera.Length).Trim();


            if(string.IsNullOrEmpty(left) || string.IsNullOrEmpty(right))
            {
                throw new FormatException("Немає одного з операндів");
            }

            int leftOper = int.Parse(left);
            int rightOper = int.Parse(right);

            if(Opera == "<")
            {
                return leftOper < rightOper;
            }
            if (Opera == ">")
            {
                return leftOper > rightOper;
            }
            if (Opera == "<=")
            {
                return leftOper <= rightOper;
            }
            if (Opera == ">=")
            {
                return leftOper >= rightOper;
            }
            if (Opera == "==")
            {
                return leftOper == rightOper;
            }
            if (Opera == "!=")
            {
                return leftOper != rightOper;
            }

            throw new InvalidOperationException("Не підтримуваний оператор");
        }
    }
}
