using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForLoop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* for loop : For Loop is commonly used when we know the exact number of times we want to repeat
                          a block of code.this includes all three characteristics as initialization, condition and
                          increment/decrement in a single line.
                          Execution Flow.
                          1. Initialization
                          2. Condition.
                          3. Statements.
                          4. Inc or dec.
                          5. Condition
                          6. Statements.
                          7. Inc or dec.
                          8. It will repeat until condition fails and then loop will terminate. 
                Syntax : for (initialization; condition; increment / decrement)
                         {
                           Statements;
                         }  */
            // Printing 1 to 10 using for loop
            for (int i = 1; i <= 100; i++)
            {
                Console.WriteLine(i);
            }
            Console.ReadLine();
        }
    }
}
