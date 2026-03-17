using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace frac
{
    internal class MyFloat
    {
        
        int numerator, denumerator;
        public MyFloat(int num, int dnum) { 
        this.numerator = num;
            this.denumerator = dnum;
        }
        public void setNumerator(int numerator)
        {
            this.numerator = numerator;
        }
        public int getNumerator() { return this.numerator; }
        public int getDenumerator() {  return this.denumerator; }
        public void setDenumerator(int denumerator)
        {
            this.denumerator = denumerator;
        }

        public static MyFloat operator +(MyFloat drob1, MyFloat drob2)
        {
            MyFloat newDrob;
            if(drob1.denumerator == drob2.denumerator)
            {
                newDrob = new MyFloat(drob1.numerator + drob2.numerator,drob1.denumerator);
            }
            else
            {
                newDrob = new MyFloat(drob1.numerator * drob2.denumerator + drob2.numerator * drob1.denumerator, drob1.denumerator * drob2.denumerator);
            }
                return newDrob;

        }

        public static MyFloat operator -(MyFloat drob1, MyFloat drob2)
        {
            MyFloat newDrob;
            if (drob1.denumerator == drob2.denumerator)
            {
                newDrob = new MyFloat(drob1.numerator - drob2.numerator, drob1.denumerator);
            }
            else
            {
                newDrob = new MyFloat(drob1.numerator * drob2.denumerator - drob2.numerator * drob1.denumerator, drob1.denumerator * drob2.denumerator);
            }
            return newDrob;

        }
        public static MyFloat operator *(MyFloat drob1, MyFloat drob2)
        {
            MyFloat newDrob;
            
                newDrob = new MyFloat(drob1.numerator * drob2.numerator, drob1.denumerator * drob2.denumerator);
            return newDrob;
        }
        public static MyFloat operator /(MyFloat drob1, MyFloat drob2)
        {
            MyFloat newDrob;

            newDrob = new MyFloat(drob1.numerator * drob2.denumerator, drob1.denumerator * drob2.numerator);
            return newDrob;
        }
        public string toTen()
        {
            return (double)numerator / (double)denumerator + "";
        }


    }
}
