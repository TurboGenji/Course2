using lab;
using System.Runtime.CompilerServices;

lab.VECTOR one = new([1,2]);
lab.VECTOR two = new([1,3]);
Console.WriteLine((one + two).ToString());
Console.WriteLine((two - one).ToString());
Console.WriteLine(one.GetModule().ToString());
Console.WriteLine((one * 3).ToString());
Console.WriteLine(one.GetSkal(ref two).ToString());
Console.WriteLine(one.ToString());
Console.WriteLine(two.ToString());
one.Vector = [1,2];
var i = one.Vector;
if (one.Equals(two)) { Console.WriteLine("Victory"); }
else Console.WriteLine("Meh");

var three = new VECTOR(3);
foreach (VECTOR d in three.where) { Console.WriteLine(d.ToString()); }

var s = new {name =  "Lol"};
Console.WriteLine(s.name);
namespace lab
{
    partial class VECTOR
    {
        private readonly int[] vec;
        private const int constanta = 0;
        public readonly VECTOR[] where;
        public int[] Vector
        {
            get
            {
                return vec;
            }
            set
            {
                Console.WriteLine("Вы не имеете права присваивать значения после инициализации");
            }
        }
        public VECTOR(int[] vec)
        {
            this.vec = vec;
            where = new VECTOR[0];
        }
        private VECTOR()
        {
            this.vec = new int[1];
            for (int i = 0; i < vec.Length; i++) { vec[i] = 0; }
            where = new VECTOR[0];
        }
        public VECTOR(int i)
        {
            vec = new int[i];
            for (int d = 0; d < vec.Length; d++)
            {
                vec[d] = 0;
            };
            where = new VECTOR[i];
            for (int d = 0; d < where.Length; d++) {
                where[d] = new VECTOR();
            }
        }

        public int GetModule()
        {
            int res = 0;
            foreach (int i in this.vec)
            {
                res += i ^ 2;
            }
            res = (int)Math.Sqrt(res);
            return res;
        }
        public int GetSkal(ref VECTOR v)
        {
            int res = 0;
            if (this.vec.Length == v.vec.Length)
            {
                for (int i = 0; i < this.vec.Length; i++)
                {
                    res += this.vec[i] * v.vec[i];
                }
            }
            return res;
        }
        public static VECTOR operator +(VECTOR v, VECTOR b)
        {
            VECTOR temp = new VECTOR(b.vec.Length);
            if (v.vec.Length == b.vec.Length)
            {
                for (int i = 0; i < b.vec.Length; i++)
                    temp.vec[i] = b.vec[i] + v.vec[i];
            }
            return temp;
        }
        public static VECTOR operator *(VECTOR v, int scalar)
        {
            VECTOR temp = new(v.vec.Length);
            for (int i = 0; i < v.vec.Length; i++)
            {
                temp.vec[i] = v.vec[i] * scalar;
            }
            return temp;
        }

    }
    partial class VECTOR
    {
        public static VECTOR operator -(VECTOR v, VECTOR b)
        {
            VECTOR temp = new(v.vec.Length);
            if (v.vec.Length == b.vec.Length)
            {
                for (int i = 0; i < v.vec.Length; i++)
                    temp.vec[i] = v.vec[i] - b.vec[i];
            }
            return temp;
        }
        public bool Equals(lab.VECTOR v)
        {
            bool check = true;
            if (v.vec.Length != this.vec.Length) return false;
            for (int i = 0; i < v.vec.Length && check; i++)
                check = v.vec[i] == this.vec[i];
            return check;
        }
        override public string ToString()
        {
            string temp = "[ ";
            foreach(int i in this.vec)
            {
                temp += $"{i} ";
            }
            temp += "]";
            return temp;
        }
        override public int GetHashCode()
        {
            int hash = 0;
            foreach (int i in this.vec) hash += i;
            hash /= this.vec.Length;
            return hash;
        }
    }
}
