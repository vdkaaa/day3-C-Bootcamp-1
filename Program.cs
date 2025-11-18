 using System;
using System.Security.Cryptography.X509Certificates;


namespace DelegadosDia3
{
    class Program
    {
        public delegate bool Callback(int number);

        public static List<int> lista1 = new List<int>{ 1, 100, 101, 102 };

        class EnemyBehaviorSystem
        {
            public int health;
            public Func<int, int> DamageFormula;
        }

        public delegate void Notificacion();
        static void Main(string[] args)
        {
           #region Kata1
            // Instantiate the delegate.
            Callback handler = RecieveFive;
            if (handler(5))
            {
                Console.WriteLine("Es verdadero esto que retorno");
            }
            else
            {
                Console.WriteLine("falso falso");
            }


            Callback handler_1 = RecieveOne;
            if (handler_1(1))
            {
                Console.WriteLine("Es verdadero esto que retorno");
            }
            else
            {
                Console.WriteLine("falso falso");
            }
            #endregion


            #region Kata2

            Callback handler_filterpairs = FilterPairs;


           // PrintList(ProcesarLista(lista1,handler_filterpairs));
            #endregion

            #region Kata3


            PrintList(ProcesarLista_F(lista1, x => x % 2 == 0));

            PrintList(ProcesarLista_F(lista1, x => x >= 10 ));

            PrintList(ProcesarLista_F(lista1, x => x % 3 == 0 ));
            #endregion


            #region Kata4

            List<Action<string>> actions = new List<Action<string>>();

            Action<string> gritar = s => Console.WriteLine(s.ToUpper());
            Action<string> susurrar = s => Console.WriteLine(s.ToLower());

            actions.Add(gritar);
            actions.Add(susurrar);

            foreach(var accion in actions)
            {
                accion("Hola Mundo");
            }
            #endregion


            #region Kata6

            Notificacion not ;
            
            not = Vibrar;
            not += Sonido;
            not +=MensajePopup;
            

            not?.Invoke();
            #endregion
            

            #region Kata7
            
            Func<int, int> calculadora = x => x *100;


            Action<int> mostrarResultado = x => Console.WriteLine(x);

            CalcularMostrar(calculadora,mostrarResultado, 24);


            #endregion
        
            #region Mini-Challenge
            


            EnemyBehaviorSystem enemy =  new EnemyBehaviorSystem();

            Func<int,int> func1 = x => x*5;
            Func<int,int> func2 = x => x*50;
            Func<int,int> func3 = x => x/2;
            ;
            enemy.DamageFormula = func1;

            Console.WriteLine(enemy.DamageFormula(5));

            enemy.DamageFormula+=func2;

            Console.WriteLine(enemy.DamageFormula(5));

            enemy.DamageFormula = func3;

            Console.WriteLine(enemy.DamageFormula(5));


            #endregion
        }



        #region Metodos_Kata1
        public static bool RecieveOne(int number)
        {
            if (number == 1)
            {
                return true;
            }
          return false;
        }


        public static bool RecieveFive(int number)
        {
            if (number == 5)
            {
                return true;
            }
            return false;
            

        }
        #endregion
        

        #region Metodos_Kata2


       
        public static List<int> ProcesarLista(List<int> list, Callback callback)
        {
            List<int> newlist =  new List<int>();

            for (int i = 0; i < list.Count; i++)
            {
                if (callback(list[i]))
                {
                    newlist.Add(list[i]);
                }
            }
            
            return newlist;
        }


        public static bool FilterPairs(int number)
        {
            if(number % 2 == 0)
            {
               return true;
            }
            return false;
        }


        public static void PrintList(List<int> list)
        {
            Console.WriteLine(string.Join(",", list));
        }
        #endregion


        #region Metodos_Kata3

        public static List<int> ProcesarLista_F(List<int> list, Func<int,bool> func)
        {
            List<int> newlist =  new List<int>();

            for (int i = 0; i < list.Count; i++)
            {
                if (func(list[i]))
                {
                    newlist.Add(list[i]);
                }
            }
            
            return newlist;
        }
        #endregion
    
        #region Metodos_Kata6
        
        public static void Vibrar()
        {
            Console.WriteLine("Vibrando");
        }

        public static void Sonido()
        {
            Console.WriteLine("Sonido");
        }
        public static void MensajePopup()
        {
            Console.WriteLine("MensajePopup");
        }
        
    
        #endregion
    
        #region Metodos_Kata7

        public static void CalcularMostrar(Func<int,int> func , Action<int> action, int number)
        {
            var newnumber = func(number);
            action?.Invoke(newnumber);
        }

        #endregion


    }
}
