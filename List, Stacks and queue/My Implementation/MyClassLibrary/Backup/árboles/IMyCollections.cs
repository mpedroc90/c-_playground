using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
   public  interface IMyCollections<T>:ICollection<T>
    {
        bool IsEmpty { get; }
        bool IsFull { get; }
    }

}
