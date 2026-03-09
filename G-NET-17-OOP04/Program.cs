using System.Numerics;

namespace G_NET_17_OOP04
{
    internal class Program
    {
        static void Main()
        {

            #region Theoretical Questions
            //Q1: What is the difference between static binding and dynamic binding? When does each one happen ?
            //=>Static Binding (ربط ثابت): بيحصل وقت الكومبايل، يعني الكومبايلر عارف هينادي على أي دالة. غالبًا بيبقى على private, static, أو overloaded methods.
            //=>Dynamic Bindingيحصل وقت التشغيل، يعني البرنامج يقرر أي دالة ينادي عليها على حسب نوع الأوبجيكت الحقيقي. غالبًا على overridden methods.
            //Q2 :  What is the difference between method overloading and method overriding?
            //=> Overloading: نفس اسم الدالة لكن باراميترس مختلفة، بيحصل في نفس الكلاس، compile time.
            //=>Overriding: الدالة موجودة في الكلاس الأب وبتتعمل لها new implementation في الكلاس الابن، runtime.
            //Q3: What keywords are used for Method Overriding? What does each one mean ?
            // virtual => في الكلاس الأب، تسمح للدالة تتعملها override.
            //override=> في الكلاس الابن، لتغيير تنفيذ الدالة.
            //sealed => تمنع الدالة تتعملها override تاني.
            #endregion
        }
    }
}
