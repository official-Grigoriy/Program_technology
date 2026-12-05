using System;
using System.Collections.Generic;
using System.Text;

namespace Main
{
    /// <summary>
    /// Может ли мебель быть собрана
    /// </summary>
    public interface IAssemblable
    {
        /// <summary>
        /// Собирает мебель
        /// </summary>
        void Assemble();
    }
}
