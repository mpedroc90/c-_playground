using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto
{
    public interface INTree<T>:ITree<T>
    {

        MyList<INTree<T>> MyChild { get;set;}
    }
}
