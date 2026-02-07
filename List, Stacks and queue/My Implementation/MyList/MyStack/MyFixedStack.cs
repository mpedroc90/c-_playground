using System;
using System.Collections.Generic;
using System.Text;
using MyList;

namespace MyStack
{
    class MyFixedStack<T>:MySequentialStack<T>
    {
        public MyFixedStack():base()
        {
            list = new MyFixedList<T>();
        }
        public MyFixedStack(int length): base()
        {
            if (length > 0)
                list = new MyFixedList<T>(length);
            else
                throw new ArgumentException("La longitud debe ser mayor o igual que cero");
        }

    }
}
