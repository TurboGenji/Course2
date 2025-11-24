using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Lab11
{
    class Program
    {
        static void Main(string[] args)
        {
            VECTOR test = new VECTOR();
            Reflector<VECTOR>.Find(test); 

            Type objType = Type.GetType("VECTOR");
            ConstructorInfo objConstr = objType.GetConstructor(Type.EmptyTypes);
            Object ProdObj = objConstr.Invoke(new object[] { });

            Console.WriteLine(ProdObj);
            MethodInfo method = objType.GetMethod("GetModule");
            object result = method.Invoke(ProdObj, new object[] {});
            Console.WriteLine(result);


            object result2 = Reflector<VECTOR>.Create(new VECTOR());
            Console.WriteLine(result2);
        }
    }
}